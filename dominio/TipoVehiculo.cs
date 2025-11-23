using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace dominio
{
    public class TipoVehiculo
    {
        [Key]
        public int idTipoVehiculo {get; set;}
          public string tipoVehiculo {get; set;}
    }
}