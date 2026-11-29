namespace Huwiyati.Infrastructure.Chatbot.Services;

using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Huwiyati.Domain.Enums;
using Huwiyati.Infrastructure.Chatbot.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

/// <summary>
/// Infrastructure implementation of IAiModelClient interacting directly with Google Gemini REST API.
/// </summary>
public class GeminiAiModelClient : IAiModelClient
{
    private readonly HttpClient _httpClient;
    private readonly ChatbotOptions _options;
    private readonly ILogger<GeminiAiModelClient> _logger;

    public GeminiAiModelClient(
        HttpClient httpClient,
        IOptions<ChatbotOptions> options,
        ILogger<GeminiAiModelClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Uses Gemini to rewrite conversational follow-up questions into standalone queries for RAG lookup.
    /// </summary>
    public async Task<string> RewriteSearchQueryAsync(
        string currentMessage,
        IReadOnlyList<ChatHistoryTurnModel> recentHistory,
        CancellationToken cancellationToken = default)
    {
        if (recentHistory == null || recentHistory.Count == 0)
        {
            return currentMessage;
        }

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _logger.LogWarning("Gemini API key is not configured. Skipping query rewrite.");
            return currentMessage;
        }

        try
        {
            var systemInstruction = "أنت خبير صياغة استعلامات بحث. بناءً على تاريخ المحادثة وسؤال المستخدم المتابع، أعد صياغة السؤال إلى عبارة بحث عربية دقيقة ومستقلة تشمل الموضوع والمصطلحات المقصودة. أخرج فقط عبارة البحث المحدثة دون أي شرح إضافي.";

            var turnsFormatted = string.Join("\n", recentHistory.TakeLast(4).Select(h => $"{(h.Role == ChatSenderRole.User ? "المواطن" : "المساعد")}: {h.Content}"));
            var prompt = $"""
                سجل المحادثة السابق:
                {turnsFormatted}

                رسالة المواطن الحالية:
                {currentMessage}

                عبارة البحث الدقيقة المعاد صياغتها:
                """;

            var rewritten = await RequestGeminiGenerationAsync(systemInstruction, prompt, cancellationToken);
            return string.IsNullOrWhiteSpace(rewritten) ? currentMessage : rewritten.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to rewrite search query with Gemini. Falling back to original message.");
            return currentMessage;
        }
    }

    /// <summary>
    /// Generates grounded response using PromptBuilder guardrails and retrieved knowledge chunks.
    /// </summary>
    public async Task<string> GenerateReplyAsync(
        string userMessage,
        IReadOnlyList<ChatHistoryTurnModel> recentHistory,
        IReadOnlyList<KnowledgeChunkModel> retrievedChunks,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            _logger.LogError("Gemini API key is missing. Ensure ChatbotSettings:ApiKey is configured in appsettings.json or User Secrets.");
            return "عذرًا، خدمة المساعد الذكي غير مهيأة بمفتاح اتصال صالح حاليًا. يرجى مراجعة إدارة النظام.";
        }

        var systemInstruction = PromptBuilder.BuildSystemInstruction();
        var augmentedPrompt = PromptBuilder.BuildUserPromptWithContext(userMessage, retrievedChunks);

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_options.ChatModel}:generateContent?key={_options.ApiKey}";

        var contents = new List<object>();

        // Replay limited historical turns
        if (recentHistory != null && recentHistory.Count > 0)
        {
            foreach (var turn in recentHistory)
            {
                var role = turn.Role == ChatSenderRole.User ? "user" : "model";
                contents.Add(new
                {
                    role = role,
                    parts = new[] { new { text = turn.Content } }
                });
            }
        }

        // Current turn with augmented prompt
        contents.Add(new
        {
            role = "user",
            parts = new[] { new { text = augmentedPrompt } }
        });

        var requestBody = new
        {
            systemInstruction = new
            {
                parts = new[] { new { text = systemInstruction } }
            },
            contents = contents,
            generationConfig = new
            {
                maxOutputTokens = 4096
            }
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, requestBody, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogError("Gemini API call failed with status {StatusCode}: {ErrorBody}", response.StatusCode, errorBody);
                return "عذرًا، تعذر التواصل مع مزود الذكاء الاصطناعي في الوقت الحالي. يرجى المحاولة مرة أخرى لاحقًا.";
            }

            using var jsonDoc = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
            var reply = jsonDoc != null ? ExtractReplyText(jsonDoc.RootElement) : null;

            return string.IsNullOrWhiteSpace(reply)
                ? "عذرًا، لم أتمكن من صياغة إجابة لهذا السؤال في الوقت الحالي."
                : CleanPlainTextReply(reply);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred during Gemini API generation call.");
            return "عذرًا، حدث خطأ غير متوقع أثناء معالجة استفسارك. يرجى المحاولة بعد قليل.";
        }
    }

    /// <summary>
    /// Generates numerical vector embeddings for the specified input text using Gemini embedding endpoint.
    /// </summary>
    public async Task<float[]> CreateEmbeddingAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("Gemini API key is not configured for embedding generation.");
        }

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_options.EmbeddingModel}:embedContent?key={_options.ApiKey}";

        var requestBody = new
        {
            content = new
            {
                parts = new[] { new { text = text } }
            }
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody, cancellationToken);
        response.EnsureSuccessStatusCode();

        var jsonDoc = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
        var values = jsonDoc!.RootElement
            .GetProperty("embedding")
            .GetProperty("values");

        var embeddings = new float[values.GetArrayLength()];
        int index = 0;
        foreach (var element in values.EnumerateArray())
        {
            embeddings[index++] = element.GetSingle();
        }

        return embeddings;
    }

    /// <summary>
    /// Generates numerical vector embeddings for a batch of texts in a single Gemini batchEmbedContents call.
    /// </summary>
    public async Task<IReadOnlyList<float[]>> CreateEmbeddingsBatchAsync(
        IReadOnlyList<string> texts,
        CancellationToken cancellationToken = default)
    {
        if (texts == null || texts.Count == 0)
        {
            return Array.Empty<float[]>();
        }

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("Gemini API key is not configured for embedding generation.");
        }

        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_options.EmbeddingModel}:batchEmbedContents?key={_options.ApiKey}";
        var modelResource = $"models/{_options.EmbeddingModel}";

        var requestBody = new
        {
            requests = texts.Select(t => new
            {
                model = modelResource,
                content = new
                {
                    parts = new[] { new { text = t } }
                }
            }).ToArray()
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody, cancellationToken);
        response.EnsureSuccessStatusCode();

        var jsonDoc = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
        var embeddingsArray = jsonDoc!.RootElement.GetProperty("embeddings");
        var results = new List<float[]>(embeddingsArray.GetArrayLength());

        foreach (var item in embeddingsArray.EnumerateArray())
        {
            var values = item.GetProperty("values");
            var vector = new float[values.GetArrayLength()];
            var idx = 0;
            foreach (var element in values.EnumerateArray())
            {
                vector[idx++] = element.GetSingle();
            }
            results.Add(vector);
        }

        return results;
    }

    private async Task<string> RequestGeminiGenerationAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_options.ChatModel}:generateContent?key={_options.ApiKey}";

        var requestBody = new
        {
            systemInstruction = new { parts = new[] { new { text = systemPrompt } } },
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = userPrompt } } }
            },
            generationConfig = new { maxOutputTokens = 150 }
        };

        var response = await _httpClient.PostAsJsonAsync(url, requestBody, cancellationToken);
        if (!response.IsSuccessStatusCode) return string.Empty;

        using var jsonDoc = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
        return jsonDoc != null ? ExtractReplyText(jsonDoc.RootElement) ?? string.Empty : string.Empty;
    }

    /// <summary>
    /// Safely extracts non-thought text parts from a Gemini generateContent JSON response without throwing KeyNotFoundException.
    /// </summary>
    private static string? ExtractReplyText(JsonElement root)
    {
        if (!root.TryGetProperty("candidates", out var candidates) ||
            candidates.ValueKind != JsonValueKind.Array ||
            candidates.GetArrayLength() == 0)
        {
            return null;
        }

        var firstCandidate = candidates[0];
        if (!firstCandidate.TryGetProperty("content", out var content) ||
            !content.TryGetProperty("parts", out var parts) ||
            parts.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var sb = new System.Text.StringBuilder();
        foreach (var part in parts.EnumerateArray())
        {
            // Skip internal reasoning/thinking parts returned by Gemini thinking models
            if (part.TryGetProperty("thought", out var thoughtProp) &&
                thoughtProp.ValueKind == JsonValueKind.True)
            {
                continue;
            }

            if (part.TryGetProperty("text", out var textProp) &&
                textProp.ValueKind == JsonValueKind.String)
            {
                sb.Append(textProp.GetString());
            }
        }

        return sb.Length > 0 ? sb.ToString() : null;
    }

    private static string CleanPlainTextReply(string rawReply)
    {
        var cleaned = rawReply.Replace("**", string.Empty);
        cleaned = Regex.Replace(cleaned, @"(?m)^\s*#{1,6}\s*", string.Empty);
        cleaned = Regex.Replace(cleaned, @"(?m)^(\s*)\*\s+", "$1• ");
        return cleaned.Trim();
    }
}
