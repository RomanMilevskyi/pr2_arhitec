namespace TaskManager.Domain;

public class User
{
    public int Id { get; set; }       // EF Core потребує set для seed / InMemory
    public string Name { get; set; } = string.Empty; // зроблено public set для EF Core

    public User(string name)
    {
        Name = name;
    }

    public User() { } // EF Core

    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Name cannot be empty");
        Name = newName;
    }
}
