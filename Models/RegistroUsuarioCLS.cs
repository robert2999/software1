using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication6.Models
{
  public class RegistroUsuarioCLS
  {
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "Ingrese su nombre")]
    [StringLength(100, ErrorMessage = "La longitud máxima es 100")]
    public string Nombre { get; set; }

    [Display(Name = "Apellido paterno")]
    [Required(ErrorMessage = "Ingrese su apellido paterno")]
    [StringLength(150, ErrorMessage = "La longitud máxima es 150")]
    public string ApellidoPaterno { get; set; }

    [Display(Name = "Apellido materno")]
    [Required(ErrorMessage = "Ingrese su apellido materno")]
    [StringLength(150, ErrorMessage = "La longitud máxima es 150")]
    public string ApellidoMaterno { get; set; }

    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "Ingrese su correo")]
    [EmailAddress(ErrorMessage = "Ingrese un correo válido")]
    [StringLength(200, ErrorMessage = "La longitud máxima es 200")]
    public string Email { get; set; }

    [Display(Name = "Celular")]
    [Required(ErrorMessage = "Ingrese su celular")]
    [StringLength(10, ErrorMessage = "La longitud máxima es 10")]
    public string TelefonoCelular { get; set; }

    [Display(Name = "Sexo")]
    public int? IdSexo { get; set; }

    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "Ingrese un nombre de usuario")]
    [StringLength(100, ErrorMessage = "La longitud máxima es 100")]
    public string NombreUsuario { get; set; }

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "Ingrese una contraseña")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres")]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; }

    [Display(Name = "Confirmar contraseña")]
    [Required(ErrorMessage = "Confirme la contraseña")]
    [DataType(DataType.Password)]
    [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden")]
    public string ConfirmarContrasena { get; set; }
  }
}
