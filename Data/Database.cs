using System.Collections.Generic;
using Hospital_San_Vicente.Models;

namespace Hospital_San_Vicente.Data;

/// <summary>
/// Simulated database for storing entities in memory.
/// </summary>
public static class Database
{
    public static List<Patient> Patients { get; set; } = new List<Patient>();
    public static List<Doctor> Doctors { get; set; } = new List<Doctor>();
    public static List<Appointment> Appointments { get; set; } = new List<Appointment>();
    public static List<EmailHistory> EmailHistories { get; set; } = new List<EmailHistory>();

    static Database()
    {
        // Seed Doctors
        Doctors.Add(new Doctor { Name = "John Smith", Document = "D001", Specialty = "Cardiology", Phone = "555-1234", Email = "john.smith@hospital.com" });
        Doctors.Add(new Doctor { Name = "Emily Brown", Document = "D002", Specialty = "Neurology", Phone = "555-5678", Email = "emily.brown@hospital.com" });
        Doctors.Add(new Doctor { Name = "Michael Green", Document = "D003", Specialty = "Pediatrics", Phone = "555-8765", Email = "michael.green@hospital.com" });

        // Seed Patients
        Patients.Add(new Patient { Name = "Diego", Document = "P001", Age = 30, Phone = "555-4321", Email = "diegoks097@gmail.com" });
        Patients.Add(new Patient { Name = "Bob Williams", Document = "P002", Age = 45, Phone = "555-6789", Email = "bob.williams@hospital.com" });
        Patients.Add(new Patient { Name = "Carol Davis", Document = "P003", Age = 22, Phone = "555-9876", Email = "carol.davis@hospital.com" });

        // Seed Appointments
        Appointments.Add(new Appointment {
            Id = 1,
            Date = DateTime.Now.AddDays(1),
            Status = AppointmentStatus.Scheduled,
            Patient = Patients[0],
            Doctor = Doctors[0]
        });
        Appointments.Add(new Appointment {
            Id = 2,
            Date = DateTime.Now.AddDays(2),
            Status = AppointmentStatus.Scheduled,
            Patient = Patients[1],
            Doctor = Doctors[1]
        });
        Appointments.Add(new Appointment {
            Id = 3,
            Date = DateTime.Now.AddDays(-1),
            Status = AppointmentStatus.Completed,
            Patient = Patients[2],
            Doctor = Doctors[2]
        });

        // Seed EmailHistory
        EmailHistories.Add(new EmailHistory {
            Id = 1,
            Recipient = Patients[0].Email,
            Subject = "Appointment Confirmation",
            Message = "Your appointment is scheduled for tomorrow.",
            Status = EmailStatus.Sent,
            SentDate = DateTime.Now.AddDays(-1)
        });
        EmailHistories.Add(new EmailHistory {
            Id = 2,
            Recipient = Patients[1].Email,
            Subject = "Appointment Confirmation",
            Message = "Your appointment is scheduled for the day after tomorrow.",
            Status = EmailStatus.NotSent,
            SentDate = DateTime.Now
        });
    }
}