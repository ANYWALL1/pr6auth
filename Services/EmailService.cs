using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ivaadg.Services
{
    /// <summary>
    /// Сервис для отправки электронных писем через SMTP.
    /// Используется для восстановления пароля и двухфакторной аутентификации.
    /// </summary>
    public class EmailService : IEmailService
    {
        
        private const string SmtpHost = "smtp.yandex.ru";
        private const int SmtpPort = 587;
        private const string SenderEmail = "ANYWALL@yandex.ru";
        private const string SenderPassword = "wyoepyotfgtsusda"; 
        private const string SenderName = "WPF Application";

        /// <summary>
        /// Асинхронно отправляет электронное письмо указанному получателю.
        /// </summary>
        /// <param name="email">Email адрес получателя</param>
        /// <param name="subject">Тема письма</param>
        /// <param name="message">Текст сообщения</param>
        /// <exception cref="Exception">Выбрасывается при ошибке отправки письма</exception>
        public async Task SendEmailAsync(string email, string subject, string message)
        {
            try
            {
                using (var smtpClient = new SmtpClient(SmtpHost, SmtpPort))
                {
                    smtpClient.EnableSsl = true;
                    smtpClient.Credentials = new NetworkCredential(SenderEmail, SenderPassword);
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(SenderEmail, SenderName),
                        Subject = subject,
                        Body = message,
                        IsBodyHtml = false
                    };

                    mailMessage.To.Add(email);

                    await smtpClient.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при отправке письма: {ex.Message}", ex);
            }
        }
    }
}
