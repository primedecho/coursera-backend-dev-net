using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserRepository
{
    IReadOnlyList<User> GetAll();
    User? GetById(int id);
    User Add(CreateUserRequest request);
    User? Update(int id, UpdateUserRequest request);
    bool Delete(int id);
}