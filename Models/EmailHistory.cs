namespace Hospital_San_Vicente.Models;

public enum EmailStatus
{
    Sent,
    NotSent
}

public class EmailHistory
{
    public int Id { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public EmailStatus Status { get; set; }
    public DateTime SentDate { get; set; }

    public bool Send()
    {
        // Email sending simulation
        Status = EmailStatus.Sent;
        SentDate = DateTime.Now;
        return true;
    }
}

