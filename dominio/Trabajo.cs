using System;
using System.ComponentModel.DataAnnotations;
namespace dominio
{
    public class Trabajo
    {
        [Key]
         public string idTrabajo {get; set;}
        public string descripcionTrabajo {get; set;}
        public string FK_idOd {get; set;}
    }
}
