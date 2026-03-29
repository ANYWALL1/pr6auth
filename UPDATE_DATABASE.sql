-- Скрипт для добавления полей ФИО в таблицу User
-- Выполните этот скрипт в SQL Server Management Studio или другом клиенте SQL Server

USE RullDB;
GO

-- Добавление полей для хранения ФИО пользователя
ALTER TABLE [User]
ADD UserSurname NVARCHAR(100) NULL,
    UserName NVARCHAR(100) NULL,
    UserPatronymic NVARCHAR(100) NULL;
GO

-- Добавление полей Email и Photo (для интерфейса администратора)
ALTER TABLE [User]
ADD UserEmail NVARCHAR(255) NULL,
    UserPhoto NVARCHAR(500) NULL;
GO

-- Добавление поля для двухфакторной аутентификации
ALTER TABLE [User]
ADD IsTwoFactorEnabled BIT NOT NULL DEFAULT 0;
GO

-- Пример обновления существующих пользователей (опционально)
-- UPDATE [User] SET UserSurname = 'Иванов', UserName = 'Иван', UserPatronymic = 'Иванович' WHERE UserId = 1;
-- UPDATE [User] SET UserSurname = 'Петров', UserName = 'Петр', UserPatronymic = 'Петрович' WHERE UserId = 2;
