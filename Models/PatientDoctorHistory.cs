using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicAppointmentSystem.Models
{
    class PatientDoctorHistory
    {
        public int PatientID { get; set; }
        public int DoctorID { get; set; }

        public PatientDoctorHistory(int patientID, int doctorID)
        {
            PatientID = patientID;
            DoctorID = doctorID;
        }
    }
}
