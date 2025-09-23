using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Interfaces.Services
{
    public interface IApiKeyService
    {

        string GenerateFixedApiKey();
        string HashApiKey(string apiKey);
        bool VerifyApiKey(string apiKey, string hashedApiKey);
        Task<bool> ValidateSystemApiKey(string systemCode, string apiKey);
    }
}
