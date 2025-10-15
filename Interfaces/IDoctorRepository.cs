using Hospital_San_Vicente.Models;

namespace Hospital_San_Vicente.Interfaces;

public interface IDoctorRepository
{
    Doctor? GetByDocument(string document);
    IEnumerable<Doctor> GetAll();
    void Add(Doctor doctor);
    void Update(Doctor doctor);
    void Delete(string document);
}
