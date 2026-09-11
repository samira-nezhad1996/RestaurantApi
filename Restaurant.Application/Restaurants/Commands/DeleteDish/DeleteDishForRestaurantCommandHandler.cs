using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Restaurants.Commands.DeleteDish
{
    public class DeleteDishForRestaurantCommandHandler(ILogger<DeleteDishForRestaurantCommandHandler> logger,
        IMapper mapper,
        IRestaurantRepository restaurantRepository ,
        IDishesRepository dishesRepository) : IRequestHandler<DeleteDishForRestaurantCommand>
    {
        public async Task Handle(DeleteDishForRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogWarning("Removing all dishes from Restaurant:{RestaurantId}", request.RestaurantId);

            var restaurant = await restaurantRepository.GetByIdAsync(request.RestaurantId);
            if (restaurant == null) throw new NotFoundException(nameof(Restaurant), request.RestaurantId.ToString());

            await dishesRepository.Delete(restaurant.Dishes);

        }
    }
}
