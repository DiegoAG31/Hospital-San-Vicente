using Hospital_San_Vicente.Models;

namespace Hospital_San_Vicente.Interfaces;

public interface IDoctorService
{
    Doctor? GetDoctor(string document);
    IEnumerable<Doctor> GetAllDoctors();
    bool CreateDoctor(Doctor doctor);
    void UpdateDoctor(Doctor doctor);
    void DeleteDoctor(string document);
}
