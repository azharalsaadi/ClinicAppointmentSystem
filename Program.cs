using System;
using System.Collections.Generic;
using System.Linq;
using ClinicAppointmentSystem.Enum;
using ClinicAppointmentSystem.Models;

namespace ClinicAppointmentSystem
{
    class Program
    {
        // Data Storage (in-memory)
        static List<Patient> patients = new List<Patient>();
        static List<Doctor> doctors = new List<Doctor>();
        static List<Appointment> appointments = new List<Appointment>();
        static List<PatientDoctorHistory> patientDoctorHistory = new List<PatientDoctorHistory>();

        static int nextPatientID = 1;
        static int nextDoctorID = 1;
        static int nextAppointmentID = 1;

        // ===== Main Method =====
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n============================================");
                Console.WriteLine("     Welcome to Oman Clinic Appointment System");
                Console.WriteLine("============================================");
                Console.WriteLine("1. Register New Patient");
                Console.WriteLine("2. Add New Doctor");
                Console.WriteLine("3. Search Doctor by Specialty");
                Console.WriteLine("4. Book Appointment");
                Console.WriteLine("5. View Patient Appointments");
                Console.WriteLine("6. View All Appointments");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RegisterPatient();
                        break;
                    case "2":
                        AddDoctor();
                        break;
                    case "3":
                        SearchDoctorBySpecialty();
                        break;
                    case "4":
                        BookAppointment();
                        break;
                    case "5":
                        ViewPatientAppointments();
                        break;
                    case "6":
                        ViewAllAppointments();
                        break;
                    case "7":
                        Console.WriteLine("👋 Thank you for using Oman Clinic Appointment System. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("❌ Invalid choice! Please try again.");
                        break;
                }

                Console.WriteLine("--------------------------------------------");
            }
        }

        // ===== 1. Register New Patient =====
        static void RegisterPatient()
        {
            Console.WriteLine("-- Register New Patient --");

            Console.Write("Enter Patient Name: ");
            string fullName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("❌ Name cannot be empty!");
                return;
            }

            Console.Write("Enter National ID: ");
            string nationalID = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nationalID))
            {
                Console.WriteLine("❌ National ID cannot be empty!");
                return;
            }

            // Check duplicate National ID
            if (patients.Any(p => p.NationalID == nationalID))
            {
                Console.WriteLine("❌ Patient with this National ID already exists!");
                return;
            }

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(phone))
            {
                Console.WriteLine("❌ Phone number cannot be empty!");
                return;
            }

            Patient newPatient = new Patient(nextPatientID++, fullName, nationalID, phone);
            patients.Add(newPatient);

            Console.WriteLine("✅ Patient registered successfully!");
        }

        // ===== 2. Add New Doctor =====
        static void AddDoctor()
        {
            Console.WriteLine("-- Add New Doctor --");

            Console.Write("Enter Doctor Name: ");
            string fullName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                Console.WriteLine("❌ Name cannot be empty!");
                return;
            }

            Console.WriteLine("\nAvailable Specialties:");
            Console.WriteLine("1. Pediatrics");
            Console.WriteLine("2. Cardiology");
            Console.WriteLine("3. Dermatology");
            Console.Write("Enter Specialty (1-3): ");

            string specialtyChoice = Console.ReadLine();
            Specialty specialty;

            switch (specialtyChoice)
            {
                case "1":
                    specialty = Specialty.Pediatrics;
                    break;
                case "2":
                    specialty = Specialty.Cardiology;
                    break;
                case "3":
                    specialty = Specialty.Dermatology;
                    break;
                default:
                    Console.WriteLine("❌ Invalid specialty choice!");
                    return;
            }

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(phone))
            {
                Console.WriteLine("❌ Phone number cannot be empty!");
                return;
            }

            Doctor newDoctor = new Doctor(nextDoctorID++, fullName, specialty, phone);
            doctors.Add(newDoctor);

            Console.WriteLine("✅ Doctor added successfully!");
        }

        // ===== 3. Search Doctor by Specialty =====
        static void SearchDoctorBySpecialty()
        {
            Console.WriteLine("-- Search Doctor by Specialty --");

            if (doctors.Count == 0)
            {
                Console.WriteLine("❌ No doctors registered!");
                return;
            }

            Console.WriteLine("\nAvailable Specialties:");
            Console.WriteLine("1. Pediatrics");
            Console.WriteLine("2. Cardiology");
            Console.WriteLine("3. Dermatology");
            Console.Write("Enter Specialty to search (1-3): ");

            string specialtyChoice = Console.ReadLine();
            Specialty? specialty = null;

            switch (specialtyChoice)
            {
                case "1":
                    specialty = Specialty.Pediatrics;
                    break;
                case "2":
                    specialty = Specialty.Cardiology;
                    break;
                case "3":
                    specialty = Specialty.Dermatology;
                    break;
                default:
                    Console.WriteLine("❌ Invalid specialty choice!");
                    return;
            }

            var matchingDoctors = doctors.Where(d => d.Specialty == specialty).ToList();

            if (matchingDoctors.Count == 0)
            {
                Console.WriteLine($"❌ No doctors found with specialty: {specialty}");
                return;
            }

            Console.WriteLine("🔎 Doctors Found:");
            foreach (var doctor in matchingDoctors)
            {
                Console.WriteLine($"- {doctor.FullName} | Phone: {doctor.Phone}");
            }
        }

        // ===== 4. Book Appointment =====
        static void BookAppointment()
        {
            Console.WriteLine("-- Book Appointment --");

            if (patients.Count == 0)
            {
                Console.WriteLine("❌ No patients registered!");
                return;
            }

            if (doctors.Count == 0)
            {
                Console.WriteLine("❌ No doctors registered!");
                return;
            }

            Console.Write("Enter Patient National ID: ");
            string nationalID = Console.ReadLine();

            var patient = patients.FirstOrDefault(p => p.NationalID == nationalID);
            if (patient == null)
            {
                Console.WriteLine("❌ Patient not found!");
                return;
            }

            // Check if patient already has an appointment (One-to-One)
            if (appointments.Any(a => a.PatientID == patient.PatientID))
            {
                Console.WriteLine("❌ This patient already has an appointment!");
                return;
            }

            Console.Write("Enter Doctor Name: ");
            string doctorName = Console.ReadLine();

            var doctor = doctors.FirstOrDefault(d =>
                d.FullName.Equals(doctorName, StringComparison.OrdinalIgnoreCase));

            if (doctor == null)
            {
                Console.WriteLine("❌ Doctor not found!");
                return;
            }

            Console.Write("Enter Appointment Date (dd/mm/yyyy): ");
            string dateInput = Console.ReadLine();

            DateTime appointmentDate;
            if (!DateTime.TryParseExact(dateInput, "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out appointmentDate))
            {
                Console.WriteLine("❌ Invalid date format!");
                return;
            }

            // Check if doctor is already booked on this date (One-to-Many)
            bool isDoctorBooked = appointments.Any(a =>
                a.DoctorID == doctor.DoctorID &&
                a.AppointmentDate.Date == appointmentDate.Date);

            if (isDoctorBooked)
            {
                Console.WriteLine("❌ Doctor is already booked on this date!");
                return;
            }

            // Create appointment
            Appointment newAppointment = new Appointment(
                nextAppointmentID++,
                patient.PatientID,
                doctor.DoctorID,
                appointmentDate
            );
            appointments.Add(newAppointment);

            // Update PatientDoctorHistory (Many-to-Many)
            UpdatePatientDoctorHistory(patient.PatientID, doctor.DoctorID);

            Console.WriteLine("✅ Appointment booked successfully!");
        }

        // Update PatientDoctorHistory
        static void UpdatePatientDoctorHistory(int patientID, int doctorID)
        {
            bool exists = patientDoctorHistory.Any(h =>
                h.PatientID == patientID && h.DoctorID == doctorID);

            if (!exists)
            {
                patientDoctorHistory.Add(new PatientDoctorHistory(patientID, doctorID));
            }
        }

        // ===== 5. View Patient Appointments =====
        static void ViewPatientAppointments()
        {
            Console.WriteLine("-- View Patient Appointments --");

            if (patients.Count == 0)
            {
                Console.WriteLine("❌ No patients registered!");
                return;
            }

            Console.Write("Enter Patient National ID: ");
            string nationalID = Console.ReadLine();

            var patient = patients.FirstOrDefault(p => p.NationalID == nationalID);
            if (patient == null)
            {
                Console.WriteLine("❌ Patient not found!");
                return;
            }

            var appointment = appointments.FirstOrDefault(a => a.PatientID == patient.PatientID);

            if (appointment == null)
            {
                Console.WriteLine($"❌ No appointments found for {patient.FullName}");
                return;
            }

            var doctor = doctors.First(d => d.DoctorID == appointment.DoctorID);

            Console.WriteLine($"📋 Appointments for {patient.FullName}:");
            Console.WriteLine($"- Date: {appointment.AppointmentDate.ToString("dd/MM/yyyy")} | " +
                            $"Doctor: {doctor.FullName} | Specialty: {doctor.Specialty}");
        }

        // ===== 6. View All Appointments =====
        static void ViewAllAppointments()
        {
            Console.WriteLine("-- View All Appointments --");

            if (appointments.Count == 0)
            {
                Console.WriteLine("❌ No appointments booked!");
                return;
            }

            Console.WriteLine("📅 All Booked Appointments:");

            int counter = 1;
            foreach (var appointment in appointments)
            {
                var patient = patients.First(p => p.PatientID == appointment.PatientID);
                var doctor = doctors.First(d => d.DoctorID == appointment.DoctorID);

                Console.WriteLine($"{counter}. Patient: {patient.FullName} | " +
                                $"Doctor: {doctor.FullName} | " +
                                $"Date: {appointment.AppointmentDate.ToString("dd/MM/yyyy")} | " +
                                $"Specialty: {doctor.Specialty}");
                counter++;
            }
        }
    }
}

