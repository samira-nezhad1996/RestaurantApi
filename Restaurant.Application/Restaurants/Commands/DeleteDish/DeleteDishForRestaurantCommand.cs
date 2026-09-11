using MediatR;

namespace Restaurants.Application.Restaurants.Commands.DeleteDish
{
    public class DeleteDishForRestaurantCommand(int restaurantId) : IRequest
    {
        public int RestaurantId { get; } = restaurantId;
    }
}
