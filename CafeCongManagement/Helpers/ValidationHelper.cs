using System;
using System.Text.RegularExpressions;

namespace CafeCongManagement.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsPhoneNumberValid(string phone)
        {
            return Regex.IsMatch(phone.Trim(), "^[0-9]{10}$");
        }

        public static bool IsNonNegativeDecimal(decimal value)
        {
            return value >= 0;
        }

        public static bool IsPastDate(DateTime date)
        {
            return date < DateTime.Now.Date;
        }

        public static bool IsGenderValid(string gender)
        {
            return gender == "Nam" || gender == "Nữ";
        }
    }
}
