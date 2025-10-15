namespace Hospital_San_Vicente.Models;

public class Doctor : Person
{
    public string Specialty { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"Name: {Name}, Document: {Document}, Specialty: {Specialty}, Phone: {Phone}, Email: {Email}";
    }
}