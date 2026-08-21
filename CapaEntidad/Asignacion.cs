using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Asignacion
    {
        public int Id { get; set; }
        public int IdChofer { get; set; }
        public int IdAutobus { get; set; }
        public int IdRuta { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public bool Activa { get; set; }
        public string Chofer { get; set; }
        public string Autobus { get; set; }
        public string Ruta { get; set; }
    }
}
