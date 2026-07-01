using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CitiesController : ControllerBase
{
    private readonly UserStore _userStore;

    public CitiesController(UserStore userStore)
    {
        _userStore = userStore;
    }

    [HttpGet]
    public ActionResult<List<City>> GetCities()
    {
        Claim? usernameClaim = User.FindFirst(ClaimTypes.Name);

        if (usernameClaim == null || string.IsNullOrWhiteSpace(usernameClaim.Value))
        {
            return Unauthorized();
        }

        List<City> cities = _userStore.GetCitiesForUser(usernameClaim.Value);

        return Ok(cities);
    }
}
