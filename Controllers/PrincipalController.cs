using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication6.Filters;

namespace WebApplication6.Controllers
{
  [Seguridad]
  public class PrincipalController : Controller
    {
    public ActionResult Index()
    {
      return View();
    }
  }
}
