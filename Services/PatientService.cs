using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Interfaces;

namespace Hospital_San_Vicente.Services;

/// Provides business logic for managing patients, serving as a layer between the UI
/// and the data repository.
public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    
    /// Initializes a new instance of the <see cref="PatientService"/> class.
    /// <param name="patientRepository">The repository for accessing patient data.</param>
    public PatientService(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }
    
    /// Retrieves a patient by their document number.
    /// <param name="document">The document number to search for.</param>
    /// <returns>The patient if found; otherwise, null.</returns>
    public Patient? GetPatient(string document)
    {
        return _patientRepository.GetByDocument(document);
    }
    
    /// Retrieves all registered patients.
    /// <returns>A collection of all patients.</returns>
    public IEnumerable<Patient> GetAllPatients()
    {
        return _patientRepository.GetAll();
    }
    
    /// Creates a new patient, ensuring the document number is unique.
    /// <param name="patient">The patient to create.</param>
    /// <returns>True if the patient was created successfully; false if the document number already exists.</returns>
    public bool CreatePatient(Patient patient)
    {
        // Check for an existing patient with the same document to prevent duplicates.
        if (_patientRepository.GetByDocument(patient.Document) != null)
        {
            return false;
        }
        _patientRepository.Add(patient);
        return true;
    }
    
    /// Updates the information of an existing patient.
    /// <param name="patient">The patient with updated information.</param>
    public void UpdatePatient(Patient patient)
    {
        _patientRepository.Update(patient);
    }
    
    /// Deletes a patient by their document number.
    /// <param name="document">The document number of the patient to delete.</param>
    public void DeletePatient(string document)
    {
        _patientRepository.Delete(document);
    }
}