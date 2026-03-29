using System.Threading.Tasks;

namespace ivaadg.Services
{
    /// <summary>
    /// Интерфейс сервиса для отправки электронных писем.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Асинхронно отправляет электронное письмо.
        /// </summary>
        /// <param name="email">Email адрес получателя</param>
        /// <param name="subject">Тема письма</param>
        /// <param name="message">Текст сообщения</param>
        Task SendEmailAsync(string email, string subject, string message);
    }
}
