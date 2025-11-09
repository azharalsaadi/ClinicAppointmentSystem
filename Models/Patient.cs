using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Models
{
    class Patient
    {
        public int PatientID { get; set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public string Phone { get; set; }

        public Patient(int patientID, string fullName, string nationalID, string phone)
        {
            PatientID = patientID;
            FullName = fullName;
            NationalID = nationalID;
            Phone = phone;
        }
    }
}

