using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Aplication.Interfaces.Repositories.Base;
using PNet.Framework.Helpers.Utilities;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.Profile.Dto;
using PNetAuthCoreService.Application.Role.Dto;
using PNetAuthCoreService.Domain.Entities;
using PNetAuthCoreService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Infrastructure.Repositories
{
    public class PerfilRepository : BaseRepository<Perfil>, IPerfilRepository
    {
        private readonly ApplicationDbContext _contextDB;

        public PerfilRepository(ApplicationDbContext context) : base(context)
        {
            _contextDB = context;
        }

        public async Task<IList<Perfil>> GetActivosAsync()
        {
            var now = DateTime.UtcNow.ToArgentinaTime();
            return await _dbSet
             .Where(r => !r.IsDeleted
                         && r.DateFrom <= now
                         && (r.DateTo == null || r.DateTo > now))
             .ToListAsync();
        }

        public IQueryable<Perfil> GetAllPerfilQuery(string? name, DateTime? dateFrom, DateTime? dateTo, int? systemId)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            // Filtros condicionales
            if (!string.IsNullOrWhiteSpace(name))
            {
                var filterName = name.Trim().ToLower();
                query = query.Where(s => s.Name.ToLower().Contains(filterName));
            }


            if (systemId > 0)
            {
                query = query.Where(s => s.PNetSystemId == systemId);
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(s => s.DateFrom.Date >= dateFrom.Value.Date);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(s => s.DateFrom.Date <= dateTo.Value.Date);
            }


            return query
                .OrderBy(s => s.Name)
                .Select(s => new Perfil
                {
                    Id = s.Id,
                    Name = s.Name,
                    // Code = s.Code,
                    Description = s.Description,
                    DateFrom = s.DateFrom,
                    DateTo = s.DateTo,
                    PNetSystemId = s.PNetSystemId,
                    CreatedAt = s.CreatedAt,
                    UpdateAt = s.UpdateAt,

                });
        }

        public IQueryable<Perfil> GetAllQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public IQueryable<Perfil> GetAllQueryableByName(string name)
        {
            return _dbSet.Where(x => x.Name.Contains(name));
        }

        // PARA QUE NO GENERE ERROR DE TRACKING LO USO EN EL VALIDADOR UPDATE PARA QUE NO FALLE CUANDO EL HANDLE QUIERA ACTUALIZAR
        public async Task<Perfil?> GetByIdAsNoTrackingAsync(int profileId)
        {
            return await _dbSet
               .AsNoTracking()
               .FirstOrDefaultAsync(x => x.Id == profileId);

        }

        public async Task<IList<LookupDto>> GetAllWithSelectAsync(int? PNetSystemId, int? ProfileId)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            if (PNetSystemId > 0)
            {
                query = query.Where(p => p.PNetSystemId == PNetSystemId);

            }

            if (ProfileId > 0)
            {
                query = query.Where(p => p.Id == ProfileId);
            }

   
                return await query.Select(p => new LookupDto
                {
                    Id = p.Id,
                    Description = p.Name

                }).ToListAsync();

            }
        }
    }

