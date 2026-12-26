namespace UserManagementAPI.Exceptions;

public sealed class DuplicateEmailException(string email)
    : Exception($"A user with email '{email}' already exists.")
{
    public string Email { get; } = email;
}

public sealed class UserDataStoreException(string message, Exception? inner = null)
    : Exception(message, inner);