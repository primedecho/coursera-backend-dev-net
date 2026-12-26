using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Exceptions;
using UserManagementAPI.Models;
using UserManagementAPI.Services;
using UserManagementAPI.Validation;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserRepository users, ILogger<UsersController> logger) : ControllerBase
{
    /// <summary>Retrieve all user records.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        try
        {
            return Ok(users.GetAll());
        }
        catch (UserDataStoreException ex)
        {
            logger.LogError(ex, "Failed to list users");
            throw;
        }
    }

    /// <summary>Retrieve a single user by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<User> GetById(int id)
    {
        try
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var user = users.GetById(id);
            return user is null ? NotFound() : Ok(user);
        }
        catch (UserDataStoreException ex)
        {
            logger.LogError(ex, "Failed to retrieve user {UserId}", id);
            throw;
        }
    }

    /// <summary>Create a new user record.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<User> Create([FromBody] CreateUserRequest? request)
    {
        if (request is null)
        {
            return BadRequest("Request body is required.");
        }

        var validationErrors = UserInputValidator.ValidateCreate(request);
        if (validationErrors.Count > 0)
        {
            return ValidationProblem(
                detail: "One or more validation errors occurred.",
                modelStateDictionary: ToModelState(validationErrors));
        }

        try
        {
            var created = users.Add(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UserDataStoreException ex)
        {
            logger.LogError(ex, "Failed to create user");
            throw;
        }
    }

    /// <summary>Update an existing user.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult<User> Update(int id, [FromBody] UpdateUserRequest? request)
    {
        if (request is null)
        {
            return BadRequest("Request body is required.");
        }

        if (id <= 0)
        {
            return NotFound();
        }

        var validationErrors = UserInputValidator.ValidateUpdate(request);
        if (validationErrors.Count > 0)
        {
            return ValidationProblem(
                detail: "One or more validation errors occurred.",
                modelStateDictionary: ToModelState(validationErrors));
        }

        try
        {
            var updated = users.Update(id, request);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (DuplicateEmailException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UserDataStoreException ex)
        {
            logger.LogError(ex, "Failed to update user {UserId}", id);
            throw;
        }
    }

    /// <summary>Remove a user by ID.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        try
        {
            if (id <= 0)
            {
                return NotFound();
            }

            return users.Delete(id) ? NoContent() : NotFound();
        }
        catch (UserDataStoreException ex)
        {
            logger.LogError(ex, "Failed to delete user {UserId}", id);
            throw;
        }
    }

    private static Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary ToModelState(IEnumerable<string> errors)
    {
        var modelState = new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary();
        var index = 0;
        foreach (var error in errors)
        {
            modelState.AddModelError($"errors[{index++}]", error);
        }

        return modelState;
    }
}