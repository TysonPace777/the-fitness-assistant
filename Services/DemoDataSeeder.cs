using Microsoft.EntityFrameworkCore;
using the_fitness_assistant.Data;
using the_fitness_assistant.Models;

namespace the_fitness_assistant.Services;

public class DemoDataSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DemoDataSeeder> _logger;

    public DemoDataSeeder(
        ApplicationDbContext context,
        ILogger<DemoDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }


    public async Task SeedForUserAsync(User user)
    {
        _logger.LogInformation("Checking demo data...");

        var hasFood =
            await _context.Foods.AnyAsync(f => f.CreatedByUserId == user.UserId);

        if (hasFood)
        {
            _logger.LogInformation("Demo data already exists for user {UserId}.", user.UserId);
            return;
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            _logger.LogInformation("Creating demo data for user {UserId}.", user.UserId);

            user.Height = 64;
            user.Weight = 165;
            user.Age = 35;

            _context.Users.Update(user);

            var foods = new List<Food>
        {
            new Food
            {
                Name = "Chicken Breast",
                Calories = 280,
                ServingSize = "6 oz",
                CreatedByUserId = user.UserId
            },

            new Food
            {
                Name = "Brown Rice",
                Calories = 215,
                ServingSize = "1 cup",
                CreatedByUserId = user.UserId
            },

            new Food
            {
                Name = "Apple",
                Calories = 95,
                ServingSize = "1 medium",
                CreatedByUserId = user.UserId
            }
        };

            _context.Foods.AddRange(foods);

            await _context.SaveChangesAsync();

            var calorieGoal = new CalorieGoal
            {
                UserId = user.UserId,
                GoalType = GoalTypes.Lose,
                DailyCalories = 1800
            };

            _context.CalorieGoals.Add(calorieGoal);

            var logs = new List<FoodLogEntry>
        {
            new FoodLogEntry
            {
                UserId = user.UserId,
                FoodId = foods[0].FoodId,
                LogDate = DateTime.UtcNow,
                MealType = "Dinner",
                Servings = 1
            },

            new FoodLogEntry
            {
                UserId = user.UserId,
                FoodId = foods[1].FoodId,
                LogDate = DateTime.UtcNow,
                MealType = "Lunch",
                Servings = 1
            },

            new FoodLogEntry
            {
                UserId = user.UserId,
                FoodId = foods[2].FoodId,
                LogDate = DateTime.UtcNow,
                MealType = "Snack",
                Servings = 1
            }
        };

            _context.FoodLogEntries.AddRange(logs);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            _logger.LogInformation("Demo data successfully created for user {UserId}.", user.UserId);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();

            _logger.LogError(
                ex,
                "Demo data creation failed for user {UserId}.",
                user.UserId);

            throw;
        }
    }
}