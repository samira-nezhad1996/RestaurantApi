using Microsoft.AspNetCore.Authorization;

namespace Restaurants.Infrastructure.Authorization.Requirements
{
    public class MinimumAgeRequirement(int MinimumAge) :IAuthorizationRequirement
    {
        public int MinimumAge { get; } = MinimumAge;
    }
}
