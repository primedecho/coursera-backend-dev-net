using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<int, User> _users = new()
    {
        [1] = new User
        {
            Id = 1,
            FullName = "Jordan Lee",
            Email = "jordan.lee@techhive.internal",
            Department = "Human Resources"
        },
        [2] = new User
        {
            Id = 2,
            FullName = "Sam Rivera",
            Email = "sam.rivera@techhive.internal",
            Department = "Information Technology"
        }
    };

    private int _nextId = 3;
    private readonly object _sync = new();

    public IReadOnlyList<User> GetAll()
    {
        lock (_sync)
        {
            return _users.Values.OrderBy(u => u.Id).ToList();
        }
    }

    public User? GetById(int id)
    {
        lock (_sync)
        {
            return _users.TryGetValue(id, out var user) ? user : null;
        }
    }

    public User Add(CreateUserRequest request)
    {
        lock (_sync)
        {
            var user = new User
            {
                Id = _nextId++,
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                Department = request.Department.Trim()
            };

            _users[user.Id] = user;
            return user;
        }
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        lock (_sync)
        {
            if (!_users.TryGetValue(id, out var existing))
            {
                return null;
            }

            existing.FullName = request.FullName.Trim();
            existing.Email = request.Email.Trim();
            existing.Department = request.Department.Trim();
            return existing;
        }
    }

    public bool Delete(int id)
    {
        lock (_sync)
        {
            return _users.Remove(id);
        }
    }
}