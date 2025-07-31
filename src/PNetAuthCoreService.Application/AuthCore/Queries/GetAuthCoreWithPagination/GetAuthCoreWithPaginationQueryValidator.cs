namespace PNetAuthCoreService.Application.AuthCore.Queries.GetAuthCoreWithPagination;

public class GetAuthCoreWithPaginationQueryValidator : AbstractValidator<GetAuthCoreWithPagination>
{
    public GetAuthCoreWithPaginationQueryValidator()
    {

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("PageNumber at least greater than or equal to 1.");

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage("PageSize at least greater than or equal to 1.");
    }

     
}
