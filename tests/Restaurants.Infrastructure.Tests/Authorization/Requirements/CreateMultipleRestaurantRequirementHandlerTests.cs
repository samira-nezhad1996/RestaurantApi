using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Moq;
using Restaurants.Application.Users;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repository;
using System.Threading.Tasks;
using Xunit;

namespace Restaurants.Infrastructure.Authorization.Requirements.Tests
{
    public class CreateMultipleRestaurantRequirementHandlerTests
    {
        [Fact()]
        public async Task HandleRequirementAsync_UserHasCreatedMultipleRestaurants_ShouldSucceed()
        {

            // arrange

            var currentUser = new CurrentUser("1", "test@test.com", [], null, null);
            var userContextMock = new Mock<IUserContext>();
            userContextMock.Setup(m => m.GetCurrentUser()).Returns(currentUser);

            var restaurants = new List<Restaurant>()
            {
                new()
                {
                    OwnerId = currentUser.Id,
                },
                new()
                {
                     OwnerId = currentUser.Id,
                },
                new()
                {
                     OwnerId = "2"
                }
            };

            var restaurantRepositoryMock = new Mock<IRestaurantRepository>();
            restaurantRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(restaurants);

            var requirement = new CreateMultipleRestaurantRequirement(2);
            var handler = new CreateMultipleRestaurantRequirementHandler(restaurantRepositoryMock.Object,
             userContextMock.Object);

            var context = new AuthorizationHandlerContext([requirement], null, null);

            //act
            await handler.HandleAsync(context);

            // assert

            context.HasSucceeded.Should().BeTrue();
        }
        [Fact()]
        public async Task HandleRequirementAsync_UserHasCreatedMultipleRestaurants_ShouldFail()
        {

            // arrange

            var currentUser = new CurrentUser("1", "test@test.com", [], null, null);
            var userContextMock = new Mock<IUserContext>();
            userContextMock.Setup(m => m.GetCurrentUser()).Returns(currentUser);

            var restaurants = new List<Restaurant>()
            {
                new()
                {
                    OwnerId = currentUser.Id,
                },
                new()
                {
                     OwnerId = "2"
                }
            };

            var restaurantRepositoryMock = new Mock<IRestaurantRepository>();
            restaurantRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(restaurants);

            var requirement = new CreateMultipleRestaurantRequirement(2);
            var handler = new CreateMultipleRestaurantRequirementHandler(restaurantRepositoryMock.Object,
             userContextMock.Object);

            var context = new AuthorizationHandlerContext([requirement], null, null);

            //act
            await handler.HandleAsync(context);

            // assert

            context.HasSucceeded.Should().BeFalse();
            context.HasFailed.Should().BeTrue();
        }
    }
}