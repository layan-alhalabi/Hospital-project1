namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int DoctorID { get; set; }

        public string DoctorName { get; set; }

        public string Specialty { get; set; }

        public string Phone { get; set; }

        public int DepartmentID { get; set; }
    }
}