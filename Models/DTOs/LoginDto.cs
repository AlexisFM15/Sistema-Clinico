using System.ComponentModel.DataAnnotations;

namespace HealthcareSystem.Models.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Se requiere correo electrónico")]
        [EmailAddress(ErrorMessage = "Dirección de correo electrónico no válida")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere contraseña")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
