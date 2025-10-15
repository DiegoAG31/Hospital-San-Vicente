namespace Hospital_San_Vicente.Models;

public class Patient : Person
{
    public int Age { get; set; }

    public override string ToString()
    {
        return $"Name: {Name}, Document: {Document}, Age: {Age}, Phone: {Phone}, Email: {Email}";
    }
}