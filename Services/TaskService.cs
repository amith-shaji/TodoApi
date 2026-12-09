using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TodoApi.Services
{

    //public class TaskService(ToDoDb db, ..)
    //{
    // You can do like this 
    //}
    public class TaskService
    {

        private readonly ToDoDb _db;
        private readonly ILogger<TaskService> _logger;
        public TaskService(ToDoDb db, ILogger<TaskService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<PagedResult<TaskItem>> GetAllAsync(int page = 1, int size = 10)
        {
            int total = await _db.Tasks.CountAsync();
            page = Math.Max(page, 1);
            size = Math.Clamp(size, 1, 50);
            Console.WriteLine($"Size after clamp: {size}");
            var items = await _db.Tasks.OrderBy(n => n.Id).Skip((page-1) * size).Take(size).ToListAsync();
            return new PagedResult<TaskItem>(items, total, page, size);
        }

        public async Task<List<TaskItem>> GetPendingAsync()
        {
            return await _db.Tasks.Where(t => !t.Done).OrderBy(i => i.Id).ToListAsync();
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _db.Tasks.FirstOrDefaultAsync(task => task.Id == id);
        }

        public async Task<(TaskItem? taskItem, string? Error)> AddAsync(CreateTaskDto taskDto)
        {
            var error = TaskRules.ValidateTitle(taskDto.Title);
            if (error != null)
            {
                _logger.LogWarning("Could not create task: {error}", error);
                return (null, error);
            }
            TaskItem taskItem = new()
            {
                Title = taskDto.Title
            };
            _db.Tasks.Add(taskItem);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created task {Id}", taskItem.Id);
            return (taskItem, null);

        }

        public async Task<(TaskItem? taskItem, string? Error)> UpdateAsync(int id, UpdateTaskDto updatedDto)
        {
            var item = await _db.Tasks.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null)
                return (null, null);
            var error = TaskRules.ValidateTitle(updatedDto.Title);
            if (error != null)
            {
                _logger.LogWarning("Could not update task: {error}", error);
                return (null, error);
            }
            item.Title = updatedDto.Title;
            item.Done = updatedDto.Done;
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created task {Id}", item.Id);
            return (item, null);
        }

        public async Task<TaskItem?> DeleteAsync(int id)
        {
            var item = await _db.Tasks.FirstOrDefaultAsync(i => i.Id == id);
            if (item == null)
            {
                _logger.LogWarning("Could not find task with this id {id}", id);
                return null;
            }
            _db.Tasks.Remove(item);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Deleted task {Id}", id);
            return item;
        }
    }
}