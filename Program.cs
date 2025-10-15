using Hospital_San_Vicente.Utils;
using Hospital_San_Vicente.Services;
using Hospital_San_Vicente.Repositories;

namespace Hospital_San_Vicente;

class Program
{
    static void Main(string[] args)
    {
        // Instantiate repositories
        var doctorRepository = new DoctorRepository();
        var patientRepository = new PatientRepository();
        var appointmentRepository = new AppointmentRepository();

        // Instantiate services
        var emailService = new EmailService();
        var doctorService = new DoctorService(doctorRepository);
        var patientService = new PatientService(patientRepository);
        var appointmentService = new AppointmentService(appointmentRepository, emailService);

        // Instantiate menus
        var mainMenu = new MainMenu(doctorService, patientService, appointmentService, emailService);

        // Main menu loop
        mainMenu.ShowMenu();
    }
}
