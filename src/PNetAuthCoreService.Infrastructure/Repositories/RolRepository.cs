using Microsoft.EntityFrameworkCore;
using PNet.Framework.Aplication.Common.Models;
using PNet.Framework.Helpers.Utilities;
using PNet.Framework.Infrastructure.Repositories;
using PNetAuthCoreService.Application.Interfaces.Repositories;
using PNetAuthCoreService.Application.PNetSystems.Dto;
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
    public class RolRepository : BaseRepository<Rol>, IRolRepository
    {

        protected readonly ApplicationDbContext _contextDB;
        public RolRepository(ApplicationDbContext context) : base(context)
        {

            _contextDB = context;
        }


        public IQueryable<Rol> GetAllQueryableByName(string name)
        {
            return _dbSet.Where(x => x.Name.Contains(name));
        }

        public IQueryable<Rol> GetAllQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public async Task<List<Rol>> GetByIdsAsync(List<int> roleIds)
        {
            return await _dbSet
                .Where(r => roleIds.Contains(r.Id) && !r.IsDeleted)
                .ToListAsync();
        }

        public IQueryable<RolDto> GetAllRolQuery(string? name, DateTime? dateFrom, DateTime? dateTo, int? systemId)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            // Filtros condicionales
            if (!string.IsNullOrWhiteSpace(name))
            {
                var filterName = name.Trim().ToLower();
                query = query.Where(s => s.Name.ToLower().Contains(filterName));
            }

            if (dateFrom.HasValue)
            {
                query = query.Where(s => s.DateFrom >= dateFrom.Value);
            }

            if (dateTo.HasValue)
            {
                query = query.Where(s => s.DateFrom <= dateTo.Value);
            }


            return query
                .OrderBy(s => s.Name)
                .Select(s => new RolDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Code = s.Code,
                    Description = s.Description,
                    DateFrom = s.DateFrom,
                    DateTo = s.DateTo,
                    PNetSystemId = s.PNetSystemId,
                    CreatedAt = s.CreatedAt,
                    UpdateAt = s.UpdateAt,
            
                });

        }

        public async Task<IList<LookupDto>> GetAllWithSelectAsync(int? PNetSystemId, int? RoleId)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            if (PNetSystemId > 0)
            {
                query = query.Where(p => p.PNetSystemId == PNetSystemId);

            }

            if (RoleId > 0)
            {
                query = query.Where(p => p.Id == RoleId);
            }


            return await query.Select(p => new LookupDto
            {
                Id = p.Id,
                Description = p.Name

            }).ToListAsync();

        }
    }
}
