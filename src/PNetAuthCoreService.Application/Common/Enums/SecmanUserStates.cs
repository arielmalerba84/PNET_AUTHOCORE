using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Common.Enums
{
    public static class SecmanUserStates
    {
        public const string PendingApproval = "1";
        public const string Active = "2";
        public const string Inactive = "3";
        public const string Blocked = "4";
        public const string Disabled = "5";
        public const string Suspended = "6";
        public const string Rejected = "7";

        public static string GetStatusDescription(string status)
        {
            return status switch
            {
                PendingApproval => "Pendiente de aprobación",
                Active => "Activo",
                Inactive => "Baja",
                Blocked => "Bloqueado",
                Disabled => "Inhabilitado",
                Suspended => "Suspendido",
                Rejected => "Desaprobado",
                _ => "Estado desconocido"
            };
        }
    }
}
