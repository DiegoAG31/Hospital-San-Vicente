using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Interfaces;
using Hospital_San_Vicente.Data;

namespace Hospital_San_Vicente.Repositories;

/// Handles data operations for patients by interacting with the in-memory database.
/// This class implements the <see cref="IPatientRepository"/> interface.
public class PatientRepository : IPatientRepository
{
    /// Retrieves a patient by their document number from the database.
    /// <param name="document">The document number of the patient to find.</param>
    /// <returns>The patient object if found; otherwise, null.</returns>
    public Patient? GetByDocument(string document)
    {
        return Database.Patients.FirstOrDefault(p => p.Document == document);
    }
    
    /// Retrieves all patients from the database.
    /// <returns>An enumerable collection of all patients.</returns>
    public IEnumerable<Patient> GetAll()
    {
        return Database.Patients;
    }
    
    /// Adds a new patient to the database.
    /// <param name="patient">The patient to add.</param>
    public void Add(Patient patient)
    {
        Database.Patients.Add(patient);
    }
    
    /// Updates the details of an existing patient in the database.
    /// <param name="patient">The patient object with updated information.</param>
    public void Update(Patient patient)
    {
        var existing = GetByDocument(patient.Document);
        if (existing != null)
        {
            existing.Name = patient.Name;
            existing.Phone = patient.Phone;
            existing.Email = patient.Email;
            existing.Age = patient.Age;
        }
    }
    
    /// Deletes a patient from the database based on their document number.
    /// <param name="document">The document number of the patient to delete.</param>
    public void Delete(string document)
    {
        var patient = GetByDocument(document);
        if (patient != null)
        {
            Database.Patients.Remove(patient);
        }
    }
}