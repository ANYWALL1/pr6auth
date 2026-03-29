using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ivaadg.Models;

namespace ivaadg.Validators
{
    /// <summary>
    /// Валидатор для проверки корректности данных пользователя перед сохранением в БД.
    /// Использует атрибуты DataAnnotations из модели User.
    /// </summary>
    public class UserValidator
    {
        /// <summary>
        /// Выполняет валидацию всех свойств пользователя с атрибутами проверки.
        /// </summary>
        /// <param name="user">Объект пользователя для валидации</param>
        /// <returns>Список ошибок валидации. Пустой список означает успешную валидацию</returns>
        public List<ValidationResult> Validate(User user)
        {
            var context = new ValidationContext(user);
            var results = new List<ValidationResult>();
            
            // validateAllProperties: true - проверяем все свойства, а не только Required
            Validator.TryValidateObject(user, context, results, validateAllProperties: true);
            
            return results;
        }

        /// <summary>
        /// Проверяет валидность пользователя и возвращает результат с детальными ошибками.
        /// </summary>
        /// <param name="user">Объект пользователя для проверки</param>
        /// <param name="errors">Выходной параметр со списком ошибок валидации</param>
        /// <returns>true, если валидация прошла успешно; иначе false</returns>
        public bool IsValid(User user, out List<ValidationResult> errors)
        {
            errors = Validate(user);
            return errors.Count == 0;
        }

        /// <summary>
        /// Получает все сообщения об ошибках валидации в виде единой строки.
        /// Используется для отображения пользователю в MessageBox.
        /// </summary>
        /// <param name="user">Объект пользователя для валидации</param>
        /// <returns>Строка с ошибками, разделенными переносом строки, или пустая строка</returns>
        public string GetErrorMessages(User user)
        {
            var errors = Validate(user);
            if (errors.Count == 0)
                return string.Empty;

            return string.Join("\n", errors.ConvertAll(e => e.ErrorMessage));
        }
    }
}
