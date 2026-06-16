using System.ComponentModel.DataAnnotations;
using UserManagementAPI;
using UserManagementAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseMiddleware<AuthenticationMiddleware>();

app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// In-Memory Database
List<User> users =
[
    new User
    {
        Id = 1,
        FirstName = "John",
        LastName = "Smith",
        Email = "john@techhive.com",
        Department = "IT"
    },
    new User
    {
        Id = 2,
        FirstName = "Sarah",
        LastName = "Wilson",
        Email = "sarah@techhive.com",
        Department = "HR"
    }
];


// GET ALL USERS
app.MapGet("/users", () =>
{
    return Results.Ok(users);
});


// GET USER BY ID
app.MapGet("/users/{id:int}", (int id) =>
{
    var user = users.FirstOrDefault(x => x.Id == id);

    return user is null
        ? Results.NotFound($"User with Id {id} not found.")
        : Results.Ok(user);
});


// CREATE USER
app.MapPost("/users", (User user) =>
{
    try
    {
        var errors = ValidateModel(user);

        if (errors.Any())
            return Results.BadRequest(errors);

        if (users.Any(x =>
            x.Email.Equals(user.Email,
            StringComparison.OrdinalIgnoreCase)))
        {
            return Results.BadRequest(
                "Email already exists.");
        }

        user.Id = users.Count == 0
            ? 1
            : users.Max(x => x.Id) + 1;

        users.Add(user);

        return Results.Created(
            $"/users/{user.Id}",
            user);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});

static List<string> ValidateModel(User user)
{
    var validationResults = new List<ValidationResult>();

    var context = new ValidationContext(user);

    Validator.TryValidateObject(
        user,
        context,
        validationResults,
        validateAllProperties: true);

    return validationResults
            .Select(v => v.ErrorMessage!)
            .ToList();
}



// UPDATE USER
app.MapPut("/users/{id:int}", (int id, User updatedUser) =>
{
    var existingUser = users.FirstOrDefault(x => x.Id == id);

    if (existingUser is null)
        return Results.NotFound($"User with Id {id} not found.");

    existingUser.FirstName = updatedUser.FirstName;
    existingUser.LastName = updatedUser.LastName;
    existingUser.Email = updatedUser.Email;
    existingUser.Department = updatedUser.Department;

    return Results.Ok(existingUser);
});


// DELETE USER
app.MapDelete("/users/{id:int}", (int id) =>
{
    var user = users.FirstOrDefault(x => x.Id == id);

    if (user is null)
        return Results.NotFound($"User with Id {id} not found.");

    users.Remove(user);

    return Results.Ok($"User with Id {id} deleted successfully.");
});

app.Run();