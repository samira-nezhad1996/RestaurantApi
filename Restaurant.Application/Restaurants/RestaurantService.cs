using AutoMapper;
using Microsoft.Extensions.Logging;
using Restaurants.Application.DTOs;
using Restaurants.Domain.Repository;

namespace Restaurants.Application.Restaurants
{
    internal class RestaurantService(IRestaurantRepository restaurantRepository ,
        ILogger<RestaurantService> logger , IMapper mapper) : IRestaurantService
    {
        public async Task<IEnumerable<RestaurantDto>> GetAllRestaurants()
        {
            logger.LogInformation("Getting All Restaurants");
            var restaurants = await restaurantRepository.GetAllAsync();
            var restaurantDtos = mapper.Map<IEnumerable<RestaurantDto>>(restaurants);
           

            return restaurantDtos!;
        }

        public async Task<RestaurantDto?> GetById(int id)
        {
            logger.LogInformation($"Getting  Restaurants{id}");
            var restaurant = await restaurantRepository.GetByIdAsync(id);

            var restaurantDto = mapper.Map<RestaurantDto?>(restaurant);
            return restaurantDto;
        }
    }
}
