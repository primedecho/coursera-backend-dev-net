using UserManagementAPI.Exceptions;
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

    private readonly Dictionary<string, int> _emailIndex = new(StringComparer.OrdinalIgnoreCase)
    {
        ["jordan.lee@techhive.internal"] = 1,
        ["sam.rivera@techhive.internal"] = 2
    };

    private int _nextId = 3;
    private readonly object _sync = new();
    private IReadOnlyList<User>? _allUsersCache;

    public IReadOnlyList<User> GetAll()
    {
        lock (_sync)
        {
            if (_allUsersCache is not null)
            {
                return _allUsersCache;
            }

            _allUsersCache = _users.Values
                .OrderBy(u => u.Id)
                .Select(CloneUser)
                .ToList();

            return _allUsersCache;
        }
    }

    public User? GetById(int id)
    {
        if (id <= 0)
        {
            return null;
        }

        lock (_sync)
        {
            return _users.TryGetValue(id, out var user) ? CloneUser(user) : null;
        }
    }

    public User Add(CreateUserRequest request)
    {
        lock (_sync)
        {
            var email = request.Email.Trim();

            if (_emailIndex.ContainsKey(email))
            {
                throw new DuplicateEmailException(email);
            }

            try
            {
                var user = new User
                {
                    Id = _nextId++,
                    FullName = request.FullName.Trim(),
                    Email = email,
                    Department = request.Department.Trim()
                };

                _users[user.Id] = user;
                _emailIndex[email] = user.Id;
                InvalidateCache();
                return CloneUser(user);
            }
            catch (Exception ex) when (ex is not DuplicateEmailException)
            {
                throw new UserDataStoreException("Failed to add user.", ex);
            }
        }
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        if (id <= 0)
        {
            return null;
        }

        lock (_sync)
        {
            if (!_users.TryGetValue(id, out var existing))
            {
                return null;
            }

            var email = request.Email.Trim();

            if (_emailIndex.TryGetValue(email, out var ownerId) && ownerId != id)
            {
                throw new DuplicateEmailException(email);
            }

            try
            {
                if (!string.Equals(existing.Email, email, StringComparison.OrdinalIgnoreCase))
                {
                    _emailIndex.Remove(existing.Email);
                    _emailIndex[email] = id;
                }

                existing.FullName = request.FullName.Trim();
                existing.Email = email;
                existing.Department = request.Department.Trim();
                InvalidateCache();
                return CloneUser(existing);
            }
            catch (Exception ex) when (ex is not DuplicateEmailException)
            {
                throw new UserDataStoreException($"Failed to update user {id}.", ex);
            }
        }
    }

    public bool Delete(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        lock (_sync)
        {
            if (!_users.TryGetValue(id, out var user))
            {
                return false;
            }

            _users.Remove(id);
            _emailIndex.Remove(user.Email);
            InvalidateCache();
            return true;
        }
    }

    private void InvalidateCache() => _allUsersCache = null;

    private static User CloneUser(User source) => new()
    {
        Id = source.Id,
        FullName = source.FullName,
        Email = source.Email,
        Department = source.Department
    };
}