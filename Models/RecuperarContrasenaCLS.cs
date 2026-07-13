using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication6.Models
{
  public class RecuperarContrasenaCLS
  {
    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "Ingrese su usuario")]
    public string NombreUsuario { get; set; }

    [Display(Name = "Correo electronico")]
    [Required(ErrorMessage = "Ingrese su correo")]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido")]
    public string Email { get; set; }

    [Display(Name = "Nueva contrasena")]
    [Required(ErrorMessage = "Ingrese la nueva contrasena")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contrasena debe tener entre 6 y 100 caracteres")]
    [DataType(DataType.Password)]
    public string NuevaContrasena { get; set; }

    [Display(Name = "Confirmar contrasena")]
    [Required(ErrorMessage = "Confirme la nueva contrasena")]
    [DataType(DataType.Password)]
    [Compare("NuevaContrasena", ErrorMessage = "Las contrasenas no coinciden")]
    public string ConfirmarContrasena { get; set; }
  }
}
