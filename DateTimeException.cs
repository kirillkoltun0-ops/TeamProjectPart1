using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TeamProjectPart1
{
    internal class DateTimeException : Exception
    {
        private DateTime invalidDate;
        public DateTime InvalidDate
        {
            get { return invalidDate; }
        }
        public DateTimeException(string message,DateTime invalidDate) : base(message) 
        {
            this.invalidDate=invalidDate;
        }
    }
}
