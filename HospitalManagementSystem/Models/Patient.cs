using System;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public int PatientID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Gender { get; set; }

        public DateTime BirthDate { get; set; }

        public string Phone { get; set; }
    }
}