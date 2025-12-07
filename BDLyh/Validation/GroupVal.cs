using BDLyh.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace BDLyh.Validation
{
    public class GroupVal : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string name = value?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                return new ValidationResult(false, "Нужно ввести название группы");
            }

            if (name.Length < 2)
            {
                return new ValidationResult(false, "Название слишком короткое");
            }

            if (name.Length > 50)
            {
                return new ValidationResult(false, "Название слишком длинное");
            }

            try
            {
                using (var db = new AppDbContext())
                {

                    bool exists = db.InterestGroups.Any(g => g.Title == name);

                    if (exists)
                    {
                        return new ValidationResult(false, "Такая группа уже есть");
                    }
                }
            }
            catch
            {
                return ValidationResult.ValidResult;
            }

            return ValidationResult.ValidResult;
        }
    }
    
}
