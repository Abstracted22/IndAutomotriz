using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using persistencia;
using dominio;

namespace TallerAutos.App.Frontend.Pages
{

    public class ConsultarCliente : PageModel
    {
       private readonly ApplicationContext _context;
        private readonly RepositorioGenerico<Clientes> repoClientes;

        public IEnumerable<Clientes> clientes { get; set; }
        public ConsultarCliente() {
            this._context = new ApplicationContext();
            this.repoClientes = new RepositorioGenerico<Clientes>(_context);
        }

        public IActionResult OnGet()
        {
            clientes = repoClientes.Get();
            return Page();
        }
    }
}