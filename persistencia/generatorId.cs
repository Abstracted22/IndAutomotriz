using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace persistencia
{
    public static class generatorId
    {
        public static string generateId() {
            string cadenaAleatoria = string.Empty;
            cadenaAleatoria = Guid.NewGuid().ToString();
            return cadenaAleatoria;
        }
    }
}