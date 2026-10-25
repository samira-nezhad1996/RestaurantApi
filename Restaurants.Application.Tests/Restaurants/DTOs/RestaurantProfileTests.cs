using AutoMapper;
using FluentAssertions;
using Restaurants.Application.Restaurants.Commands.CreateRestaurant;
using Restaurants.Domain.Entities;
using Xunit;


namespace Restaurants.Application.Restaurants.DTOs.Tests
{
    public class RestaurantProfileTests
    {
        [Fact()]
        public void CreateMap_ForRestaurantToRestaurantDto_MapsCorrectly()
        {
            //arrange 
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<RestaurantProfile>();
            });
            var mapper = configuration.CreateMapper();

            var restaurant = new Restaurant()
            {
                Id = 1,
                Name = "Test Restaurant",
                Description = "Test Description",
                Category = "Test Category",
                HasDelivery = true,
                ContactEmail = "Test@test.com",
                ContactNumber = "1234567",
                Address = new Address
                {
                    City = "Test City",
                    Street = "Test Street",
                    PostalCode = "12-345"
                }
            };


            //act 
            var restaurantDto = mapper.Map<RestaurantDto>(restaurant);

            //assert
            restaurantDto.Should().NotBeNull();
            restaurantDto.Id.Should().Be(restaurant.Id);
            restaurantDto.Description.Should().Be(restaurant.Description);
            restaurantDto.Category.Should().Be(restaurant.Category);
            restaurantDto.HasDelivery.Should().Be(restaurant.HasDelivery);
            restaurantDto.City.Should().Be(restaurant.Address.City);
            restaurantDto.Street.Should().Be(restaurant.Address.Street);
            restaurantDto.PostalCode.Should().Be(restaurant.Address.PostalCode);

        }
        [Fact()]
        public void CreateMap_ForCreateRestaurantToRestaurantDto_MapsCorrectly()
        {
            //arrange 
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<RestaurantProfile>();
            });
            var mapper = configuration.CreateMapper();

            var command = new CreateRestaurantCommand()
            {
                Name = "Test Restaurant",
                Description = "Test Description",
                Category = "Test Category",
                HasDelivery = true,
                ContactEmail = "Test@test.com",
                ContactNumber = "1234567",
                City = "Test City",
                Street = "Test Street",
                PostalCode = "12-345"

            };


            //act 
            var restaurant = mapper.Map<Restaurant>(command);

            //assert
            restaurant.Should().NotBeNull();
            restaurant.Name.Should().Be(command.Name);
            restaurant.Description.Should().Be(command.Description);
            restaurant.Category.Should().Be(command.Category);
            restaurant.HasDelivery.Should().Be(command.HasDelivery);
            restaurant.ContactEmail.Should().Be(command.ContactEmail);
            restaurant.ContactNumber.Should().Be(command.ContactNumber);
            restaurant.Address.Should().NotBeNull();
            restaurant.Address.City.Should().Be(command.City);
            restaurant.Address.Street.Should().Be(command.Street);
            restaurant.Address.PostalCode.Should().Be(command.PostalCode);

        }
    }
}