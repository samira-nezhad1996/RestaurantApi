using AutoMapper;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.DTOs
{
    public class DishesProfile:Profile
    {
        public DishesProfile()
        {
            CreateMap<Dish, DishDto>();
        }
    }
}
