using Hospital_San_Vicente.Models;

namespace Hospital_San_Vicente.Interfaces;

public interface IPatientService
{
    Patient? GetPatient(string document);
    IEnumerable<Patient> GetAllPatients();
    bool CreatePatient(Patient patient);
    void UpdatePatient(Patient patient);
    void DeletePatient(string document);
}
