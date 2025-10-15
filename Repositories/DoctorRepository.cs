using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Interfaces;
using Hospital_San_Vicente.Data;

namespace Hospital_San_Vicente.Repositories;

/// Manages data operations for doctors, interacting directly with the in-memory database.
/// This class implements the <see cref="IDoctorRepository"/> interface.
public class DoctorRepository : IDoctorRepository
{
    /// Retrieves a doctor by their document number from the database.
    /// <param name="document">The document number of the doctor to find.</param>
    /// <returns>The doctor object if found; otherwise, null.</returns>
    public Doctor? GetByDocument(string document)
    {
        return Database.Doctors.FirstOrDefault(d => d.Document == document);
    }

    /// Retrieves all doctors from the database.
    /// <returns>An enumerable collection of all doctors.</returns>
    public IEnumerable<Doctor> GetAll()
    {
        return Database.Doctors;
    }
    
    /// Adds a new doctor to the database.
    /// <param name="doctor">The doctor to add.</param>
    public void Add(Doctor doctor)
    {
        Database.Doctors.Add(doctor);
    }
    
    /// Updates the details of an existing doctor in the database.
    /// <param name="doctor">The doctor object with updated information.</param>
    public void Update(Doctor doctor)
    {
        var existing = GetByDocument(doctor.Document);
        if (existing != null)
        {
            existing.Name = doctor.Name;
            existing.Phone = doctor.Phone;
            existing.Email = doctor.Email;
            existing.Specialty = doctor.Specialty;
        }
    }
    
    /// Deletes a doctor from the database based on their document number.
    /// <param name="document">The document number of the doctor to delete.</param>
    public void Delete(string document)
    {
        var doctor = GetByDocument(document);
        if (doctor != null)
        {
            Database.Doctors.Remove(doctor);
        }
    }
}