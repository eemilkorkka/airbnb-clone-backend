using Airbnb.Data;
using Airbnb.DTOs.User;
using Airbnb.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Airbnb.Endpoints
{
    public static class UserEndpoints
    {
        public static void RegisterUserEndpoints(this WebApplication app)
        {
            var users = app.MapGroup("/users");

            users.MapGet("{identifier}", GetUser);

            users.MapPost("/", CreateUser)
                .WithParameterValidation()
                .RequireAuthorization()
                .RequireRateLimiting("fixed");

            users.MapPatch("{id}", EditUser)
                .RequireAuthorization()
                .RequireRateLimiting("fixed");

            users.MapPatch("{id}/optional-user-info", AddOptionalInfo)
                .RequireAuthorization()
                .RequireRateLimiting("fixed");
        }

        static async Task<Results<Ok<UserResponseDto>, NotFound>> GetUser(ClaimsPrincipal user, string identifier, AppDbContext db)
        {
            var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? Guid.Empty.ToString());
            bool isEmail = identifier.Contains("@");

            var userToFind = await db.Users
                .Include(u => u.OptionalUserInfo)
                .FirstOrDefaultAsync(u => isEmail ? u.Email == identifier : u.Id == Guid.Parse(identifier));

            if (userToFind == null)
                return TypedResults.NotFound();

            var response = new UserResponseDto(userToFind);
            
            if (userToFind.Id != userId)
            {
                if (userToFind.OptionalUserInfo == null || userToFind.OptionalUserInfo.ShowDecadeBorn == false)
                    response.DateOfBirth = null;
            }

            return TypedResults.Ok(response);
        }

        static async Task<Created<User>> CreateUser(User user, AppDbContext db)
        {
            user.DateOfBirth = user.DateOfBirth.ToUniversalTime();
            db.Users.Add(user);
            await db.SaveChangesAsync();

            return TypedResults.Created("/users", user);
        }

        static async Task<Results<Ok<User>, ValidationProblem, NotFound>> EditUser(Guid id, JsonPatchDocument<User> patchDoc, AppDbContext db)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return TypedResults.NotFound();

            patchDoc.ApplyTo(user);

            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(user, new ValidationContext(user), validationResults, validateAllProperties: true))
            {
                var errors = validationResults
                    .GroupBy(v => v.MemberNames.FirstOrDefault() ?? "")
                    .ToDictionary(g => g.Key, g => g.Select(v => v.ErrorMessage!).ToArray());
                return TypedResults.ValidationProblem(errors);
            }

            await db.SaveChangesAsync();

            return TypedResults.Ok(user);
        }

        static async Task<Results<Ok<OptionalUserInfo>, ValidationProblem, NotFound>> AddOptionalInfo(Guid id, JsonPatchDocument<OptionalUserInfo> patchDoc, AppDbContext db)
        {
            var user = await db.Users.Include(u => u.OptionalUserInfo).FirstOrDefaultAsync(u => u.Id == id);
            
            if (user == null)
                return TypedResults.NotFound();

            if (user.OptionalUserInfo == null)
            {
                user.OptionalUserInfo = new OptionalUserInfo { UserId = id };
                db.OptionalUserInfo.Add(user.OptionalUserInfo);
            }

            patchDoc.ApplyTo(user.OptionalUserInfo);

            var validationResults = new List<ValidationResult>();

            if (!Validator.TryValidateObject(user.OptionalUserInfo, new ValidationContext(user.OptionalUserInfo), validationResults, validateAllProperties: true))
            {
                var errors = validationResults
                    .GroupBy(v => v.MemberNames.FirstOrDefault() ?? "")
                    .ToDictionary(g => g.Key, g => g.Select(v => v.ErrorMessage!).ToArray());
                return TypedResults.ValidationProblem(errors);
            }

            await db.SaveChangesAsync();

            return TypedResults.Ok(user.OptionalUserInfo);
        }
    }
}
