using Hospital_San_Vicente.Models;

namespace Hospital_San_Vicente.Interfaces;

public interface IAppointmentRepository
{
    Appointment? GetById(int id);
    IEnumerable<Appointment> GetAll();
    void Add(Appointment appointment);
    void Update(Appointment appointment);
    void Delete(int id);
    IEnumerable<Appointment> GetByPatientDocument(string document);
    IEnumerable<Appointment> GetByDoctorDocument(string document);
}