using FluentValidation;
using Restaurants.Application.Restaurants.DTOs;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants
{
    public class GetAllRestaurantQueryValidator : AbstractValidator<GetAllRestaurantQuery>
    {
        private int[] allowPageSize = [5, 10, 15, 30];
        private string[] allowedSortByColumnNames = [nameof(RestaurantDto.Name) ,
         nameof(RestaurantDto.Category),
        nameof(RestaurantDto.Description)];
        public GetAllRestaurantQueryValidator()
        {
            RuleFor(r => r.PageNumber)
                .GreaterThanOrEqualTo(1);

            RuleFor(r => r.PageSize)
                .Must(value => allowPageSize.Contains(value))
                .WithMessage($"Page size must be in [{string.Join(",", allowPageSize)}]");

            RuleFor(r => r.SortBy)
                .Must(value => allowedSortByColumnNames.Contains(value))
                .When(q=>q.SortBy != null)
                .WithMessage($"Sort By is optional or must be in [{string.Join(",", allowedSortByColumnNames)}]");
        }
    }
}
