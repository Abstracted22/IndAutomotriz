using System;
using System.Data;
using System.ComponentModel.DataAnnotations;


namespace dominio
{
    public class Clientes 
    {   
        [Key]
        public string idCliente {get; set;}
        public string numeroDocumento {get; set;}
        public string correo {get; set;}
        public string nombre {get; set;}
        public string apellido {get; set;}
        public string telefono {get; set;}
        public string contrasena {get; set;}
        public int FK_idTipoDocumento {get; set;}
    }
}