namespace Hospital_San_Vicente.Models;

public class Person
{
    public string Name { get; set; } = string.Empty;
    public string Document { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"Name: {Name}, Document: {Document}, Phone: {Phone}, Email: {Email}";
    }
}