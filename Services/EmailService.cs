using System;
using MailKit.Net.Smtp;
using MimeKit;
using Hospital_San_Vicente.Models;
using Hospital_San_Vicente.Data;

namespace Hospital_San_Vicente.Services
{
    
    /// Provides services for sending emails, such as appointment confirmations.

    public class EmailService
    {
        // SMTP configuration for the sender's email account.

        private const string FromEmail = "diegoag3107@gmail.com";
        private const string FromName = "Medical App";
        private const string Password = "kdrp tlyy pins dokd";
        
        /// Sends a confirmation email for a given appointment.

        public bool SendConfirmation(Appointment app)
        {
            try
            {
                // Validate that the appointment and patient email are valid before proceeding.
                if (app == null || app.Patient == null || string.IsNullOrWhiteSpace(app.Patient.Email))
                {
                    Console.WriteLine("Error: Patient email is missing. Email was not sent.");
                    return false;
                }

                // Create a new email message using MimeKit.
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(FromName, FromEmail));
                message.To.Add(new MailboxAddress(app.Patient.Name, app.Patient.Email));
                message.Subject = "Appointment Confirmation";

                // Construct the plain text body of the email with appointment details.
                message.Body = new TextPart("plain")
                {
                    Text = $"Hello {app.Patient.Name},\n\n" +
                           $"Your appointment with Dr. {app.Doctor.Name} ({app.Doctor.Specialty}) " +
                           $"is scheduled for {app.Date:dddd, MMMM dd yyyy, HH:mm}.\n\n" +
                           "Thank you for using our service!"
                };

                // Configure and use the SMTP client from MailKit to send the email.
                using (var client = new SmtpClient())
                {
                    // Connect to the Gmail SMTP server on port 587, using STARTTLS for security.
                    client.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    
                    // Authenticate with the sender's email credentials.
                    client.Authenticate(FromEmail, Password);
                    
                    // Send the email and disconnect gracefully.
                    client.Send(message);
                    client.Disconnect(true);
                }

                // Create a record of the sent email for history tracking.
                var email = new EmailHistory
                {
                    Id = new Random().Next(1, 1000000), // Note: Using Random for ID is not robust for a real application.
                    Recipient = app.Patient.Email,
                    Subject = message.Subject,
                    Message = message.TextBody,
                    Status = EmailStatus.Sent,
                    SentDate = DateTime.Now
                };

                // Add the email record to the in-memory database.
                Database.EmailHistories.Add(email);
                Console.WriteLine($"Email sent to {app.Patient.Email}");
                return true;
            }
            catch (Exception ex)
            {
                // Log any errors that occur during the email sending process.
                Console.WriteLine($"Error sending email: {ex.Message}");
                return false;
            }
        }
    }
}
