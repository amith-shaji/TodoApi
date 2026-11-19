using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ToDoDb>(o => o.UseSqlite("Data Source=todo.db"));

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
app.MapGet("/tasks", async (ToDoDb db) =>
{
    return await db.Tasks.ToListAsync();
});

app.MapGet("/tasks/pending", async (ToDoDb db) =>
{
    return await db.Tasks.Where(t => !t.Done).OrderBy(i => i.Id).ToListAsync();
});

app.MapGet("/tasks/{id}", async (ToDoDb db, int id) =>
{
    var taskById = await db.Tasks.FirstOrDefaultAsync(i => i.Id == id);
    if (taskById != null)
    {
        return Results.Ok(taskById);
    }
    
    return Results.NotFound("Task not found");
});


app.MapPost("/tasks", async (ToDoDb db, CreateTaskDto taskdto) =>
{
    var error = ValidateTitle(taskdto.Title);
        if (error!= null)
        {
            return Results.BadRequest(error);
        }
    TaskItem taskItem = new()
    {
        Title = taskdto.Title
    };
        db.Tasks.Add(taskItem);
        await db.SaveChangesAsync();
        return Results.Created($"/tasks/{taskItem.Id}", taskItem);

}).RequireAuthorization();

app.MapPut("/tasks/{id}", async (ToDoDb db, int id, UpdateTaskDto updateTask) => {
    var item = await db.Tasks.FirstOrDefaultAsync(i => i.Id == id);
    if (item == null)
    {
        return Results.NotFound("Task not found");
    }
    var error = ValidateTitle(updateTask.Title);
    if (error!=null) return Results.BadRequest(error);
        item.Done = updateTask.Done;
        item.Title = updateTask.Title;
        await db.SaveChangesAsync();
        return Results.Ok(item); 
  
}).RequireAuthorization();

app.MapDelete("/tasks/{id}", async (ToDoDb db,int id) =>
{
    var item = await db.Tasks.FirstOrDefaultAsync(i => i.Id == id);
    if (item == null)
    {
        return Results.NotFound("Task not found");
    }
    else
    {
        db.Tasks.Remove(item);
        await db.SaveChangesAsync();
        return Results.Ok(item);

    }
}).RequireAuthorization(policy=>policy.RequireRole("Admin"));

app.Run();

static string? ValidateTitle(string? title)
{
    if (string.IsNullOrWhiteSpace(title)) return "Title must not be empty";
    if (title.Length > 100) return "Title must be less than or equal to 100 characters";
    return null;
}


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

