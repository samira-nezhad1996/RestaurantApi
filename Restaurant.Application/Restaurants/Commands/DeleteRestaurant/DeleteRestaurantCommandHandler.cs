using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Domain.Repository;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.Commands.DeleteRestaurant
{
    public class DeleteRestaurantCommandHandler(ILogger<DeleteRestaurantCommandHandler> logger,
        IRestaurantRepository restaurantRepository) 
        : IRequestHandler<DeleteRestaurantCommand >
    {
        public async Task Handle(DeleteRestaurantCommand request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Deleting Restaurant with:{RestaurantId}", request.Id);

            var restaurant = await restaurantRepository.GetByIdAsync(request.Id);

            if (restaurant is null)
                throw new NotFoundException(nameof(Restaurant), request.Id.ToString());

            await restaurantRepository.Delete(restaurant);

        }
    }
}
