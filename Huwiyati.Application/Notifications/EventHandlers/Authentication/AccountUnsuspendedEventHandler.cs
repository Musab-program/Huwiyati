namespace Huwiyati.Application.Notifications.EventHandlers.Authentication;

using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Domain.Entities.Notifications;
using Huwiyati.Domain.Events.Authentication;

/// <summary>
/// Handles <see cref="AccountUnsuspendedEvent"/> by recording an in-app notification and sending an email alert.
/// </summary>
public class AccountUnsuspendedEventHandler : IDomainEventHandler<AccountUnsuspendedEvent>
{
    private readonly IApplicationDbContext _context;
    private readonly IEmailService _emailService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountUnsuspendedEventHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="emailService">The email dispatching service.</param>
    public AccountUnsuspendedEventHandler(
        IApplicationDbContext context,
        IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    /// <summary>
    /// Records the unsuspension notification and notifies the citizen via email asynchronously.
    /// </summary>
    /// <param name="domainEvent">The domain event payload.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task HandleAsync(AccountUnsuspendedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var notification = new Notification
        {
            UserId = domainEvent.UserId,
            Title = "رفع تعليق الحساب",
            Message = "تم رفع التعليق عن حسابك الرقمي في تطبيق هويتي وإعادة تفعيله بنجاح. يمكنك الآن تسجيل الدخول.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Notifications.AddAsync(notification, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(domainEvent.Email))
        {
            var htmlBody = $@"
                <div style='font-family: Arial, sans-serif; text-align: right; direction: rtl; padding: 25px; border: 1px solid #e0e0e0; border-radius: 10px; max-width: 520px; margin: 0 auto; background-color: #ffffff;'>
                    <h2 style='color: #004d40; margin-bottom: 5px; text-align: center;'>نظام هويتي الرقمية</h2>
                    <hr style='border: none; border-top: 1px solid #eeeeee; margin: 15px 0;' />
                    <p style='font-size: 16px; color: #333333;'>مرحباً بك،</p>
                    <p style='font-size: 15px; color: #555555;'>يسعدنا إبلاغك بأنه تم <strong>رفع التعليق عن حسابك الرقمي</strong> وإعادته إلى الحالة النشطة.</p>
                    <p style='font-size: 14px; color: #555555;'>يمكنك الآن تسجيل الدخول إلى تطبيق هويتي والوصول إلى خدماتك ووثائقك الرقمية.</p>
                    <div style='margin-top: 25px; padding-top: 15px; border-top: 1px solid #f0f0f0; text-align: center; font-size: 12px; color: #9e9e9e;'>
                        جميع الحقوق محفوظة &copy; {DateTime.UtcNow.Year} نظام هويتي الرقمية
                    </div>
                </div>";

            await _emailService.SendEmailAsync(
                domainEvent.Email,
                "إشعار برفع تعليق حسابك - نظام هويتي الرقمية",
                htmlBody,
                cancellationToken);
        }
    }
}
