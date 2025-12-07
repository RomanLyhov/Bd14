using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BDLyh.Validation
{
    internal class Email : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var email = (value ?? "").ToString().Trim();

            if (string.IsNullOrWhiteSpace(email))
                return new ValidationResult(false, "Email обязателен для заполнения");

            if (!email.Contains("@"))
                return new ValidationResult(false, "Email должен содержать символ @");
            return ValidationResult.ValidResult;
        }
    }
}
