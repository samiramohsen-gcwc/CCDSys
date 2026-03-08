using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template.CompanyData
{
    public enum Quarter
    {
        First = 1,
        Second = 2,
        Third = 3,
        Forth = 4
    }

    public static class QuarterExtensions
    {
        public static string ToFriendlyString(this Quarter q)
        {
            switch (q)
            {
                case Quarter.First:
                    return "الربع الاول";
                case Quarter.Second:
                    return "الربع الثاني";
                case Quarter.Third:
                    return "الربع الثالث";
                case Quarter.Forth:
                    return "الربع الرابع";
                default:
                    return "-----";
            }
        }
    }
}
