using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface IDateTimeHelper
    {
        DateTime ToDateOnly(DateTime date);
        DateTime? ToDateOnly(DateTime? date);
    }
}
