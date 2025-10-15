using System;
using Hospital_San_Vicente.Services;

namespace Hospital_San_Vicente.Utils;

public class MainMenu
{
    private readonly DoctorService _doctorService;
    private readonly PatientService _patientService;
    private readonly AppointmentService _appointmentService;
    private readonly EmailService _emailService;

    public MainMenu(DoctorService doctorService, PatientService patientService, AppointmentService appointmentService, EmailService emailService)
    {
        _doctorService = doctorService;
        _patientService = patientService;
        _appointmentService = appointmentService;
        _emailService = emailService;
    }

    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("Main Menu:");
            Console.WriteLine("0. Exit Application");
            Console.WriteLine("1. Doctor Menu");
            Console.WriteLine("2. Patient Menu");
            Console.WriteLine("3. Appointment Menu");
            Console.Write("Select an option: ");
            var option = Console.ReadLine();
            switch (option)
            {
                case "0":
                    Console.WriteLine("Exiting application. Goodbye!");
                    return;
                case "1":
                    var doctorMenu = new DoctorMenu(_doctorService);
                    doctorMenu.ShowMenu();
                    break;
                case "2":
                    var patientMenu = new PatientMenu(_patientService);
                    patientMenu.ShowMenu();
                    break;
                case "3":
                    var appointmentMenu = new AppointmentMenu(_appointmentService, _doctorService, _patientService, _emailService);
                    appointmentMenu.ShowMenu();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
}