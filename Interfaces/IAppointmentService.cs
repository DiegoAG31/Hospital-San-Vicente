using Hospital_San_Vicente.Models;

namespace Hospital_San_Vicente.Interfaces;

public interface IAppointmentService
{
    Appointment? GetAppointment(int id);
    IEnumerable<Appointment> GetAllAppointments();
    string CreateAppointment(Appointment appointment);
    void UpdateAppointment(Appointment appointment);
    void DeleteAppointment(int id);
}
