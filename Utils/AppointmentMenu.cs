using System;
using System.Linq;
using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Services;
using Hospital_San_Vicente.Data;

namespace Hospital_San_Vicente.Utils;

public class AppointmentMenu
{
    private readonly AppointmentService _appointmentService;
    private readonly DoctorService _doctorService;
    private readonly PatientService _patientService;
    private readonly EmailService _emailService;

    public AppointmentMenu(AppointmentService appointmentService, DoctorService doctorService, PatientService patientService, EmailService emailService)
    {
        _appointmentService = appointmentService;
        _doctorService = doctorService;
        _patientService = patientService;
        _emailService = emailService;
    }

    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("Appointment Menu:");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("1. Schedule Appointment");
            Console.WriteLine("2. Cancel Appointment");
            Console.WriteLine("3. Mark Appointment as Completed");
            Console.WriteLine("4. List Appointments by Patient");
            Console.WriteLine("5. List Appointments by Doctor");
            Console.WriteLine("6. Show Email History");
            Console.Write("Select an option: ");
            var option = Console.ReadLine();
            switch (option)
            {
                case "0":
                    return;
                case "1":
                    ScheduleAppointment();
                    break;
                case "2":
                    CancelAppointment();
                    break;
                case "3":
                    CompleteAppointment();
                    break;
                case "4":
                    ListAppointmentsByPatient();
                    break;
                case "5":
                    ListAppointmentsByDoctor();
                    break;
                case "6":
                    ShowEmailHistory();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    private void ScheduleAppointment()
    {
        try
        {
            Console.Write("Enter patient document: ");
            var patientDocument = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(patientDocument)) throw new Exception("Patient document cannot be empty.");
            var patient = _patientService.GetPatient(patientDocument);
            if (patient == null) throw new Exception("Patient not found.");

            Console.Write("Enter doctor document: ");
            var doctorDocument = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(doctorDocument)) throw new Exception("Doctor document cannot be empty.");
            var doctor = _doctorService.GetDoctor(doctorDocument);
            if (doctor == null) throw new Exception("Doctor not found.");

            Console.Write("Enter appointment date and time (yyyy-MM-dd HH:mm): ");
            var dateInput = Console.ReadLine();
            if (!DateTime.TryParseExact(dateInput, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                throw new Exception("Invalid date format.");

            var appointment = new Appointment { Date = date, Status = AppointmentStatus.Scheduled, Patient = patient, Doctor = doctor };
            var result = _appointmentService.CreateAppointment(appointment);
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void CancelAppointment()
    {
        try
        {
            Console.Write("Enter appointment ID to cancel: ");
            var idInput = Console.ReadLine();
            if (!int.TryParse(idInput, out int id)) throw new Exception("Invalid appointment ID.");
            var appointment = _appointmentService.GetAppointment(id);
            if (appointment == null) throw new Exception("Appointment not found.");
            appointment.ChangeStatus(AppointmentStatus.Cancelled);
            _appointmentService.UpdateAppointment(appointment);
            Console.WriteLine("Appointment cancelled successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void CompleteAppointment()
    {
        try
        {
            Console.Write("Enter appointment ID to mark as completed: ");
            var idInput = Console.ReadLine();
            if (!int.TryParse(idInput, out int id)) throw new Exception("Invalid appointment ID.");
            var appointment = _appointmentService.GetAppointment(id);
            if (appointment == null) throw new Exception("Appointment not found.");
            appointment.ChangeStatus(AppointmentStatus.Completed);
            _appointmentService.UpdateAppointment(appointment);
            Console.WriteLine("Appointment marked as completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void ListAppointmentsByPatient()
    {
        Console.WriteLine("Enter patient document:");
        var document = Console.ReadLine();
        var appointments = _appointmentService.GetAppointmentsByPatientDocument(document);
        Console.WriteLine($"Appointments for patient {document}:");
        foreach (var app in appointments)
        {
            Console.WriteLine(app.ToString());
        }
    }

    private void ListAppointmentsByDoctor()
    {
        Console.WriteLine("Enter doctor document:");
        var document = Console.ReadLine();
        var appointments = _appointmentService.GetAppointmentsByDoctorDocument(document);
        Console.WriteLine($"Appointments for doctor {document}:");
        foreach (var app in appointments)
        {
            Console.WriteLine(app.ToString());
        }
    }

    private void ShowEmailHistory()
    {
        var histories = Database.EmailHistories;
        Console.WriteLine("Email History:");
        foreach (var history in histories)
        {
            Console.WriteLine($"ID: {history.Id}, Recipient: {history.Recipient}, Subject: {history.Subject}, Status: {history.Status}, SentDate: {history.SentDate}");
        }
    }
}