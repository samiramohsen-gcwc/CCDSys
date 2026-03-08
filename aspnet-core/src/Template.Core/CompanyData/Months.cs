using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData
{
    public enum Months
    {
        January = 1,
        February = 2, 
        March = 3, 
        April = 4, 
        May = 5, 
        June = 6, 
        July = 7, 
        August = 8, 
        September = 9, 
        October = 10, 
        November = 11, 
        December = 12
    }

    public static class MonthsExtensions
    {
        public static string ToFriendlyString(this Months m)
        {
            switch (m)
            {
                case Months.January:
                    return "يناير";
                case Months.February:
                    return "فبراير";
                case Months.March:
                    return "مارس";
                case Months.April:
                    return "ابريل";
                case Months.May:
                    return "مايو";
                case Months.June:
                    return "يونيه";
                case Months.July:
                    return "يوليو";
                case Months.August:
                    return "اغسطس";
                case Months.September:
                    return "سبتمبر";
                case Months.October:
                    return "اكتوبر";
                case Months.November:
                    return "نوفمبر";
                case Months.December:
                    return "ديسمبر";
                default:
                    return "-----";
            }
        }
    }
}
