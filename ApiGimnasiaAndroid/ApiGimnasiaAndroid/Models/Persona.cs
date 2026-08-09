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

       

      

        // DISPONIBILIDAD

        public List<int> DiasDisponibles { get; set; }

        public int MinutosPorSesion { get; set; }

        public string LugarEntrenamiento { get; set; }

        public List<int> IdsEquipamiento { get; set; }

        // SEGURIDAD

        public bool? RequiereEvaluacionProfesional { get; set; }

        public bool? DeclaracionConfirmada { get; set; }

        public bool? RequiereEvaluacionNutricional { get; set; }

        // ACTIVIDAD COTIDIANA

        public string ActividadDiaria { get; set; }

        // EXPERIENCIA ENTRENANDO

        public bool? EntrenaActualmente { get; set; }

        public int DiasEntrenamientoActual { get; set; }

        public int MinutosPromedio { get; set; }

        public string NivelExperiencia { get; set; }

        public Plan Plan { get; set; }

        public Persona()
        {
            DiasDisponibles = new List<int>();
            IdsEquipamiento = new List<int>();
        }






    }
}