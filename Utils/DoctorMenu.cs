using System;
using System.Linq;
using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Services;

namespace Hospital_San_Vicente.Utils;

public class DoctorMenu
{
    private readonly DoctorService _doctorService;

    public DoctorMenu(DoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    public void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("Doctor Menu:");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("1. Register Doctor");
            Console.WriteLine("2. Search Doctor by Document");
            Console.WriteLine("3. Edit Doctor");
            Console.WriteLine("4. List All Doctors");
            Console.WriteLine("5. List Doctors by Specialty");
            Console.Write("Select an option: ");
            var option = Console.ReadLine();
            switch (option)
            {
                case "0":
                    Console.WriteLine("Exiting Doctor Menu.");
                    return;
                case "1":
                    RegisterDoctor();
                    break;
                case "2":
                    SearchDoctorByDocument();
                    break;
                case "3":
                    EditDoctor();
                    break;
                case "4":
                    ListDoctors();
                    break;
                case "5":
                    ListDoctorsBySpecialty();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    public void RegisterDoctor()
    {
        try
        {
            Console.Write("Enter doctor's name: ");
            var name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) throw new Exception("Name cannot be empty.");

            Console.Write("Enter doctor's document: ");
            var document = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(document)) throw new Exception("Document cannot be empty.");

            Console.Write("Enter doctor's specialty: ");
            var specialty = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(specialty)) throw new Exception("Specialty cannot be empty.");

            Console.Write("Enter doctor's phone: ");
            var phone = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(phone)) throw new Exception("Phone cannot be empty.");

            Console.Write("Enter doctor's email: ");
            var email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email)) throw new Exception("Email cannot be empty.");

            var doctor = new Doctor { Name = name, Document = document, Specialty = specialty, Phone = phone, Email = email };
            var result = _doctorService.CreateDoctor(doctor);
            Console.WriteLine(result ? "Doctor registered successfully." : "Doctor could not be registered (duplicate document or error).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void SearchDoctorByDocument()
    {
        try
        {
            Console.Write("Enter doctor's document to search: ");
            var document = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(document)) throw new Exception("Document cannot be empty.");
            var doctor = _doctorService.GetDoctor(document);
            if (doctor == null)
            {
                Console.WriteLine("Doctor not found.");
            }
            else
            {
                Console.WriteLine($"Name: {doctor.Name}, Document: {doctor.Document}, Specialty: {doctor.Specialty}, Phone: {doctor.Phone}, Email: {doctor.Email}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public void EditDoctor()
    {
        try
        {
            Console.Write("Enter doctor's document to edit: ");
            var document = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(document)) throw new Exception("Document cannot be empty.");
            var doctor = _doctorService.GetDoctor(document);
            if (doctor == null)
            {
                Console.WriteLine("Doctor not found.");
                return;
            }
            Console.Write("Enter new name (leave blank to keep current): ");
            var name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) doctor.Name = name;
            Console.Write("Enter new specialty (leave blank to keep current): ");
            var specialty = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(specialty)) doctor.Specialty = specialty;
            Console.Write("Enter new phone (leave blank to keep current): ");
            var phone = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(phone)) doctor.Phone = phone;
            Console.Write("Enter new email (leave blank to keep current): ");
            var email = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(email)) doctor.Email = email;
            _doctorService.UpdateDoctor(doctor);
            Console.WriteLine("Doctor information updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void ListDoctors()
    {
        var doctors = _doctorService.GetAllDoctors();
        Console.WriteLine("Registered Doctors:");
        foreach (var doctor in doctors)
        {
            Console.WriteLine(doctor.ToString());
        }
    }

    private void ListDoctorsBySpecialty()
    {
        Console.WriteLine("Enter specialty to filter:");
        var specialty = Console.ReadLine();
        var doctors = _doctorService.GetAllDoctors().Where(d => d.Specialty.Equals(specialty, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine($"Doctors with specialty '{specialty}':");
        foreach (var doctor in doctors)
        {
            Console.WriteLine(doctor.ToString());
        }
    }
}