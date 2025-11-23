using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using dominio;
using persistencia;

namespace TallerAutos.Frontend.Pages
{
    public class Registro : PageModel
    {
        [BindProperty]
        public Clientes cliente { get; set; }
        [BindProperty]
        public Tecnicos tecnico { get; set; }
        public IEnumerable<TipoDocumento> tipoDocumento { get; set; }
        private UnitOfWork unitOfWork = new UnitOfWork();


        public Registro()
        {
            tipoDocumento = unitOfWork.RepoTipoDocumento.Get();
        }



        public void OnGet()
        {

        }

        public IActionResult OnPost()
        {
            bool registro = false;
            cliente.idCliente = generatorId.generateId();
            if (tecnico.titulo == "texto temporal")
            {
                try
                {
                    unitOfWork.RepoClientes.Insert(cliente);
                    unitOfWork.Save();
                    registro = true;
                }
                catch
                {
                    registro = false;
                }
            }
            else
            {
                try
                {

                    tecnico.idTecnico = cliente.idCliente;
                    tecnico.numeroDocumento = cliente.numeroDocumento;
                    tecnico.nombre = cliente.nombre;
                    tecnico.apellido = cliente.apellido;
                    tecnico.correo = cliente.correo;
                    tecnico.telefono = cliente.telefono;
                    tecnico.contrasena = cliente.contrasena;
                    tecnico.FK_idTipoDocumento = cliente.FK_idTipoDocumento;
                    unitOfWork.RepoTecnicos.Insert(tecnico);
                    unitOfWork.Save();
                    registro = true;
                }
                catch
                {
                    registro = false;
                }

            }

            return Redirect($"../Index?registro={registro}");
        }
    }
}