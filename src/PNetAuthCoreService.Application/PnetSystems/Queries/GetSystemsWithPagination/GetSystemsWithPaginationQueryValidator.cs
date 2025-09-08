using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PNetAuthCoreService.Application.PnetSystems.Queries.GetSystemsWithPagination
{
    public class GetSystemsWithPaginationQueryValidator : AbstractValidator<GetSystemsWithPagination>
    {

        public GetSystemsWithPaginationQueryValidator()
        {
            RuleFor(x => x.PageNumber)
               .GreaterThanOrEqualTo(1).WithMessage("PageNumber debe ser mayor igual a 1.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("PageSize debe ser mayor igual a 1.");
        }

    }

}
