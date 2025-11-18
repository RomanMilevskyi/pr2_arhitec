using Microsoft.EntityFrameworkCore;
using TaskManager.Domain;
using TaskManager.Infrastructure;
using System.Collections.Generic;
using System.Linq;

namespace TaskManager.Application;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db)
    {
        _db = db;
    }

    public IEnumerable<TaskItem> GetAll() => _db.Tasks.Include(t => t.User).ToList();

    public TaskItem Add(TaskItem task)
    {
        _db.Tasks.Add(task);
        _db.SaveChanges();
        return task;
    }
}
