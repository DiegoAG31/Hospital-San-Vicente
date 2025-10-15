using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Interfaces;

namespace Hospital_San_Vicente.Services;

/// Handles the business logic for managing appointments, including creation, validation,
/// and notifications.
public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly EmailService _emailService;
    
    /// Initializes a new instance of the <see cref="AppointmentService"/> class.
    /// <param name="appointmentRepository">The repository for appointment data access.</param>
    /// <param name="emailService">The service for sending email notifications.</param>
    public AppointmentService(IAppointmentRepository appointmentRepository, EmailService emailService)
    {
        _appointmentRepository = appointmentRepository;
        _emailService = emailService;
    }
    
    /// Retrieves an appointment by its unique ID.
    /// <param name="id">The ID of the appointment to retrieve.</param>
    /// <returns>The appointment if found; otherwise, null.</returns>
    public Appointment? GetAppointment(int id)
    {
        return _appointmentRepository.GetById(id);
    }
    
    /// Retrieves all appointments.
    /// <returns>A collection of all appointments.</returns>
    public IEnumerable<Appointment> GetAllAppointments()
    {
        return _appointmentRepository.GetAll();
    }
    
    /// Creates a new appointment after performing validation checks.
    /// If successful, it sends a confirmation email.
    /// <param name="appointment">The appointment to create.</param>
    /// <returns>A string indicating the result of the operation (success or specific error message).</returns>
    public string CreateAppointment(Appointment appointment)
    {
        // Rule: An appointment cannot be scheduled for a past date or time.
        if (appointment.Date < DateTime.Now)
            return "Cannot schedule an appointment in the past.";

        // Rule: A doctor cannot have two appointments within a 15-minute window of each other.
        var doctorConflict = _appointmentRepository.GetAll().Any(a =>
            a.Doctor.Document == appointment.Doctor.Document &&
            Math.Abs((a.Date - appointment.Date).TotalMinutes) < 15);
        if (doctorConflict)
            return "Doctor already has an appointment within 15 minutes of this time.";

        // Rule: A patient cannot have two appointments within a 15-minute window of each other.
        var patientConflict = _appointmentRepository.GetAll().Any(a =>
            a.Patient.Document == appointment.Patient.Document &&
            Math.Abs((a.Date - appointment.Date).TotalMinutes) < 15);
        if (patientConflict)
            return "Patient already has an appointment within 15 minutes of this time.";

        // If all validations pass, add the appointment to the repository.
        _appointmentRepository.Add(appointment);
        
        // Send a confirmation email to the patient.
        _emailService.SendConfirmation(appointment);

        return "Appointment scheduled successfully.";
    }
    
    /// Updates an existing appointment.
    /// <param name="appointment">The appointment with updated information.</param>
    public void UpdateAppointment(Appointment appointment)
    {
        _appointmentRepository.Update(appointment);
    }
    
    /// Deletes an appointment by its ID.
    /// <param name="id">The ID of the appointment to delete.</param>
    public void DeleteAppointment(int id)
    {
        _appointmentRepository.Delete(id);
    }
    
    /// Retrieves all appointments for a specific patient.
    /// <param name="document">The document number of the patient.</param>
    /// <returns>A collection of the patient's appointments.</returns>
    public IEnumerable<Appointment> GetAppointmentsByPatientDocument(string document)
    {
        return _appointmentRepository.GetByPatientDocument(document);
    }
    
    /// Retrieves all appointments for a specific doctor.
    /// <param name="document">The document number of the doctor.</param>
    /// <returns>A collection of the doctor's appointments.</returns>
    public IEnumerable<Appointment> GetAppointmentsByDoctorDocument(string document)
    {
        return _appointmentRepository.GetByDoctorDocument(document);
    }
}