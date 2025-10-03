using PNetAuthCoreService.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Common.Services
{
    public class DateTimeHelper : IDateTimeHelper
    {
        public DateTime ToDateOnly(DateTime date) => date.Date;
        public DateTime? ToDateOnly(DateTime? date) => date?.Date;
    }
}
