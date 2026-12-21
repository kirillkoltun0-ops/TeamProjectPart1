using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TeamProjectPart1
{
    internal class Person
    {
        private string firstname;
        private string lastname;
        private DateTime birthday;
        public Person(string firstname, string lastname, DateTime birthday)
        {
            FirstName=firstname;
            LastName=lastname;
            Birthday=birthday;
        }
        public Person() : this("Неизвестно", "Неизвестно", DateTime.MinValue)
        { }
        public string FirstName { 
            get { return firstname; }
            set {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("Имя не может быть пустым");
                }
                else { 
                    firstname = value;
                }
            }
        }
        public string LastName {
            get { return lastname; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("Фамилия не может быть пустая");
                }
                else
                {
                    lastname = value;
                }
            }
        }

        public DateTime Birthday { 
            get { return birthday;}
            set {
                if (value > DateTime.Now)
                {
                    throw new DateTimeException($"Дата рождения не может быть позже текущей.", value);
                }
                else { 
                    birthday = value;
                }
            }
        }
        public int BirthYear
        {
            get=>Birthday.Year;
            set {
                Birthday = new DateTime(value,Birthday.Month,Birthday.Day);
            }
        }
        public override string ToString()
        {
            return $"Имя: {FirstName}, Фамилия: {LastName} Дата рождения: {Birthday}, Год: {BirthYear}.";
        }
        public virtual string ToShortString()
        {
            return $"Имя: {FirstName}, Фамилия: {LastName}.";
        }



    }
}
