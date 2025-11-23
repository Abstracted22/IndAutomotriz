using System;
using dominio;

namespace persistencia
{
    public class UnitOfWork : IDisposable
    {
        // instanciar el application context que se conecta a la base de datos
        private ApplicationContext context = new ApplicationContext();
        // crear los diferentes repositorios segun su tabla en la BD
        private RepositorioGenerico<Clientes> repoClientes;
        private RepositorioGenerico<TipoDocumento> repoTipoDocumento;
        private RepositorioGenerico<Tecnicos> repoTecnicos;
        private RepositorioGenerico<Vehiculo> repoVehiculos;
        private RepositorioGenerico<Repuesto> repoRepuesto;
        private RepositorioGenerico<Trabajo> repoTrabajo;
        private RepositorioGenerico<TipoVehiculo> repoTipoVehiculo;
        private RepositorioGenerico<OrdenesTrabajo> repoOrdenesTrabajo;

        // metodos para usar cada repositorio
        public RepositorioGenerico<Clientes> RepoClientes
        {
            get
            {

                if (this.repoClientes == null)
                {
                    this.repoClientes = new RepositorioGenerico<Clientes>(context);
                }
                return repoClientes;
            }
        }

        public RepositorioGenerico<TipoDocumento> RepoTipoDocumento
        {
            get
            {

                if (this.repoTipoDocumento == null)
                {
                    this.repoTipoDocumento = new RepositorioGenerico<TipoDocumento>(context);
                }
                return repoTipoDocumento;
            }
        }
        public RepositorioGenerico<Tecnicos> RepoTecnicos
        {
            get
            {

                if (this.repoTecnicos == null)
                {
                    this.repoTecnicos = new RepositorioGenerico<Tecnicos>(context);
                }
                return repoTecnicos;
            }
        }
        public RepositorioGenerico<Vehiculo> RepoVehiculos
        {
            get
            {

                if (this.repoVehiculos == null)
                {
                    this.repoVehiculos = new RepositorioGenerico<Vehiculo>(context);
                }
                return repoVehiculos;
            }
        }
        public RepositorioGenerico<Repuesto> RepoRepuesto
        {
            get
            {

                if (this.repoRepuesto == null)
                {
                    this.repoRepuesto = new RepositorioGenerico<Repuesto>(context);
                }
                return repoRepuesto;
            }
        }
        public RepositorioGenerico<Trabajo> RepoTrabajo
        {
            get
            {

                if (this.repoTrabajo == null)
                {
                    this.repoTrabajo = new RepositorioGenerico<Trabajo>(context);
                }
                return repoTrabajo;
            }
        }
        public RepositorioGenerico<TipoVehiculo> RepoTipoVehiculo
        {
            get
            {

                if (this.repoTipoVehiculo == null)
                {
                    this.repoTipoVehiculo = new RepositorioGenerico<TipoVehiculo>(context);
                }
                return repoTipoVehiculo;
            }
        }
        public RepositorioGenerico<OrdenesTrabajo> RepoOrdenesTrabajo
        {
            get
            {

                if (this.repoOrdenesTrabajo == null)
                {
                    this.repoOrdenesTrabajo = new RepositorioGenerico<OrdenesTrabajo>(context);
                }
                return repoOrdenesTrabajo;
            }
        }
        public void Save()
        {
            // enviar la informacion a la base de datos
            context.SaveChanges();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}