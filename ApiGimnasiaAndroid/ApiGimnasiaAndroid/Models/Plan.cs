using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApiGimnasiaAndroid.Models
{
    public class Plan
    {
        public int IdPlan { get; set; }

        public string TipoPlan { get; set; }

        public string Descripcion { get; set; }

        public bool Activo { get; set; }

       // public List<Ejercicio> ListaEjercicios { get; set; } = new List<Ejercicio>();

      //  public List<Alimento> ListaAlimentos { get; set; } = new List<Alimento>();

        public List<Persona> ListaPersonas { get; set; } = new List<Persona>();



    }
}