using System.Globalization;

namespace CafeCongManagement.Helpers
{
    public static class FormatHelper
    {
        public static string ToVnd(decimal value)
        {
            return string.Format(CultureInfo.GetCultureInfo("vi-VN"), "{0:N0} đ", value);
        }
    }
}
