using System;
using System.ComponentModel.DataAnnotations;
namespace dominio
{
    public class Repuesto
    {
        [Key]
        public string idRepuesto {get; set;}
        public string descripcionRepuesto {get; set;}
        public int cantidad {get; set;}
        public string FK_idOd {get; set;}
    }
}
