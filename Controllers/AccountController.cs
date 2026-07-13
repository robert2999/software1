using System.Linq;
using System.Web.Mvc;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
  public class AccountController : Controller
  {
    public ActionResult Index()
    {
      return RedirectToAction("Login");
    }

    public ActionResult Login()
    {
      if (Session["IdUsuario"] != null)
      {
        return RedirectToAction("Index", "Principal");
      }

      return View(new LoginCLS());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Login(LoginCLS modelo)
    {
      if (!ModelState.IsValid)
      {
        return View("Login", modelo);
      }

      using (var bd = new BDPasajeEntities4())
      {
        string usuarioIngresado = modelo.NombreUsuario.Trim();
        string contrasenaIngresada = modelo.Contrasena.Trim();

        var usuario = bd.Usuarios.FirstOrDefault(u =>
            u.NOMBREUSUARIO == usuarioIngresado &&
            u.CONTRA == contrasenaIngresada &&
            u.bhabilitado == 1);

        if (usuario == null)
        {
          ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
          return View("Login", modelo);
        }

        Session["IdUsuario"] = usuario.IIDUSUARIO;
        Session["NombreUsuario"] = usuario.NOMBREUSUARIO;
        Session["IdRol"] = usuario.IIDROL;
        Session["TipoUsuario"] = usuario.TIPOUSUARIO;
        Session["IdReferencia"] = usuario.IID;
      }

      return RedirectToAction("Index", "Principal");
    }

    public ActionResult Registro()
    {
      CargarSexos();
      return View(new RegistroUsuarioCLS());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Registro(RegistroUsuarioCLS modelo)
    {
      if (!ModelState.IsValid)
      {
        CargarSexos();
        return View("Registro", modelo);
      }

      using (var bd = new BDPasajeEntities4())
      {
        string nombreUsuario = modelo.NombreUsuario.Trim();

        bool existeUsuario = bd.Usuarios.Any(u =>
            u.NOMBREUSUARIO == nombreUsuario &&
            u.bhabilitado == 1);

        if (existeUsuario)
        {
          ModelState.AddModelError("NombreUsuario", "Este nombre de usuario ya existe.");
          CargarSexos();
          return View("Registro", modelo);
        }

        var cliente = new Cliente
        {
          NOMBRE = modelo.Nombre.Trim(),
          APPATERNO = modelo.ApellidoPaterno.Trim(),
          APMATERNO = modelo.ApellidoMaterno.Trim(),
          EMAIL = modelo.Email.Trim(),
          IIDSEXO = modelo.IdSexo,
          TELEFONOCELULAR = modelo.TelefonoCelular.Trim(),
          TELEFONOFIJO= "",
          BHABILITADO = 1,
          bTieneUsuario = 1,
          TIPOUSUARIO = "C"
        };

        bd.Clientes.Add(cliente);
        bd.SaveChanges();

        var usuario = new Usuario
        {
          NOMBREUSUARIO = nombreUsuario,
          CONTRA = modelo.Contrasena.Trim(),
          TIPOUSUARIO = "C",
          IID = cliente.IIDCLIENTE,
          IIDROL = ObtenerRolClienteId(bd),
          bhabilitado = 1
        };

        bd.Usuarios.Add(usuario);
        bd.SaveChanges();
      }

      TempData["MensajeRegistro"] = "Registro completado. Ahora puede iniciar sesión.";
      return RedirectToAction("Login");
    }

    public ActionResult RecuperarContrasena()
    {
      return View(new RecuperarContrasenaCLS());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult RecuperarContrasena(RecuperarContrasenaCLS modelo)
    {
      if (!ModelState.IsValid)
      {
        return View("RecuperarContrasena", modelo);
      }

      using (var bd = new BDPasajeEntities4())
      {
        string usuarioIngresado = modelo.NombreUsuario.Trim();
        string correoIngresado = modelo.Email.Trim();

        var usuario = (from u in bd.Usuarios
                       join c in bd.Clientes
                       on u.IID equals c.IIDCLIENTE
                       where u.NOMBREUSUARIO == usuarioIngresado
                             && c.EMAIL == correoIngresado
                             && u.bhabilitado == 1
                             && c.BHABILITADO == 1
                       select u).FirstOrDefault();

        if (usuario == null)
        {
          ModelState.AddModelError("", "No se encontró una cuenta con ese usuario y correo.");
          return View("RecuperarContrasena", modelo);
        }

        usuario.CONTRA = modelo.NuevaContrasena.Trim();
        bd.SaveChanges();
      }

      TempData["MensajeRegistro"] = "Contraseña actualizada correctamente. Ahora puede iniciar sesión.";
      return RedirectToAction("Login");
    }

    public ActionResult Logout()
    {
      Session.Clear();
      Session.Abandon();

      return RedirectToAction("Login");
    }

    private void CargarSexos()
    {
      using (var bd = new BDPasajeEntities4())
      {
        var listaSexo = bd.Sexoes
            .Where(s => s.BHABILITADO == 1)
            .Select(s => new SelectListItem
            {
              Text = s.NOMBRE,
              Value = s.IIDSEXO.ToString()
            })
            .ToList();

        listaSexo.Insert(0, new SelectListItem
        {
          Text = "--Seleccione--",
          Value = ""
        });

        ViewBag.listaSexo = listaSexo;
      }
    }

    private int? ObtenerRolClienteId(BDPasajeEntities4 bd)
    {
      var rolCliente = bd.Rols.FirstOrDefault(r =>
          r.BHABILITADO == 1 &&
          r.NOMBRE.ToLower().Contains("cliente"));

      if (rolCliente != null)
      {
        return rolCliente.IIDROL;
      }

      var primerRol = bd.Rols.FirstOrDefault(r => r.BHABILITADO == 1);

      if (primerRol != null)
      {
        return primerRol.IIDROL;
      }

      return null;
    }
  }
}
