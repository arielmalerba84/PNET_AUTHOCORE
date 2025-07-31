using PNetAuthCoreService.Application.AuthCore.Queries.GetRolByName;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.AuthCore.Queries.GetRolesByName
{
     public class GetRolesByNameWithPaginationQueryValidator : AbstractValidator<GetRolesByNameWithPaginationQuery>
    {
        public GetRolesByNameWithPaginationQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("PageSize at least greater than or equal to 1.");
        }
    }
}
