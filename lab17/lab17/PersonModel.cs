using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace lab17
{
    public class PersonModel: IDataErrorInfo
    {
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Position { get; set; } = string.Empty;
        public string this[string columnName]
        {
            get
            {
                string error = String.Empty;
                switch (columnName)
                {
                    case "Age":
                        if((Age < 0) || (Age > 100))
                        {
                            error = "Возраст должен быть больше 0 и меьнше 100";
                        }
                        break;
                    case "Name":
                        if (string.IsNullOrWhiteSpace(columnName) ||
                            !Regex.IsMatch(Name, @"\A[А-Яа-яЁё ]+\z"))
                        {
                            return "Введите имя русскими буквами и пробелами.";
                        }
                        break;
                    case "Position":
                        break;
                }
                return error;
            }
        }
        public string Error
        {
            get { throw new NotImplementedException(); }
        }
    }
}
