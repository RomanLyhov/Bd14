using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BDLyh.Validation
{
    internal class DatePick : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Выберите дату");
            }

            if (value is DateTime date)
            {
                if (date > DateTime.Now)
                {
                    return new ValidationResult(false, "Дата не может быть в будущем");
                }
            }
            return ValidationResult.ValidResult;
        }
    }
}
