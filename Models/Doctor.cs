using ClinicAppointmentSystem.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Models
{
    class Doctor
    {
       
        public int DoctorID { get; set; }
        public string FullName { get; set; }
        public Specialty Specialty { get; set; }  
        public string Phone { get; set; }

        public Doctor(int doctorID, string fullName, Specialty specialty, string phone)
        {
            DoctorID = doctorID;
            FullName = fullName;
            Specialty = specialty;
            Phone = phone;
        }
    }

}
