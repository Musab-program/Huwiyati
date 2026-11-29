namespace Huwiyati.Infrastructure.Chatbot.Services;

using System.Text;
using System.Text.RegularExpressions;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Huwiyati.Infrastructure.Chatbot.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

/// <summary>
/// Markdown-backed hybrid RAG knowledge retriever supporting Arabic text normalization,
/// lazily cached semantic vector embeddings (cosine similarity), and live cached database branch lookups.
/// </summary>
public class KnowledgeRetriever : IKnowledgeRetriever
{
    private const string LiveBranchesCacheKey = "Chatbot_LiveActiveBranches_Markdown";
    private static readonly TimeSpan LiveBranchesCacheDuration = TimeSpan.FromMinutes(10);

    private static readonly Lazy<List<KnowledgeDocumentChunk>> LoadedChunks = new(LoadMarkdownKnowledgeBase);
    private static readonly SemaphoreSlim EmbeddingInitLock = new(1, 1);
    private static volatile bool _embeddingsInitialized;

    private static readonly string[] BranchIntentKeywords =
    [
        "فرع", "فروع", "مركز", "مراكز", "عنوان", "عناوين", "موقع", "مواقع",
        "صنعاء", "عدن", "تعز", "حضرموت", "حديده", "اب", "مستشفي", "مستشفيات", "اقرب"
    ];

    private readonly IAiModelClient _aiModelClient;
    private readonly IApplicationDbContext _context;
    private readonly IMemoryCache _memoryCache;
    private readonly ChatbotOptions _options;
    private readonly ILogger<KnowledgeRetriever> _logger;

    public KnowledgeRetriever(
        IAiModelClient aiModelClient,
        IApplicationDbContext context,
        IMemoryCache memoryCache,
        IOptions<ChatbotOptions> options,
        ILogger<KnowledgeRetriever> logger)
    {
        _aiModelClient = aiModelClient;
        _context = context;
        _memoryCache = memoryCache;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves top relevant knowledge chunks using hybrid lexical and semantic vector search,
    /// enriched with live active service branches when branch-related intent is detected.
    /// </summary>
    public async Task<IReadOnlyList<KnowledgeChunkModel>> RetrieveRelevantChunksAsync(
        string searchQuery,
        int topK = 4,
        CancellationToken cancellationToken = default)
    {
        var chunks = LoadedChunks.Value;
        if (chunks.Count == 0)
        {
            _logger.LogWarning("Markdown knowledge base directory yielded zero chunks.");
            return Array.Empty<KnowledgeChunkModel>();
        }

        if (string.IsNullOrWhiteSpace(searchQuery))
        {
            return chunks.Take(topK)
                .Select(c => new KnowledgeChunkModel(c.Title, c.Content, 0.5))
                .ToList();
        }

        var normalizedQuery = NormalizeArabicText(searchQuery);
        var queryTokens = TokenizeNormalizedArabic(normalizedQuery);

        // Attempt semantic embedding search when an API key is configured; gracefully fall back to lexical search
        float[]? queryEmbedding = await TryGetQueryEmbeddingAsync(searchQuery, chunks, cancellationToken);

        var scored = new List<KnowledgeChunkModel>(chunks.Count);

        foreach (var chunk in chunks)
        {
            var lexicalScore = ComputeLexicalScore(queryTokens, chunk);
            double semanticScore = 0;

            if (queryEmbedding != null && chunk.Embedding != null && chunk.Embedding.Length == queryEmbedding.Length)
            {
                var cosine = ComputeCosineSimilarity(queryEmbedding, chunk.Embedding);
                if (!double.IsNaN(cosine) && cosine > 0)
                {
                    semanticScore = cosine;
                }
            }

            // Combine semantic similarity (dominant when available) with normalized lexical matching
            var combinedScore = queryEmbedding != null
                ? (semanticScore * 0.70) + (Math.Min(lexicalScore / 10.0, 1.0) * 0.30)
                : lexicalScore;

            var threshold = queryEmbedding != null ? 0.35 : 0.1;
            if (combinedScore >= threshold)
            {
                scored.Add(new KnowledgeChunkModel(chunk.Title, chunk.Content, Math.Round(combinedScore, 4)));
            }
        }

        var topResults = scored
            .OrderByDescending(r => r.Score)
            .Take(topK)
            .ToList();

        // Inject live active branches from SQL Server (cached via IMemoryCache) if the query asks about branches/centers
        if (HasBranchIntent(normalizedQuery))
        {
            var liveBranchesChunk = await GetLiveBranchesChunkAsync(cancellationToken);
            if (liveBranchesChunk != null)
            {
                if (topResults.Count >= topK)
                {
                    topResults.RemoveAt(topResults.Count - 1);
                }
                topResults.Insert(0, liveBranchesChunk);
            }
        }

        return topResults;
    }

    private async Task<float[]?> TryGetQueryEmbeddingAsync(
        string searchQuery,
        List<KnowledgeDocumentChunk> chunks,
        CancellationToken cancellationToken)
    {
        if (!_options.UseRemoteEmbeddings || string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            return null;
        }

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));

            if (!_embeddingsInitialized)
            {
                await EnsureChunkEmbeddingsInitializedAsync(chunks, timeoutCts.Token);
            }

            if (!_embeddingsInitialized)
            {
                return null;
            }

            return await _aiModelClient.CreateEmbeddingAsync(searchQuery, timeoutCts.Token);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Semantic embedding retrieval unavailable; continuing with Arabic lexical search.");
            return null;
        }
    }

    private async Task EnsureChunkEmbeddingsInitializedAsync(
        List<KnowledgeDocumentChunk> chunks,
        CancellationToken cancellationToken)
    {
        await EmbeddingInitLock.WaitAsync(cancellationToken);
        try
        {
            if (_embeddingsInitialized) return;

            var inputs = chunks.Select(c => $"{c.Title}\n{c.Content}").ToList();
            var vectors = await _aiModelClient.CreateEmbeddingsBatchAsync(inputs, cancellationToken);

            if (vectors.Count == chunks.Count)
            {
                for (var i = 0; i < chunks.Count; i++)
                {
                    chunks[i].Embedding = vectors[i];
                }

                _embeddingsInitialized = true;
                _logger.LogInformation("Initialized semantic embeddings for {Count} knowledge base chunks in a single batch call.", chunks.Count);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to precompute embeddings for knowledge chunks; falling back to lexical matching.");
        }
        finally
        {
            EmbeddingInitLock.Release();
        }
    }

    private async Task<KnowledgeChunkModel?> GetLiveBranchesChunkAsync(CancellationToken cancellationToken)
    {
        try
        {
            var cachedContent = await _memoryCache.GetOrCreateAsync(LiveBranchesCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = LiveBranchesCacheDuration;

                var branches = await _context.OrganizationBranches
                    .AsNoTracking()
                    .Where(b => b.IsActive && b.Organization.IsActive)
                    .OrderBy(b => b.Organization.Name)
                    .ThenBy(b => b.Governorate)
                    .Select(b => new
                    {
                        OrganizationName = b.Organization.Name,
                        b.BranchName,
                        b.Governorate,
                        b.District,
                        b.AddressDetails,
                        b.PhoneNumber
                    })
                    .ToListAsync(cancellationToken);

                if (branches.Count == 0)
                {
                    return string.Empty;
                }

                var sb = new StringBuilder();
                sb.AppendLine("قائمة الفروع ومراكز الخدمة النشطة والمسجلة حاليًا في منظومة هويتي:");
                foreach (var group in branches.GroupBy(b => b.OrganizationName))
                {
                    sb.AppendLine($"- **{group.Key}**:");
                    foreach (var branch in group)
                    {
                        var location = string.Join("، ", new[] { branch.Governorate, branch.District, branch.AddressDetails }
                            .Where(s => !string.IsNullOrWhiteSpace(s)));
                        var phonePart = string.IsNullOrWhiteSpace(branch.PhoneNumber) ? "" : $" | هاتف: {branch.PhoneNumber}";
                        sb.AppendLine($"  • {branch.BranchName} ({location}){phonePart}");
                    }
                }

                return sb.ToString();
            });

            if (string.IsNullOrWhiteSpace(cachedContent))
            {
                return null;
            }

            return new KnowledgeChunkModel("الفروع ومراكز الخدمة النشطة حاليًا في النظام", cachedContent, 1.0);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to query live organization branches for chatbot context.");
            return null;
        }
    }

    private static double ComputeCosineSimilarity(float[] a, float[] b)
    {
        double dot = 0, normA = 0, normB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        var denominator = Math.Sqrt(normA) * Math.Sqrt(normB);
        return denominator == 0 ? 0 : dot / denominator;
    }

    private static bool HasBranchIntent(string normalizedQuery)
    {
        return BranchIntentKeywords.Any(keyword => normalizedQuery.Contains(keyword, StringComparison.Ordinal));
    }

    private static double ComputeLexicalScore(List<string> queryTokens, KnowledgeDocumentChunk chunk)
    {
        double score = 0;
        foreach (var token in queryTokens)
        {
            if (chunk.NormalizedTitle.Contains(token, StringComparison.Ordinal))
            {
                score += 3.0;
            }

            if (chunk.NormalizedContent.Contains(token, StringComparison.Ordinal))
            {
                score += 1.0;
            }
        }

        return score;
    }

    /// <summary>
    /// Loads and parses all Markdown files under Chatbot/KnowledgeBase into heading-delimited chunks.
    /// </summary>
    private static List<KnowledgeDocumentChunk> LoadMarkdownKnowledgeBase()
    {
        var result = new List<KnowledgeDocumentChunk>();
        var kbDirectory = ResolveKnowledgeBaseDirectory();

        if (kbDirectory == null || !Directory.Exists(kbDirectory))
        {
            return result;
        }

        var markdownFiles = Directory.GetFiles(kbDirectory, "*.md", SearchOption.TopDirectoryOnly)
            .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

        foreach (var filePath in markdownFiles)
        {
            var rawText = File.ReadAllText(filePath, Encoding.UTF8);
            ParseMarkdownIntoChunks(rawText, Path.GetFileNameWithoutExtension(filePath), result);
        }

        return result;
    }

    private static string? ResolveKnowledgeBaseDirectory()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Chatbot", "KnowledgeBase"),
            Path.Combine(Directory.GetCurrentDirectory(), "Chatbot", "KnowledgeBase"),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "Huwiyati.Infrastructure", "Chatbot", "KnowledgeBase")
        };

        return candidates.FirstOrDefault(Directory.Exists);
    }

    private static void ParseMarkdownIntoChunks(string markdownContent, string fallbackTitle, List<KnowledgeDocumentChunk> target)
    {
        var lines = markdownContent.Replace("\r\n", "\n").Split('\n');
        var documentTitle = fallbackTitle;
        string? currentSectionTitle = null;
        var currentBody = new StringBuilder();

        void FlushCurrentSection()
        {
            if (currentSectionTitle == null) return;
            var bodyText = currentBody.ToString().Trim();
            if (string.IsNullOrWhiteSpace(bodyText)) return;

            var fullTitle = $"{documentTitle} — {currentSectionTitle}";
            target.Add(new KnowledgeDocumentChunk
            {
                Title = currentSectionTitle,
                Content = bodyText,
                NormalizedTitle = NormalizeArabicText(fullTitle),
                NormalizedContent = NormalizeArabicText(bodyText)
            });
        }

        foreach (var rawLine in lines)
        {
            var trimmed = rawLine.Trim();

            if (trimmed.StartsWith("# ", StringComparison.Ordinal))
            {
                documentTitle = trimmed[2..].Trim();
                continue;
            }

            if (trimmed.StartsWith("## ", StringComparison.Ordinal))
            {
                FlushCurrentSection();
                currentSectionTitle = trimmed[3..].Trim();
                currentBody.Clear();
                continue;
            }

            if (currentSectionTitle != null)
            {
                currentBody.AppendLine(rawLine);
            }
        }

        FlushCurrentSection();
    }

    /// <summary>
    /// Normalizes Arabic text by removing diacritics, tatweel, punctuation, and standardizing letter variants.
    /// </summary>
    private static string NormalizeArabicText(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var text = input.Trim().ToLowerInvariant();
        text = Regex.Replace(text, @"[\u064B-\u0652\u0670]", ""); // Remove Tashkeel and superscript Alef
        text = text.Replace("ـ", string.Empty);                   // Remove Tatweel
        text = Regex.Replace(text, @"[إأآا]", "ا");               // Normalize Alef forms
        text = text.Replace('ة', 'ه');                            // Normalize Ta Marbouta
        text = text.Replace('ى', 'ي');                            // Normalize Alef Maksura
        text = Regex.Replace(text, @"[^\p{L}\p{N}\s]", " ");      // Strip punctuation
        text = Regex.Replace(text, @"\s+", " ").Trim();

        return text;
    }

    private static List<string> TokenizeNormalizedArabic(string normalizedQuery)
    {
        var tokens = new HashSet<string>(StringComparer.Ordinal);
        foreach (var word in normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (word.Length < 2) continue;
            tokens.Add(word);

            // Also include stem without leading Arabic definite article "ال" or conjunction "و"
            if (word.Length > 4 && word.StartsWith("وال", StringComparison.Ordinal))
            {
                tokens.Add(word[3..]);
            }
            else if (word.Length > 3 && word.StartsWith("ال", StringComparison.Ordinal))
            {
                tokens.Add(word[2..]);
            }
            else if (word.Length > 3 && word.StartsWith("و", StringComparison.Ordinal))
            {
                tokens.Add(word[1..]);
            }
        }

        return tokens.ToList();
    }

    private sealed class KnowledgeDocumentChunk
    {
        public string Title { get; init; } = string.Empty;
        public string Content { get; init; } = string.Empty;
        public string NormalizedTitle { get; init; } = string.Empty;
        public string NormalizedContent { get; init; } = string.Empty;
        public float[]? Embedding { get; set; }
    }
}
