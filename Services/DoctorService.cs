using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Interfaces;

namespace Hospital_San_Vicente.Services;

/// Provides business logic for managing doctors, acting as an intermediary
/// between the presentation layer (e.g., menus) and the data access layer (repositories).

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;


    /// Initializes a new instance of the <see cref="DoctorService"/> class.
    /// <param name="doctorRepository">The repository for accessing doctor data.</param>
    public DoctorService(IDoctorRepository doctorRepository)
    {
        _doctorRepository = doctorRepository;
    }
    
    /// Retrieves a doctor by their document number.
    /// <param name="document">The document number to search for.</param>
    /// <returns>The doctor if found; otherwise, null.</returns>
    public Doctor? GetDoctor(string document)
    {
        return _doctorRepository.GetByDocument(document);
    }
    
    /// Retrieves all doctors.
    /// <returns>A collection of all doctors.</returns>
    public IEnumerable<Doctor> GetAllDoctors()
    {
        return _doctorRepository.GetAll();
    }
    
    /// Creates a new doctor after validating that the document number is not already in use.
    /// <param name="doctor">The doctor to create.</param>
    /// <returns>True if the doctor was created successfully; false if a duplicate document exists.</returns>
    public bool CreateDoctor(Doctor doctor)
    {
        // Prevent creating a doctor with a duplicate document number.
        if (_doctorRepository.GetByDocument(doctor.Document) != null)
        {
            return false;
        }
        _doctorRepository.Add(doctor);
        return true;
    }
    
    /// Updates the information of an existing doctor.
    /// <param name="doctor">The doctor with updated information.</param>
    public void UpdateDoctor(Doctor doctor)
    {
        _doctorRepository.Update(doctor);
    }
    
    /// Deletes a doctor by their document number.
    /// <param name="document">The document number of the doctor to delete.</param>
    public void DeleteDoctor(string document)
    {
        _doctorRepository.Delete(document);
    }
}