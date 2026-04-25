using System.ComponentModel.DataAnnotations;

namespace ivaadg.Models
{
    public partial class User
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Логин обязателен для заполнения")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 50 символов")]
        public string? UserLogin { get; set; }

        [Required(ErrorMessage = "Пароль обязателен для заполнения")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        public string? UserPassword { get; set; }

        [Required(ErrorMessage = "Роль обязательна для заполнения")]
        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать роль")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Фамилия обязательна для заполнения")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 100 символов")]
        [RegularExpression(@"^[а-яА-ЯёЁa-zA-Z\-]+$", ErrorMessage = "Фамилия может содержать только буквы и дефис")]
        public string? UserSurname { get; set; }

        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 100 символов")]
        [RegularExpression(@"^[а-яА-ЯёЁa-zA-Z\-]+$", ErrorMessage = "Имя может содержать только буквы и дефис")]
        public string? UserName { get; set; }

        [StringLength(100, ErrorMessage = "Отчество не должно превышать 100 символов")]
        [RegularExpression(@"^[а-яА-ЯёЁa-zA-Z\-]*$", ErrorMessage = "Отчество может содержать только буквы и дефис")]
        public string? UserPatronymic { get; set; }

        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        [StringLength(255, ErrorMessage = "Email не должен превышать 255 символов")]
        public string? UserEmail { get; set; }

        [StringLength(500, ErrorMessage = "Путь к фото не должен превышать 500 символов")]
        public string? UserPhoto { get; set; }

        [RegularExpression(@"^\d{4}$", ErrorMessage = "Серия паспорта должна содержать 4 цифры")]
        public string? UserPassportSeries { get; set; }

        [RegularExpression(@"^\d{6}$", ErrorMessage = "Номер паспорта должен содержать 6 цифр")]
        public string? UserPassportNumber { get; set; }

        [StringLength(500, ErrorMessage = "Поле 'Кем выдан' не должно превышать 500 символов")]
        public string? UserPassportIssuedBy { get; set; }

        public bool IsTwoFactorEnabled { get; set; } = false;

        public virtual Role? Role { get; set; }

        public string FullName => $"{UserSurname} {UserName} {UserPatronymic}".Trim();

        public string GetFullName()
        {
            string fullName = UserSurname ?? "";
            if (!string.IsNullOrEmpty(UserName))
            {
                fullName += " " + UserName;
            }
            if (!string.IsNullOrEmpty(UserPatronymic))
            {
                fullName += " " + UserPatronymic;
            }
            return fullName.Trim();
        }
    }
}

