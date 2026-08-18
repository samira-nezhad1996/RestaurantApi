using FluentValidation;
using Restaurants.Application.Restaurants.DTOs;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant
{
    public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
    {
        private readonly List<string> validCategories = ["Italian", "Mexican", "Japanese", "American", "Indian"];
        public CreateRestaurantCommandValidator()
        {
            RuleFor(dto => dto.Name)
                .Length(3, 100);

            RuleFor(dto => dto.Category)
                .Must(validCategories.Contains)
                .WithMessage("Invalid category . Please choose from the valid categories");


                //.Custom((value, context) =>
                //{
                //    var isValidCategory = validCategories.Contains(value);
                //    if (!isValidCategory)
                //    {
                //        context.AddFailure("Category" ,"Invalid category . Please choose from the valid categories" )
                //    }
                //});


            //RuleFor(dto => dto.Description)
            //    .NotEmpty().WithMessage("Description is Required");

            //RuleFor(dto => dto.Category)
            //  .NotEmpty().WithMessage("Insert a valid category");

            RuleFor(dto => dto.ContactEmail)
                .EmailAddress().WithMessage("Please Provide a valid email address");

            RuleFor(dto => dto.PostalCode)
                .Matches(@"^\d{2}-\d{3}$").WithMessage("Please Provide a valid Phostal code (xx-xxx)");

        }
    }
}
