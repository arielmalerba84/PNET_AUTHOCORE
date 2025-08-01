using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.Profile.Queries.GetAllPerfiles
{
    public class GetAllPerfilesWithPaginationQueryValidator : AbstractValidator<GetAllPerfilesWithPaginationQuery>
    {
        public GetAllPerfilesWithPaginationQueryValidator()
        {
            RuleFor(x => x.PageNumber)
             .GreaterThanOrEqualTo(1).WithMessage("PageNumber debe ser mayor o igual a uno.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("PageSize debe ser mayor o igual a uno.");
        }
    }
}
