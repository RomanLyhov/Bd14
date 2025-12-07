using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BDLyh.Validation
{
    class NameUser : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string text = value?.ToString() ?? "";

            if (text == string.Empty)
            {
                return new ValidationResult(false, "Обязательно заполните поле");
            }

            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                    return new ValidationResult(false, "Только буквы");
            }

            return ValidationResult.ValidResult;
        }
    }
}
