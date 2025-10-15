# Hospital Management System

This is a console-based application for managing a small hospital or clinic, built with C# and .NET. It provides functionalities for managing doctors, patients, and appointments, demonstrating a layered architecture with services, repositories, and an in-memory database.

## Features

-   **Doctor Management**: Register, edit, search, and list doctors.
-   **Patient Management**: Register, edit, search, and list patients.
-   **Appointment Scheduling**: Schedule, cancel, and mark appointments as completed.
-   **Schedule Conflict Validation**: Prevents scheduling conflicting appointments (within a 15-minute window) for both doctors and patients.
-   **Email Notifications**: Automatically sends an email confirmation to the patient when an appointment is successfully scheduled.
-   **In-Memory Data**: Uses a simple in-memory static class to simulate a database, pre-seeded with sample data for demonstration.

## Project Structure

The project follows a layered architecture to separate concerns, making it more maintainable and scalable.

-   **/Models**: Contains the core domain entities (`Person`, `Doctor`, `Patient`, `Appointment`, `EmailHistory`).
-   **/Interfaces**: Defines the contracts (interfaces) for the services and repositories, promoting loose coupling and testability.
-   **/Repositories**: Implements the data access logic (`DoctorRepository`, `PatientRepository`, `AppointmentRepository`), interacting directly with the in-memory database.
-   **/Services**: Contains the core business logic (`DoctorService`, `PatientService`, `AppointmentService`), orchestrating operations between the user interface and the repositories.
-   **/Utils**: Holds the user interface classes (`MainMenu`, `DoctorMenu`, `PatientMenu`, `AppointmentMenu`), which are responsible for handling console input and output.
-   **/Data**: Contains the `Database.cs` file, which simulates an in-memory database using static lists.
-   **Program.cs**: The main entry point of the application. It is responsible for initializing the repositories and services (Dependency Injection) and starting the main menu.

## Getting Started

### Prerequisites

-   [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later recommended)

### How to Run

1.  Clone the repository to your local machine.
2.  Open a terminal and navigate to the project's root directory (`/Hospital-San-Vicente/Hospital-San-Vicente`).
3.  Restore the project dependencies by running:
    ```bash
    dotnet restore
    ```
4.  Run the application:
    ```bash
    dotnet run
    ```
5.  The main menu will appear in the console.

## Configuration

### Email Service (SMTP)

To enable the email notification feature, you must configure your SMTP credentials in `Services/EmailService.cs`.

```csharp
// File: /Services/EmailService.cs

// Change these values to your own account
private const string FromEmail = "your-email@example.com";
private const string FromName = "Medical App";
private const string Password = "your-email-password-or-app-password"; // For Gmail, use an "App Password"
```

**Security Warning**: Storing credentials directly in source code is a significant security risk and is not recommended for production environments. For a real-world application, use a more secure method such as environment variables, Azure Key Vault, or the .NET Secret Manager.

## Dependencies

-   [MailKit](https://github.com/jstedfast/MailKit): A powerful and popular .NET library for sending and receiving email.
