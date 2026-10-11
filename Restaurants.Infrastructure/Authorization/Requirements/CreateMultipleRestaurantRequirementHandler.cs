using Microsoft.AspNetCore.Authorization;
using Restaurants.Application.Users;
using Restaurants.Domain.Repository;

namespace Restaurants.Infrastructure.Authorization.Requirements
{
    public class CreateMultipleRestaurantRequirementHandler(IRestaurantRepository restaurantRepository ,
        IUserContext userContext) : AuthorizationHandler<CreateMultipleRestaurantRequirement>
    {
        protected  override async Task HandleRequirementAsync(AuthorizationHandlerContext context, CreateMultipleRestaurantRequirement requirement)
        {
            var currentUser = userContext.GetCurrentUser();
            var restaurants = await restaurantRepository.GetAllAsync();

            var userRestaurantsCreated = restaurants.Count(r => r.OwnerId == currentUser!.Id);


            if(userRestaurantsCreated >= requirement.MinimumRestaurantsCreated)
            {
                context.Succeed(requirement);
            }
            else
            {
                context.Fail();
            }
        
        }
    }
}
