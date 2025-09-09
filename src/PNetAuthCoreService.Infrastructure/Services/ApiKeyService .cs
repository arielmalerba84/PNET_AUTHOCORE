using Microsoft.Extensions.Logging;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Services
{
    public class ApiKeyService : IApiKeyService
    {
        private readonly IPnetSystemRepository _systemRepository;
        private readonly ILogger<ApiKeyService> _logger;

        public ApiKeyService(IPnetSystemRepository systemRepository, ILogger<ApiKeyService> logger)
        {
            _systemRepository = systemRepository;
            _logger = logger;
        }

        public string GenerateFixedApiKey()
        {
            
            return Guid.NewGuid().ToString().ToUpper();
        }

        public string HashApiKey(string apiKey)
        {
            // Usar un algoritmo de hashing simple
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(apiKey));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public bool VerifyApiKey(string apiKey, string hashedApiKey)
        {
            var computedHash = HashApiKey(apiKey);
            return computedHash == hashedApiKey;
        }

        public async Task<bool> ValidateSystemApiKey(string systemCode, string apiKey)
        {
            var system = await _systemRepository.GetOneAsync(s => s.SystemCode == systemCode);

            if (system == null || string.IsNullOrEmpty(system.SystemXApiKey))
                return false;

            return VerifyApiKey(apiKey, system.SystemXApiKey);
        }
    }
}
