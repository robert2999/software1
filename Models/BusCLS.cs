using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication6.Models
{
    public class BusCLS
    {
        [Display(Name = "Id Bus")]
        public int iidbus { get; set; }
        [Display(Name ="Id de sucursal")]
        public int iidsucursal { get; set; }
        [Display(Name = "Nombre de Sucursal")]
        public string nombreSucursal { get; set; }
        [Display(Name = "Id Tipo Bus")]
        public int iidtipobus { get; set; }
        [Display(Name = "Nombre Tipo Bus")]
        public string nombreTipoBus { get; set; }
        [Display(Name = "Placa")]
        public string placa { get; set; }
        [Display(Name = "Fecha de Compra")]
        public DateTime? fechaCompra { get; set; }
        [Display(Name = "Id Modelo")]
        public int iidmodelo { get; set; }
        [Display(Name = "Nombre Modelo")]
        public string nombreModelo { get; set; }
        [Display(Name ="Numero de filas")]
        public int? numeroFilas  { get; set; }
        [Display(Name = "Numero de columnas")]
        public int? numeroColumnas { get; set; }
        [Display(Name = "Descripcion")]
        public string descripcion { get; set; } 
        public bool bhabilitado { get; set; }
        [Display(Name = "Id Marca")]
        public  int iddmarca { get; set; }
        [Display(Name = "Nombre Marca")]
        public string nombreMarca { get; set; }
    }
}