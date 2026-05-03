using System;
using System.Data;

namespace CafeCongManagement.Helpers
{
    public static class PaginationHelper
    {
        public const int DefaultPageSize = 20;
        public const int MaxPageSize = 100;

        public static int NormalizePageSize(decimal value)
        {
            return Math.Max(1, Math.Min(MaxPageSize, (int)value));
        }

        public static int GetTotalPages(int totalRows, int pageSize)
        {
            if (totalRows <= 0)
                return 1;

            return (int)Math.Ceiling(totalRows / (double)Math.Max(1, pageSize));
        }

        public static DataTable Slice(DataTable source, int pageIndex, int pageSize)
        {
            var result = source.Clone();
            var safePageSize = NormalizePageSize(pageSize);
            var safePageIndex = Math.Max(1, pageIndex);
            var start = (safePageIndex - 1) * safePageSize;

            for (var i = start; i < Math.Min(start + safePageSize, source.Rows.Count); i++)
            {
                result.ImportRow(source.Rows[i]);
            }

            return result;
        }
    }
}
