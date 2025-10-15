using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Interfaces;
using Hospital_San_Vicente.Data;

namespace Hospital_San_Vicente.Repositories;

/// Manages data operations for appointments, interacting with the in-memory database.
/// This class implements the <see cref="IAppointmentRepository"/> interface.
public class AppointmentRepository : IAppointmentRepository
{
    /// Retrieves an appointment by its unique ID from the database.
    /// <param name="id">The ID of the appointment to find.</param>
    /// <returns>The appointment object if found; otherwise, null.</returns>
    public Appointment? GetById(int id)
    {
        return Database.Appointments.FirstOrDefault(a => a.Id == id);
    }
    
    /// Retrieves all appointments from the database.
    /// <returns>An enumerable collection of all appointments.</returns>
    public IEnumerable<Appointment> GetAll()
    {
        return Database.Appointments;
    }
    
    /// Adds a new appointment to the database, assigning a new unique ID.
    /// <param name="appointment">The appointment to add.</param>
    public void Add(Appointment appointment)
    {
        // Generate a new unique ID by finding the current maximum ID and adding 1.
        if (Database.Appointments.Count == 0)
            appointment.Id = 1;
        else
            appointment.Id = Database.Appointments.Max(a => a.Id) + 1;
        
        Database.Appointments.Add(appointment);
    }
    
    /// Updates the details of an existing appointment in the database.
    /// <param name="appointment">The appointment object with updated information.</param>
    public void Update(Appointment appointment)
    {
        var existing = GetById(appointment.Id);
        if (existing != null)
        {
            existing.Date = appointment.Date;
            existing.Status = appointment.Status;
            existing.Patient = appointment.Patient;
            existing.Doctor = appointment.Doctor;
        }
    }
    
    /// Deletes an appointment from the database based on its ID.
    /// <param name="id">The ID of the appointment to delete.</param>
    public void Delete(int id)
    {
        var appointment = GetById(id);
        if (appointment != null)
        {
            Database.Appointments.Remove(appointment);
        }
    }
    
    /// Retrieves all appointments associated with a specific patient's document number.
    /// <param name="document">The patient's document number.</param>
    /// <returns>An enumerable collection of matching appointments.</returns>
    public IEnumerable<Appointment> GetByPatientDocument(string document)
    {
        return Database.Appointments.Where(a => a.Patient.Document == document);
    }
    
    /// Retrieves all appointments associated with a specific doctor's document number.
    /// <param name="document">The doctor's document number.</param>
    /// <returns>An enumerable collection of matching appointments.</returns>
    public IEnumerable<Appointment> GetByDoctorDocument(string document)
    {
        return Database.Appointments.Where(a => a.Doctor.Document == document);
    }
}