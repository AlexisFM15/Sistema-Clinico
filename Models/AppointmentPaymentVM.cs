using System.ComponentModel.DataAnnotations;

namespace HealthcareSystem.Models
{
    public class AppointmentPaymentVM
    {
        [Required]
        public string DoctorId { get; set; } = string.Empty;

        public string? PatientId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public string Reason { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public decimal ConsultationFee { get; set; }

        [Required(ErrorMessage = "El nombre del titular es obligatorio")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de tarjeta es obligatorio")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de expiración es obligatoria")]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "El CVV es obligatorio")]
        public string CVV { get; set; } = string.Empty;
    }
}