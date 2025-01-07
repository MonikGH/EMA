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
        public List<Artista> Artistas { get; set; }
        public List<Escenario> Escenarios { get; set; }
    }

    public class Festival
    {
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }
        public List<Edicion> Ediciones { get; set; }
    }

    public class Artista
    {
        public string Nombre { get; set; }
        public string Genero { get; set; }
        public string Biografia { get; set; }
        public string Contacto { get; set; }
        public decimal Cache { get; set; }
        public string Escenario { get; set; }
        public DateTime Dia { get; set; }
        public string Hora { get; set; }
        public string Estado { get; set; }
        public string ImagenRuta { get; set; }
        public string NombreReal { get; set; }
        public string Direccion { get; set; }
        public decimal NumeroTelf { get; set; }
        public string Correo { get; set; }
        public string Alojamiento { get; set; }
        public List<string> Peticiones { get; set; }
    }

    /*
         public class Artista
    {
        public string ImagenRuta { get; set; }
        public string NombreReal { get; set; }
        public string Direccion { get; set; }
        public decimal NumeroTelf { get; set; }
        public string Correo { get; set; }
    }

    public class Grupo
    {
        public string Nombre { get; set; }
        public string Genero { get; set; }
        public string Biografia { get; set; }
        public string Contacto { get; set; }
        public decimal Cache { get; set; }
        public string Escenario { get; set; }
        public DateTime Dia { get; set; }
        public string Hora { get; set; }
        public string Estado { get; set; }
        public string Alojamiento { get; set; }
        public List<string> Peticiones { get; set; }
    }
    */

    public class Escenario
    {
        public string Nombre { get; set; }
        public string Aforo { get; set; }
        public string Ubicacion { get; set; }
        public string ArtistaGrupo { get; set; }
        public string Día { get; set; }
        public string Hora { get; set; }
    }
}

