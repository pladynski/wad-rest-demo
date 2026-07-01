using UserService.Models;

namespace UserService.Services;

public class UserStore
{
    private readonly List<UserAccount> _users;

    public UserStore()
    {
        _users = new List<UserAccount>
        {
            new UserAccount
            {
                Username = "wad",
                Password = "password",
                Cities = new List<City>
                {
                    new City { Name = "London", Country = "United Kingdom" },
                    new City { Name = "New York", Country = "United States" },
                    new City { Name = "Tokyo", Country = "Japan" },
                    new City { Name = "Warsaw", Country = "Poland" }
                }
            },
            new UserAccount
            {
                Username = "alice",
                Password = "password",
                Cities = new List<City>
                {
                    new City { Name = "Paris", Country = "France" },
                    new City { Name = "Berlin", Country = "Germany" },
                    new City { Name = "Rome", Country = "Italy" }
                }
            },
            new UserAccount
            {
                Username = "bob",
                Password = "password",
                Cities = new List<City>
                {
                    new City { Name = "Sydney", Country = "Australia" },
                    new City { Name = "Madrid", Country = "Spain" },
                    new City { Name = "Amsterdam", Country = "Netherlands" }
                }
            }
        };
    }

    public UserAccount? FindByCredentials(string username, string password)
    {
        foreach (UserAccount user in _users)
        {
            if (user.Username == username && user.Password == password)
            {
                return user;
            }
        }

        return null;
    }

    public List<City> GetCitiesForUser(string username)
    {
        foreach (UserAccount user in _users)
        {
            if (user.Username == username)
            {
                return user.Cities;
            }
        }

        return new List<City>();
    }
}
