using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using System.Net;
using System.Net.Mail;

namespace MockZStore.BuildingBlocks.Notifications.Notifications
{
    public class EmailNotificationSender : INotificationSender<EmailNotificationRequest>
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailNotificationSender> _logger;

        public EmailNotificationSender(IOptions<EmailSettings> settings, ILogger<EmailNotificationSender> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }
        public async Task SendAsync(EmailNotificationRequest notificationRequest)
        {
            var smtpClient = new SmtpClient(_settings.HostName);
            smtpClient.Port = _settings.Port;
            smtpClient.EnableSsl = _settings.EnableSsl;

            if (_settings.UseDefaultCred)
            {
                smtpClient.UseDefaultCredentials = true;

            }
            else
            {
                smtpClient.Credentials = new NetworkCredential(_settings.Username, _settings.Password); ;
            }

            if (!string.IsNullOrWhiteSpace(_settings.DirectoryPath))
            {
                smtpClient.PickupDirectoryLocation = _settings.DirectoryPath;
                smtpClient.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;


            }

            MailAddress mailAddress;

            if (!string.IsNullOrWhiteSpace(notificationRequest.From))
            {
                mailAddress = new MailAddress(notificationRequest.From);
            }
            else
            {
                mailAddress = new MailAddress(_settings.SenderEmail);
            }


            var mailMessage = new MailMessage
            {
                From = mailAddress,
                Subject = notificationRequest.Subject,
                Body = notificationRequest.Body,
                BodyEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true,
            };

            if (string.IsNullOrWhiteSpace(notificationRequest.Recipient))
            {
                throw new ArgumentNullException(nameof(notificationRequest.Recipient));
            }

            mailMessage.To.Add(notificationRequest.Recipient);

            if (notificationRequest.CC != null && notificationRequest.CC.Any())
            {
                foreach (var recipient in notificationRequest.CC)
                {
                    mailMessage.CC.Add(recipient);
                }
            }

            try
            {
                smtpClient.Send(mailMessage);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex?.ToString());

                throw;
            }
            finally
            {
                smtpClient.Dispose();
                mailMessage.Dispose();
            }

        }
    }
}
