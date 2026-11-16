var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var taskItems = new List<TaskItem>();
int nextId = 1;

app.MapGet("/tasks", () =>
{
    return taskItems;
});

app.MapPost("/tasks", (TaskItem taskItem) =>
{
    if (string.IsNullOrWhiteSpace(taskItem.Title))
    {
        return Results.BadRequest("Title is required");
    }
    taskItem.Id = nextId++;
    taskItems.Add(taskItem);
    return Results.Created($"/tasks/{taskItem.Id}", taskItem);

});

app.MapPut("/tasks/{id}", (int id) => {
    var item = taskItems.FirstOrDefault(i => i.Id == id);
    if (item == null)
    {
        return Results.NotFound("Task not found");
    }
    else
    {
        item.Done = true;
        return Results.Ok(item);
    }  
  
});

app.MapDelete("/tasks/{id}", (int id) =>
{
    var item = taskItems.FirstOrDefault(i => i.Id == id);
    if (item == null)
    {
        return Results.NotFound("Task not found");
    }
    else
    {
        taskItems.Remove(item);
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
