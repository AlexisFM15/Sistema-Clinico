using System.ComponentModel.DataAnnotations;

namespace HealthcareSystem.Models.DTOs
{
    public class AppointmentDto
    {
        [Required(ErrorMessage = "Se requiere paciente")]
        public string PatientId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere un doctor")]
        public string DoctorId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere fecha de cita")]
        [DataType(DataType.DateTime)]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Reason is required")]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
