using System.Net.Mail;
using UserManagementAPI.Models;

namespace UserManagementAPI.Validation;

public static class UserInputValidator
{
    public const int MaxNameLength = 100;
    public const int MaxDepartmentLength = 80;
    public const int MaxEmailLength = 254;

    public static List<string> ValidateCreate(CreateUserRequest request)
    {
        return ValidateCore(request.FullName, request.Email, request.Department);
    }

    public static List<string> ValidateUpdate(UpdateUserRequest request)
    {
        return ValidateCore(request.FullName, request.Email, request.Department);
    }

    private static List<string> ValidateCore(string fullName, string email, string department)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            errors.Add("FullName is required.");
        }
        else if (fullName.Trim().Length > MaxNameLength)
        {
            errors.Add($"FullName must be at most {MaxNameLength} characters.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            errors.Add("Email is required.");
        }
        else
        {
            var normalized = email.Trim();
            if (normalized.Length > MaxEmailLength)
            {
                errors.Add($"Email must be at most {MaxEmailLength} characters.");
            }
            else if (!IsValidEmail(normalized))
            {
                errors.Add("Email must be a valid address (e.g. name@company.com).");
            }
        }

        if (string.IsNullOrWhiteSpace(department))
        {
            errors.Add("Department is required.");
        }
        else if (department.Trim().Length > MaxDepartmentLength)
        {
            errors.Add($"Department must be at most {MaxDepartmentLength} characters.");
        }

        return errors;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return email.Contains('@') && !email.StartsWith('@') && !email.EndsWith('@');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}