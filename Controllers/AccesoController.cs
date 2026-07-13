using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class AccesoController : Controller
    {
    private const string TIPO_CLIENTE = "C";
    private const string TIPO_EMPLEADO = "E";
    private const int ROL_CLIENTE = 2;

    [HttpGet]
    public ActionResult Login()
    {
      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Login(LoginCLS model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      string nombreUsuario = model.NombreUsuario.Trim();
      string contrasenaHash = CifrarSHA256(model.Contrasena);

      using (var bd = new BDPasajeEntities4())
      {
        var usuario = bd.Usuarios.FirstOrDefault(u =>
            u.NOMBREUSUARIO == nombreUsuario &&
            u.CONTRA == contrasenaHash &&
            u.bhabilitado == 1
        );

        if (usuario == null)
        {
          ModelState.AddModelError(
              "",
              "El usuario o la contraseña son incorrectos."
          );

          return View(model);
        }
        Session["IIDUSUARIO"] = usuario.IIDUSUARIO;
        Session["NOMBREUSUARIO"] = usuario.NOMBREUSUARIO;
        Session["TIPOUSUARIO"] = usuario.TIPOUSUARIO;
        Session["IIDROL"] = usuario.IIDROL;
        Session["IIDPERSONA"] = usuario.IID;

        return RedirectToAction("Index", "Home");
      }
    }

    [HttpGet]
    public ActionResult Registro()
    {
      using (var bd = new BDPasajeEntities4())
      {
        CargarSexos(bd);
      }

      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Registro(RegistroUsuarioCLS model)
    {
      using (var bd = new BDPasajeEntities4())
      {
        if (!ModelState.IsValid)
        {
          CargarSexos(bd, model.IdSexo);
          return View(model);
        }

        string nombreUsuario = model.NombreUsuario.Trim();
        string correo = model.Email.Trim();
        string celular = model.TelefonoCelular.Trim();

        // Evitar usuarios repetidos.
        bool existeUsuario = bd.Usuarios.Any(u =>
            u.NOMBREUSUARIO == nombreUsuario
        );

        if (existeUsuario)
        {
          ModelState.AddModelError(
              "NombreUsuario",
              "El nombre de usuario ya está registrado."
          );

          CargarSexos(bd, model.IdSexo);
          return View(model);
        }
        bool existeCorreo = bd.Clientes.Any(c =>
            c.EMAIL != null &&
            c.EMAIL == correo
        );

        if (existeCorreo)
        {
          ModelState.AddModelError(
              "Email",
              "El correo electrónico ya está registrado."
          );

          CargarSexos(bd, model.IdSexo);
          return View(model);
        }

        using (var transaccion = bd.Database.BeginTransaction())
        {
          try
          {
          
            var cliente = new Cliente
            {
              NOMBRE = model.Nombre.Trim(),
              APPATERNO = model.ApellidoPaterno.Trim(),
              APMATERNO = model.ApellidoMaterno.Trim(),
              EMAIL = correo,
              TELEFONOCELULAR = celular,
              IIDSEXO = model.IdSexo,

              DIRECCION = null,
              TELEFONOFIJO = null,

              BHABILITADO = 1,
              bTieneUsuario = 0,
              IIDUSUARIO = null
            };

            bd.Clientes.Add(cliente);
            bd.SaveChanges();

            string contrasenaHash =
                CifrarSHA256(model.Contrasena);
            var usuario = new Usuario
            {
              NOMBREUSUARIO = nombreUsuario,
              CONTRA = contrasenaHash,
              TIPOUSUARIO = TIPO_CLIENTE,
              IID = cliente.IIDCLIENTE,
              IIDROL = ROL_CLIENTE,
              bhabilitado = 1
            };

            bd.Usuarios.Add(usuario);
            bd.SaveChanges();
            cliente.IIDUSUARIO = usuario.IIDUSUARIO;
            cliente.bTieneUsuario = 1;

            bd.SaveChanges();

            transaccion.Commit();

            TempData["MensajeRegistro"] =
                "La cuenta fue registrada correctamente.";

            return RedirectToAction("Login");
          }
          catch (Exception)
          {
            transaccion.Rollback();

            ModelState.AddModelError(
                "",
                "No se pudo completar el registro. Revise los datos e inténtelo nuevamente."
            );

            CargarSexos(bd, model.IdSexo);
            return View(model);
          }
        }
      }
    }


    [HttpGet]
    public ActionResult RecuperarContrasena()
    {
      return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult RecuperarContrasena(
        RecuperarContrasenaCLS model)
    {
      if (!ModelState.IsValid)
      {
        return View(model);
      }

      string nombreUsuario = model.NombreUsuario.Trim();
      string correo = model.Email.Trim();

      using (var bd = new BDPasajeEntities4())
      {
        var usuario = bd.Usuarios.FirstOrDefault(u =>
            u.NOMBREUSUARIO == nombreUsuario &&
            u.bhabilitado == 1
        );

        if (usuario == null)
        {
          ModelState.AddModelError(
              "",
              "No se encontró una cuenta habilitada con ese usuario."
          );

          return View(model);
        }

        bool correoCoincide = false;

        if (usuario.TIPOUSUARIO == TIPO_CLIENTE)
        {
          correoCoincide = bd.Clientes.Any(c =>
              (
                  c.IIDUSUARIO == usuario.IIDUSUARIO ||
                  c.IIDCLIENTE == usuario.IID
              ) &&
              c.EMAIL != null &&
              c.EMAIL == correo
          );
        }
        else if (usuario.TIPOUSUARIO == TIPO_EMPLEADO)
        {
          /*
           * Para empleados se verifica el correo en Empleado.
           */
          correoCoincide = bd.Empleadoes.Any(e =>
              (
                  e.IIDUSUARIO == usuario.IIDUSUARIO ||
                  e.IIDEMPLEADO == usuario.IID
              ) &&
              e.EMAIL != null &&
              e.EMAIL == correo
          );
        }

        if (!correoCoincide)
        {
          ModelState.AddModelError(
              "Email",
              "El correo no corresponde al usuario ingresado."
          );

          return View(model);
        }

        usuario.CONTRA = CifrarSHA256(
            model.NuevaContrasena
        );

        bd.SaveChanges();

        TempData["MensajeLogin"] =
            "La contraseña fue actualizada correctamente.";

        return RedirectToAction("Login");
      }
    }


    public ActionResult CerrarSesion()
    {
      Session.Clear();
      Session.Abandon();

      return RedirectToAction("Login");
    }

    
    private void CargarSexos(
        BDPasajeEntities4 bd,
        int? idSexoSeleccionado = null)
    {
      var listaSexos = bd.Sexoes
          .Where(s => s.BHABILITADO == 1)
          .Select(s => new
          {
            s.IIDSEXO,
            s.NOMBRE
          })
          .ToList();

      ViewBag.ListaSexo = new SelectList(
          listaSexos,
          "IIDSEXO",
          "NOMBRE",
          idSexoSeleccionado
      );
    }

    // ============================================================
    // CIFRAR CONTRASEÑA
    // ============================================================

    private string CifrarSHA256(string texto)
    {
      using (SHA256 sha256 = SHA256.Create())
      {
        byte[] datos = Encoding.UTF8.GetBytes(texto);
        byte[] hash = sha256.ComputeHash(datos);

        StringBuilder resultado = new StringBuilder();

        foreach (byte item in hash)
        {
          resultado.Append(item.ToString("X2"));
        }

        return resultado.ToString();
      }
    }
  }
}
