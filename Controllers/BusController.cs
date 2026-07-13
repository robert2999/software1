using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class BusController : Controller
    {
        // GET: Bus
        List<BusCLS> listaBus = null;
        public ActionResult Index()
        {
            using (var bd = new BDPasajeEntities4())
            {
                listaBus=(from bus in bd.Buses
                          join sucursal in bd.Sucursals
                          on bus.IIDSUCURSAL equals sucursal.IIDSUCURSAL
                          join tipobus  in bd.TipoBus
                          on bus.IIDTIPOBUS equals tipobus.IIDTIPOBUS
                          join modelo in bd.Modeloes
                          on bus.IIDMODELO equals modelo.IIDMODELO
                          join marca in bd.Marcas
                          on bus.IIDMARCA equals marca.IIDMARCA
                          select new BusCLS
                          {
                              iidbus=bus.IIDBUS,
                              nombreSucursal=sucursal.NOMBRE,
                              nombreTipoBus=tipobus.NOMBRE,
                              placa=bus.PLACA,
                              fechaCompra=bus.FECHACOMPRA,
                              nombreModelo=modelo.NOMBRE,
                              numeroFilas=bus.NUMEROFILAS,
                              numeroColumnas=bus.NUMEROCOLUMNAS,
                              descripcion=bus.DESCRIPCION,
                              nombreMarca=marca.NOMBRE
                          }).ToList();
            }
                return View(listaBus);
        }
    }
}
