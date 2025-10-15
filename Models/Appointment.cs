namespace Hospital_San_Vicente.Models;

public enum AppointmentStatus
{
    Scheduled,
    Cancelled,
    Completed
}

public class Appointment
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public AppointmentStatus Status { get; set; }
    public Patient Patient { get; set; } = new Patient();
    public Doctor Doctor { get; set; } = new Doctor();

    public void ChangeStatus(AppointmentStatus s)
    {
        Status = s;
    }

    public override string ToString()
    {
        return $"Appointment #{Id} - {Date:dd/MM/yyyy HH:mm} - Status: {Status} - Patient: {Patient.Name} - Doctor: {Doctor.Name}";
    }
}