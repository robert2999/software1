using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebApplication6.Filters
{
  public class SeguridadAttribute : ActionFilterAttribute
  {
    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
      var sesionUsuario = filterContext.HttpContext.Session["IdUsuario"];

      if (sesionUsuario == null)
      {
        filterContext.Result = new RedirectToRouteResult(
            new RouteValueDictionary(new
            {
              controller = "Account",
              action = "Login"
            })
        );

        return;
      }

      base.OnActionExecuting(filterContext);
    }
  }
}
