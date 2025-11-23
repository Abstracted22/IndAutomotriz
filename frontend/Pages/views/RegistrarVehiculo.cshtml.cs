using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using persistencia;
using dominio;

namespace TallerAutos.Frontend.Pages
{
    public class RegistrarVehiculo : PageModel
    {
        [BindProperty]
        public Vehiculo vehiculos{get; set;}
        public IEnumerable<TipoVehiculo> tipoVehiculo { get; set; }
        private UnitOfWork unitOfWork = new UnitOfWork();

        public RegistrarVehiculo()
        {
            tipoVehiculo = unitOfWork.RepoTipoVehiculo.Get();
        }

        public void OnGet()
        {

        }

        public void OnPost()
        {
            vehiculos.FK_idCliente="41ac5185-9cd8-41a7-9320-f6d7a7629deb";
            unitOfWork.RepoVehiculos.Insert(vehiculos);
            unitOfWork.Save();
        }

    }
}