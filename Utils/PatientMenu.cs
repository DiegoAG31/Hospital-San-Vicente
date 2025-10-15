using System;
using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Services;

namespace Hospital_San_Vicente.Utils;

public class PatientMenu
{
    private readonly PatientService _patientService;

    public PatientMenu(PatientService patientService)
    {
        _patientService = patientService;
    }

    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("Patient Menu:");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("1. Register Patient");
            Console.WriteLine("2. Search Patient by Document");
            Console.WriteLine("3. Edit Patient");
            Console.WriteLine("4. List All Patients");
            Console.Write("Select an option: ");
            var option = Console.ReadLine();
            switch (option)
            {
                case "0":
                    Console.WriteLine("Exiting Patient Menu.");
                    return;
                case "1":
                    RegisterPatient();
                    break;
                case "2":
                    SearchPatientByDocument();
                    break;
                case "3":
                    EditPatient();
                    break;
                case "4":
                    ListPatients();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    public void RegisterPatient()
    {
        try
        {
            Console.Write("Enter patient's name: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) throw new Exception("Name cannot be empty.");

            Console.Write("Enter patient's document: ");
            var document = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(document)) throw new Exception("Document cannot be empty.");

            Console.Write("Enter patient's age: ");
            var ageInput = Console.ReadLine();
            if (!int.TryParse(ageInput, out int age) || age < 0) throw new Exception("Age must be a valid non-negative number.");

            Console.Write("Enter patient's phone: ");
            var phone = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(phone)) throw new Exception("Phone cannot be empty.");

            Console.Write("Enter patient's email: ");
            var email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email)) throw new Exception("Email cannot be empty.");

            var patient = new Patient { Name = name, Document = document, Age = age, Phone = phone, Email = email };
            var result = _patientService.CreatePatient(patient);
            Console.WriteLine(result ? "Patient registered successfully." : "Patient could not be registered (duplicate document or error).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void EditPatient()
    {
        try
        {
            Console.Write("Enter patient's document to edit: ");
            var document = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(document)) throw new Exception("Document cannot be empty.");
            var patient = _patientService.GetPatient(document);
            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;
            }
            Console.Write("Enter new name (leave blank to keep current): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) patient.Name = name;
            Console.Write("Enter new age (leave blank to keep current): ");
            var ageInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(ageInput) && int.TryParse(ageInput, out int age) && age >= 0) patient.Age = age;
            Console.Write("Enter new phone (leave blank to keep current): ");
            var phone = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(phone)) patient.Phone = phone;
            Console.Write("Enter new email (leave blank to keep current): ");
            var email = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(email)) patient.Email = email;
            _patientService.UpdatePatient(patient);
            Console.WriteLine("Patient information updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void SearchPatientByDocument()
    {
        try
        {
            Console.Write("Enter patient's document to search: ");
            var document = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(document)) throw new Exception("Document cannot be empty.");
            var patient = _patientService.GetPatient(document);
            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
            }
            else
            {
                Console.WriteLine($"Name: {patient.Name}, Document: {patient.Document}, Age: {patient.Age}, Phone: {patient.Phone}, Email: {patient.Email}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void ListPatients()
    {
        var patients = _patientService.GetAllPatients();
        Console.WriteLine("Registered Patients:");
        foreach (var patient in patients)
        {
            Console.WriteLine(patient.ToString());
        }
    }
}