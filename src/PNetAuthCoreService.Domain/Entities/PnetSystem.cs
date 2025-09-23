using PNet.Framework.Domain.Common;
using PNet.Framework.Domain.Interfaces;

namespace PNetAuthCoreService.Domain.Entities
{
    [Auditable]

[Auditable]

public class PNetSystem : BaseEntity, ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SystemXApiKey { get; set; } = string.Empty;
    public string SystemCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
    public bool IsEnabled { get; set; } = true;

<<<<<<<<< Temporary merge branch 1
    public ICollection<Perfil> Perfiles { get; set; } = new List<Perfil>();
    public ICollection<UserPnetSystem> UserSystems { get; set; } = new List<UserPnetSystem>();
=========
    [Auditable]
    public class PNetSystem : BaseEntity, ISoftDeletable
    {
        public bool IsDeleted { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string SystemXApiKey { get; set; } = string.Empty;
        public string SystemCode { get; set; } = string.Empty ;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdateAt { get; set; }
        public bool IsEnabled { get; set; } = true;
        public ICollection<Perfil> Perfiles { get; set; } = new List<Perfil>();
        public ICollection<Rol> Roles { get; set; } = new List<Rol>();

        public string RegistrationXApiKey { get; set; } = string.Empty;

        public ICollection<UserPNetSystem> UserPNetSystems { get; set; } = new List<UserPNetSystem>();

    }
}
