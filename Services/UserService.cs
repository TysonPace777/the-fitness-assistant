using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using the_fitness_assistant.Data;
using the_fitness_assistant.Models;

namespace the_fitness_assistant.Services;

public class UserService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserService> _logger;


    public UserService(
    ApplicationDbContext context,
    ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<User> EnsureUserExistsAsync(ClaimsPrincipal principal)
    {
        _logger.LogInformation("EnsureUserExistsAsync started.");

        var email = principal.FindFirst(ClaimTypes.Email)?.Value;

        _logger.LogInformation(
            "Checking authenticated user: {Email}", email);

        if (string.IsNullOrEmpty(email))
        {
            throw new InvalidOperationException(
                "Authenticated user does not contain an email claim.");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        _logger.LogInformation(
            "Existing user found: {UserExists}",
            user != null);

        if (user != null)
        {
            return user;
        }

        user = new User
        {
            Email = email,
            DisplayName = principal.Identity?.Name ?? email
        };

        _context.Users.Add(user);

        _logger.LogInformation(
            "Saving new user {Email}.",
            email);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex,
                "Failed to create user account for {Email}", email);

            throw;
        }

        _logger.LogInformation(
            "User {Email} saved successfully.",
            email);

        return user;
    }

    public async Task<User?> GetUserByPrincipalAsync(ClaimsPrincipal principal)
    {
        var email = principal.FindFirst(ClaimTypes.Email)?.Value;

        if (string.IsNullOrEmpty(email))
        {
            return null;
        }


        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }
}