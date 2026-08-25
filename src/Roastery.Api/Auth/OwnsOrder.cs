using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Roastery.Api.Models;

namespace Roastery.Api.Auth;

public class OwnsOrderRequirement : IAuthorizationRequirement;

/// <summary>Staff may act on any order; a customer only on their own.</summary>
public class OwnsOrderHandler : AuthorizationHandler<OwnsOrderRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OwnsOrderRequirement requirement, Order resource)
    {
        if (context.User.IsInRole("Staff") ||
            context.User.FindFirstValue("customer_id") == resource.CustomerId.ToString())
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
