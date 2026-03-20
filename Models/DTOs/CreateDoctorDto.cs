using System.ComponentModel.DataAnnotations;

namespace HealthcareSystem.Models.DTOs
{
    public class CreateDoctorDto
    {
        [Required(ErrorMessage = "Se requiere correo electrónico")]
        [EmailAddress(ErrorMessage = "Dirección de correo electrónico no válida")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere contraseña")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere especialización")]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Número de teléfono inválido")]
        public string? Phone { get; set; }

        [Range(0, 10000, ErrorMessage = "La tarifa de consulta debe estar entre 0 y 10000")]
        public double ConsultationFee { get; set; }
    }
}
