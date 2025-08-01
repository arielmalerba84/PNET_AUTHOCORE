namespace PNetAuthCoreService.Application.Role.Queries.GetAuthCoreWithPagination;

public class GetAuthCoreWithPaginationQueryValidator : AbstractValidator<GetAuthCoreWithPagination>
{
    public GetAuthCoreWithPaginationQueryValidator()
    {

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("PageNumber debe ser mayor o igual a uno.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage("PageSize debe ser mayor o igual a uno.");
    }

     
}
