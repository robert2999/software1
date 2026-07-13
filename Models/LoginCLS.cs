using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace WebApplication6.Models
{
  public class LoginCLS
  {
    [Display(Name = "Usuario")]
    [Required(ErrorMessage = "Ingrese su usuario")]
    public string NombreUsuario { get; set; }

    [Display(Name = "Contraseña")]
    [Required(ErrorMessage = "Ingrese su contraseña")]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; }

  }
}
