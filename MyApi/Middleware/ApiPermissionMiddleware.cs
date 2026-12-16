using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;

namespace MyApi.Middleware;

public class ApiPermissionMiddleware
{
    private readonly RequestDelegate _next;

    public ApiPermissionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        AppDbContext dbContext)
    {
        var endpoint = context.GetEndpoint();

        // Publieke endpoints overslaan, zoals login en health.
        if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() != null)
        {
            await _next(context);
            return;
        }

        // Alleen controller-endpoints controleren.
        var actionDescriptor =
            endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();

        if (actionDescriptor == null)
        {
            await _next(context);
            return;
        }

        var role = context.User.FindFirst(ClaimTypes.Role)?.Value;

        // Root heeft altijd alle rechten.
        if (role == "Root")
        {
            await _next(context);
            return;
        }

            if (role == "Admin")
            {
                var adminAllowed = HttpMethods.IsGet(context.Request.Method)
                || HttpMethods.IsPost(context.Request.Method)
                || HttpMethods.IsPut(context.Request.Method);

            if (!adminAllowed)
                {
                    context.Response.StatusCode =
                        StatusCodes.Status403Forbidden;
                    return;
                }

                await _next(context);
                return;
            }

        // Alleen Users krijgen rechten via een API-keyprofiel.
        if (role != "User")
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;
            return;
        }

        // Account-ID ophalen uit de JWT.
        var accountIdClaim =
            context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(accountIdClaim, out var accountId))
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;
            return;
        }

        // Controller koppelen aan het endpoint uit user.json.
        var controller = actionDescriptor.ControllerName;

        var permissionEndpoint = controller switch
        {
            "Client" => "clients",
            "Clients" => "clients",
            "Inventories" => "inventories",
            "Item" => "items",
            "ItemGroups" => "item_groups",
            "ItemLines" => "item_lines",
            "ItemTypes" => "item_types",
            "Locations" => "locations",
            "OrderItems" => "orders",
            "Orders" => "orders",
            "ShipmentItem" => "shipments",
            "Shipments" => "shipments",
            "Suppliers" => "suppliers",
            "Transfers" => "transfers",
            "Warehouses" => "warehouses",
            _ => null
        };

        if (permissionEndpoint == null)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;
            return;
        }

        // Account en gekoppeld API-keyprofiel ophalen.
        var account = await dbContext.Accounts
            .AsNoTracking()
            .Include(a => a.ApiKeyProfile)
            .ThenInclude(p => p!.Permissions)
            .FirstOrDefaultAsync(a => a.Id == accountId);

        if (account?.ApiKeyProfile == null ||
            !account.ApiKeyProfile.IsActive)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;
            return;
        }

        // Rechten voor het betreffende endpoint ophalen.
        var permission = account.ApiKeyProfile.Permissions
            .FirstOrDefault(p =>
                p.Endpoint == permissionEndpoint);

        if (permission == null)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;
            return;
        }

        // Controleren welke HTTP-methode is toegestaan.
        var allowed = context.Request.Method.ToUpperInvariant() switch
        {
            "GET" => permission.CanGet,
            "POST" => permission.CanPost,
            "PUT" => permission.CanPut,
            "DELETE" => permission.CanDelete,
            _ => false
        };

        if (!allowed)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;
            return;
        }

        await _next(context);
    }
}
