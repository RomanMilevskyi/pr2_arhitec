namespace TaskManager.Domain;

public class TaskItem
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public bool IsCompleted { get; private set; }

    public int UserId { get; private set; }
    public User? User { get; private set; }

    // Конструктор для бізнес-логіки
    public TaskItem(string title, User user)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        User = user ?? throw new ArgumentNullException(nameof(user));
        UserId = user.Id;
        IsCompleted = false;
    }

    // Конструктор для EF Core
    public TaskItem() { }

    public void Complete() => IsCompleted = true;

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");
        Title = title;
    }
}
