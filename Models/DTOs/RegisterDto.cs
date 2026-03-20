using System.ComponentModel.DataAnnotations;

namespace HealthcareSystem.Models.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Se requiere correo electrónico")]
        [EmailAddress(ErrorMessage = "Dirección de correo electrónico no válida")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere contraseña")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Por favor confirme su contraseña")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere fecha de nacimiento")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Se requiere género")]
        public string Gender { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Número de teléfono inválido")]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? BloodGroup { get; set; }
    }
}
