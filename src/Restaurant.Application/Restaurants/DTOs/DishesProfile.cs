using AutoMapper;
using Restaurants.Application.Restaurants.Commands.CreateDish;
using Restaurants.Domain.Entities;

namespace Restaurants.Application.Restaurants.DTOs
{
    public class DishesProfile:Profile
    {
        public DishesProfile()
        {

            CreateMap<CreateDishCommand, Dish>();
            CreateMap<Dish, DishDto>();
        }
    }
}
