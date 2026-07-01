namespace UserService.Models;

public class UserAccount
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public List<City> Cities { get; set; } = new List<City>();
}
