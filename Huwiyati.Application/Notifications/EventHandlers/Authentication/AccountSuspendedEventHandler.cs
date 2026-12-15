namespace Huwiyati.Application.Notifications.EventHandlers.Authentication;

using System.Net;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Domain.Entities.Notifications;
using Huwiyati.Domain.Events.Authentication;

/// <summary>
/// Handles <see cref="AccountSuspendedEvent"/> by recording an in-app notification and sending an email alert.
/// </summary>
public class AccountSuspendedEventHandler : IDomainEventHandler<AccountSuspendedEvent>
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountSuspendedEventHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="emailService">The email dispatching service.</param>
    public AccountSuspendedEventHandler(
        IApplicationDbContext context,
        IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    /// <summary>
    /// Records the suspension notification and notifies the citizen via email asynchronously.
    /// </summary>
    /// <param name="domainEvent">The domain event payload.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task HandleAsync(AccountSuspendedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            UserId = domainEvent.UserId,
            Title = "تعليق الحساب الإداري",
            Message = $"تم تعليق حسابك الرقمي إدارياً. السبب: {domainEvent.Reason}. يرجى مراجعة أقرب فرع للأحوال المدنية.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Notifications.AddAsync(notification, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(domainEvent.Email))
        {
            var safeReason = WebUtility.HtmlEncode(domainEvent.Reason);
            var htmlBody = $@"
                <div style='font-family: Arial, sans-serif; text-align: right; direction: rtl; padding: 25px; border: 1px solid #e0e0e0; border-radius: 10px; max-width: 520px; margin: 0 auto; background-color: #ffffff;'>
                    <h2 style='color: #b71c1c; margin-bottom: 5px; text-align: center;'>نظام هويتي الرقمية</h2>
                    <hr style='border: none; border-top: 1px solid #eeeeee; margin: 15px 0;' />
                    <p style='font-size: 16px; color: #333333;'>مرحباً بك،</p>
                    <p style='font-size: 15px; color: #555555;'>نحيطك علماً بأنه تم <strong>تعليق حسابك الرقمي إدارياً</strong> في منصة هويتي.</p>
                    <div style='background-color: #ffebee; border-right: 4px solid #d32f2f; padding: 12px 16px; margin: 16px 0; border-radius: 6px;'>
                        <strong style='color: #b71c1c;'>سبب التعليق:</strong>
                        <p style='margin: 6px 0 0; color: #333333;'>{safeReason}</p>
                    </div>
                    <p style='font-size: 14px; color: #555555;'>يرجى مراجعة أقرب فرع لمصلحة الأحوال المدنية لاستكمال الإجراءات وإعادة تفعيل حسابك.</p>
                    <div style='margin-top: 25px; padding-top: 15px; border-top: 1px solid #f0f0f0; text-align: center; font-size: 12px; color: #9e9e9e;'>
                        جميع الحقوق محفوظة &copy; {DateTime.UtcNow.Year} نظام هويتي الرقمية
                    </div>
                </div>";

            await _emailService.SendEmailAsync(
                domainEvent.Email,
                "إشعار بتعليق حسابك - نظام هويتي الرقمية",
                htmlBody,
                cancellationToken);
        }
    }
}
