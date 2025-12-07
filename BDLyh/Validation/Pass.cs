using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace BDLyh.Validation
{
    internal class Pass : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var password = (value ?? "").ToString();
            if (string.IsNullOrWhiteSpace(password))
                return new ValidationResult(false, "Обязательно заполните поле");

            if (string.IsNullOrEmpty(password))
                return new ValidationResult(false, "Введите пароль");

            if (password.Length < 8)
                return new ValidationResult(false, "Пароль слишком короткий");

            if (!password.Any(char.IsDigit))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну цифру");

            if (!password.Any(char.IsUpper))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну заглавную букву");

            if (!password.Any(char.IsLower))
                return new ValidationResult(false, "Пароль должен содержать хотя бы одну строчную букву");

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                return new ValidationResult(false, "Пароль должен содержать хотя бы один специальный символ");
            return ValidationResult.ValidResult;
        }
    }
}