using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ToDoDb>(o => o.UseSqlite("Data Source=todo.db"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/tasks", async (ToDoDb db) =>
{
    return await db.Tasks.ToListAsync();
});

app.MapGet("/tasks/pending", async (ToDoDb db) =>
{
    return await db.Tasks.Where(i => i.Done == false).ToListAsync();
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


app.MapPost("/tasks", async (ToDoDb db, TaskItem taskItem) =>
{ 
        if (string.IsNullOrWhiteSpace(taskItem.Title))
        {
            return Results.BadRequest("Title is required");
        }
        db.Tasks.Add(taskItem);
        await db.SaveChangesAsync();
        return Results.Created($"/tasks/{taskItem.Id}", taskItem);

});

app.MapPut("/tasks/{id}", async (ToDoDb db, int id) => {
    var item = await db.Tasks.FirstOrDefaultAsync(i => i.Id == id);
    if (item == null)
    {
        return Results.NotFound("Task not found");
    }
        item.Done = true;
        await db.SaveChangesAsync();
        return Results.Ok(item); 
  
});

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
});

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
