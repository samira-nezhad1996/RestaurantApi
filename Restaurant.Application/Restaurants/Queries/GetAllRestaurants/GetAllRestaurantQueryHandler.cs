using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurants.Application.Restaurants.DTOs;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants
{
    public class GetAllRestaurantQueryHandler (ILogger<GetAllRestaurantQueryHandler> logger ,
        IMapper mapper , IRestaurantRepository restaurantRepository): IRequestHandler<GetAllRestaurantQuery, IEnumerable<RestaurantDto>>
    {
       public async Task<IEnumerable<RestaurantDto>> Handle (GetAllRestaurantQuery request , CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting All Restaurants");
            var restaurants = await restaurantRepository.GetAllAsync();
            var restaurantDtos = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
            return restaurantDtos;
        }

      
    }
}
