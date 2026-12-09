using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;

namespace MyApi.Controllers;

[ApiController]
[Route("api/v2/api-key-profiles")]
public class ApiKeyProfilesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ApiKeyProfilesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Root,Admin")]
    public async Task<IActionResult> GetAll()
    {
        var profiles = await _context.ApiKeyProfiles
            .Include(p => p.Permissions)
            .Select(p => new
            {
                p.Id,
                p.App,
                p.IsActive,
                Permissions = p.Permissions.Select(permission => new
                {
                    permission.Endpoint,
                    permission.CanGet,
                    permission.CanPost,
                    permission.CanPut,
                    permission.CanDelete
                })
            })
            .ToListAsync();

        return Ok(profiles);
    }

}
