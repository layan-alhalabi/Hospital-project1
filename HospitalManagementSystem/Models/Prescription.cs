namespace HospitalManagementSystem.Models
{
    public class Prescription
    {
        public int PrescriptionID { get; set; }

        public int RecordID { get; set; }

        public string MedicineName { get; set; }

        public string Dosage { get; set; }
    }
}