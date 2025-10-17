using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Common.Audit
{
    public static class AuditCodes
    {
        // Códigos para cada entidad
        public const string SYSTEMS = "SYS";
        public const string USERS = "USR";
        public const string ROLES = "ROL";
        public const string PROFILES = "PRF";
        public const string PROFILES_ROLES = "PRL"; // ProfilesRoles
        public const string USER_SYSTEMS = "USY"; // UsersPNetSystems
        public const string USER_SYSTEMS_PROFILES = "USP"; // UsersPNetSystemsProfiles

        // Diccionario para mapear códigos a nombres de tabla (para uso interno)
        private static readonly Dictionary<string, string> CodeToTableMap = new()
    {
        { SYSTEMS, "PNetSystems" },
        { USERS, "Users" },
        { ROLES, "Roles" },
        { PROFILES, "Profiles" },
        { PROFILES_ROLES, "ProfilesRoles" },
        { USER_SYSTEMS, "UsersPNetSystems" },
        { USER_SYSTEMS_PROFILES, "UsersPNetSystemsProfiles" }
    };

        // Diccionario inverso para obtener código desde tabla
        private static readonly Dictionary<string, string> TableToCodeMap =
            CodeToTableMap.ToDictionary(x => x.Value, x => x.Key);

        public static string? GetTableName(string code)
        {
            return CodeToTableMap.TryGetValue(code, out var tableName) ? tableName : null;
        }

        public static string? GetCode(string tableName)
        {
            return TableToCodeMap.TryGetValue(tableName, out var code) ? code : null;
        }

        public static bool IsValidCode(string code)
        {
            return CodeToTableMap.ContainsKey(code);
        }
    }
}
