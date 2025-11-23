using System;
using System.Linq;
using dominio;
using persistencia;

namespace consola
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Iniciando la aplicación...");
                
                using (var _context = new ApplicationContext())
                {
                    Console.WriteLine("Conectando a la base de datos...");
                    
                    // Verificar si la base de datos existe
                    bool dbExists = _context.Database.CanConnect();
                    Console.WriteLine($"¿La base de datos existe? {dbExists}");
                    
                    if (dbExists)
                    {
                        Console.WriteLine("Consultando clientes...");
                        var repoClientes = new RepositorioGenerico<Clientes>(_context);
                        var clientes = repoClientes.Get();
                        
                        Console.WriteLine($"Número de clientes encontrados: {clientes?.Count() ?? 0}");
                        
                        if (clientes != null && clientes.Any())
                        {
                            foreach (var cliente in clientes)
                            {
                                Console.WriteLine("----------------------");
                                Console.WriteLine($"ID: {cliente.idCliente}");
                                Console.WriteLine($"Nombre: {cliente.nombre} {cliente.apellido}");
                                Console.WriteLine($"Documento: {cliente.numeroDocumento}");
                                Console.WriteLine("----------------------");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron clientes en la base de datos.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("¡Error! No se pudo conectar a la base de datos.");
                        Console.WriteLine("Verifica que la base de datos 'vehiculoDB' exista y que la cadena de conexión sea correcta.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("¡Se produjo un error!");
                Console.WriteLine($"Mensaje: {ex.Message}");
                Console.WriteLine($"Detalles: {ex.InnerException?.Message}");
            }
            
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}