# Валидация модели User (Сотрудники)

## Описание

Валидация модели User реализована с использованием атрибутов из пространства имен `System.ComponentModel.DataAnnotations`.

## Правила валидации

### UserLogin (Логин)
- **Required**: Обязательное поле
- **StringLength**: От 3 до 50 символов
- **Сообщение об ошибке**: "Логин должен содержать от 3 до 50 символов"

### UserPassword (Пароль)
- **Required**: Обязательное поле
- **StringLength**: Минимум 6 символов, максимум 100
- **Сообщение об ошибке**: "Пароль должен содержать минимум 6 символов"

### RoleId (Роль)
- **Required**: Обязательное поле
- **Range**: От 1 до int.MaxValue
- **Сообщение об ошибке**: "Необходимо выбрать роль"

### UserSurname (Фамилия)
- **Required**: Обязательное поле
- **StringLength**: От 2 до 100 символов
- **RegularExpression**: Только буквы (кириллица/латиница) и дефис
- **Сообщение об ошибке**: "Фамилия может содержать только буквы и дефис"

### UserName (Имя)
- **Required**: Обязательное поле
- **StringLength**: От 2 до 100 символов
- **RegularExpression**: Только буквы (кириллица/латиница) и дефис
- **Сообщение об ошибке**: "Имя может содержать только буквы и дефис"

### UserPatronymic (Отчество)
- **StringLength**: Максимум 100 символов (необязательное поле)
- **RegularExpression**: Только буквы (кириллица/латиница) и дефис
- **Сообщение об ошибке**: "Отчество может содержать только буквы и дефис"

### UserEmail (Email)
- **EmailAddress**: Проверка формата email
- **StringLength**: Максимум 255 символов
- **Сообщение об ошибке**: "Некорректный формат email"

### UserPhoto (Фото)
- **StringLength**: Максимум 500 символов

## Использование валидатора

```csharp
var validator = new UserValidator();
var user = new User
{
    UserLogin = "admin",
    UserPassword = "password123",
    UserSurname = "Иванов",
    UserName = "Иван",
    RoleId = 1
};

// Проверка валидности
if (!validator.IsValid(user, out var errors))
{
    string errorMessage = validator.GetErrorMessages(user);
    MessageBox.Show(errorMessage, "Ошибка валидации");
}
```

## Методы класса UserValidator

### Validate(User user)
Возвращает список всех ошибок валидации.

### IsValid(User user, out List<ValidationResult> errors)
Проверяет валидность объекта и возвращает true/false.

### GetErrorMessages(User user)
Возвращает строку со всеми сообщениями об ошибках, разделенными переносом строки.
