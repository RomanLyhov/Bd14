using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BDLyh.Validation
{
    internal class UserValid : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = value?.ToString() ?? "";


            if (string.IsNullOrWhiteSpace(input))
                return new ValidationResult(false, "Обязательно заполните поле");


            if (input.Length != 5)
                return new ValidationResult(false, "Неверный login пользователя");

            return ValidationResult.ValidResult;
        }
    }
}
