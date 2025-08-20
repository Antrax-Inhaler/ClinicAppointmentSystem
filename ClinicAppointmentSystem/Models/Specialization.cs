using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentSystem.Models
{
    public class Specialization
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        // PALITAN ITO: Gawing optional (alisin ang [Required])
        [StringLength(500)]
        public string? Description { get; set; }  // Add ? to make it nullable

        // Navigation property
        public virtual ICollection<Doctor> Doctors { get; set; }
    }
}