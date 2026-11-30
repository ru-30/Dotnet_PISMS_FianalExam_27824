using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PISMS_Project.Data;

namespace PISMS_Project.Controllers;

[Authorize(Roles = "ADMINISTRATOR")]
public class DatabaseController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> TestConnection()
    {
        try
        {
            var connected = await db.Database.CanConnectAsync();
            return connected
                ? Ok(new { connected = true, message = "Database connection successful." })
                : StatusCode(StatusCodes.Status503ServiceUnavailable, new { connected = false, message = "The database could not be reached." });
        }
        catch
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { connected = false, message = "The database connection failed." });
        }
    }
}
