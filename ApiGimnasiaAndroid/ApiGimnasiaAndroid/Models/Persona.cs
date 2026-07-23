using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApiGimnasiaAndroid.Models
{
    public class Persona
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public int Edad { get; set; }

        public double PesoActual { get; set; }

        public double Altura { get; set; }

        public string Objetivo { get; set; }

        public string Enfermedades { get; set; }

        public string Molestias { get; set; }

        public Plan Plan { get; set; }

        public Persona()
        {
        }






    }
}