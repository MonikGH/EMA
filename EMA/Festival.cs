using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Xml.Linq;
using EMA;

namespace EMA
{
    public class Edicion
    {
        public string Anio { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; }
        public decimal PrecioVIP { get; set; }
        public decimal PrecioNormal { get; set; }
        public string VideoPromocional { get; set; }
        public List<string> Galeria { get; set; }
        public List<string> Patrocinadores { get; set; }
    }

    public class Festival
    {
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public List<Edicion> Ediciones { get; set; }
    }

}

