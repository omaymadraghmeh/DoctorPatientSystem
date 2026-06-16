using System.ComponentModel.DataAnnotations;

namespace ClinicSystem.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorID { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Specialty { get; set; }

        [Required]
        public double ClinicFee { get; set; }

        public int ExperienceYears { get; set; }

        public string Phone { get; set; }

        public string Description { get; set; }
    }
}