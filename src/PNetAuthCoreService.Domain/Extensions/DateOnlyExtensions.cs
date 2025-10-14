using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Domain.Extensions
{
    public static class DateOnlyExtensions
    {
        public static DateTime ToDateOnly(this DateTime date) => date.Date;

        public static DateTime? ToDateOnly(this DateTime? date) => date?.Date;
    }
}
