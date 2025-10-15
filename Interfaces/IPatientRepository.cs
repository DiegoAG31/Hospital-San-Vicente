using Hospital_San_Vicente.Models;

namespace Hospital_San_Vicente.Interfaces;

public interface IPatientRepository
{
    Patient? GetByDocument(string document);
    IEnumerable<Patient> GetAll();
    void Add(Patient patient);
    void Update(Patient patient);
    void Delete(string document);
}
