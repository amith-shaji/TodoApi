using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoApi;
using TodoApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var connectionString = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidProgramException("GetConnectionString('Default') is missing from app.settings");
builder.Services.AddDbContext<ToDoDb>(o => o.UseSqlite(connectionString));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtKey = builder.Configuration["Jwt:Key"];
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey!)
        );

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,

            ValidateIssuer = false,
            ValidateAudience = false
        };

    });


builder.Services.AddAuthorization();
builder.Services.AddScoped<TaskService>();

var app = builder.Build();

app.UseExceptionHandler((IApplicationBuilder appBuilder) =>
{
    appBuilder.Run(async (context) =>
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        if (feature != null)
        {
            logger.LogError(feature.Error, "Unhandled error on {path}", context.Request.Path);
        }
        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(new { error = "Something went wrong" });

    });

});

app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();



app.MapPost("/login",  (IConfiguration config, LoginDto logindto) =>
{
    if ((logindto.Username != "Admin" && logindto.Username != "User") || logindto.Password != "secret") return Results.Unauthorized();
    var role = logindto.Username == "Admin" ? "Admin" : "User";
    var claims = new[] { new Claim(ClaimTypes.Name, logindto.Username), new Claim(ClaimTypes.Role, role) };
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

    var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
    );

    return Results.Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token)});

});

app.MapGet("/tasks", async (TaskService s, int page = 1, int size = 10) => await s.GetAllAsync(page, size)).RequireAuthorization();


app.MapGet("/tasks/pending", async (TaskService s) =>
{
    await s.GetPendingAsync();
}).RequireAuthorization();

app.MapGet("/tasks/{id}", async (TaskService s, int id) =>
{
    var taskById = await s.GetByIdAsync(id);
    if (taskById != null)
    {
        return Results.Ok(taskById);
    }
    
    return Results.NotFound("Task not found");
}).RequireAuthorization();


app.MapPost("/tasks", async (TaskService s, CreateTaskDto taskdto) =>
{
       var result = await s.AddAsync(taskdto);
        if (result.Error!= null)
        {
            return Results.BadRequest(result.Error);
        }
        return Results.Created($"/tasks/{result.taskItem!.Id}", result.taskItem);

}).RequireAuthorization();

app.MapPut("/tasks/{id}", async (TaskService s, int id, UpdateTaskDto updateTask) => {
    var results = await s.UpdateAsync(id, updateTask);

    if (results.Error != null)
        return Results.BadRequest(results.Error);

    if (results.taskItem == null)
    {
        return Results.NotFound("Task not found");
    }
        return Results.Ok(results.taskItem); 
  
}).RequireAuthorization();

app.MapDelete("/tasks/{id}", async (TaskService s,int id) =>
{
    var result = await s.DeleteAsync(id);
    if (result == null)
    {
        return Results.NotFound("Task not found");
    }
    return Results.Ok(result);
}).RequireAuthorization(policy=>policy.RequireRole("Admin"));

app.Run();



public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
        
    public bool Done { get; set; }
}

public class ToDoDb(DbContextOptions<ToDoDb> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}

public record CreateTaskDto(string Title);
public record UpdateTaskDto(string Title, bool Done);

public record LoginDto(string Username, string Password);

