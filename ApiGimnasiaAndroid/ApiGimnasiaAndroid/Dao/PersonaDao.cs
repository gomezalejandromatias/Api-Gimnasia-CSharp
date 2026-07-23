using ApiGimnasiaAndroid.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ApiGimnasiaAndroid.Dao
{
    public class PersonaDao
    {

    

        public List<Persona> Listar()
        {
            Conexion conexion = new Conexion();
            List<Persona> lista = new List<Persona>();

            try
            {
                conexion.SetearConsulta("SELECT IdPersona, Nombre, Edad, PesoActual, Altura, Objetivo, Enfermedades, Molestias FROM Persona");

                conexion.EjecutarLectura();

                while (conexion.getLector().Read())
                {
                    Persona aux = new Persona();

                    aux.Id = (int)conexion.getLector()["IdPersona"];
                    aux.Nombre = (string)conexion.getLector()["Nombre"];
                    aux.Edad = (int)conexion.getLector()["Edad"];
                    aux.PesoActual = Convert.ToDouble(conexion.getLector()["PesoActual"]);
                    aux.Altura = Convert.ToDouble(conexion.getLector()["Altura"]);
                    aux.Objetivo = (string)conexion.getLector()["Objetivo"];
                    aux.Enfermedades = (string)conexion.getLector()["Enfermedades"];
                    aux.Molestias = (string)conexion.getLector()["Molestias"];

                    lista.Add(aux);
                }

                return lista;
            }
            finally
            {
                conexion.CerrarConexion();
            }
        }

    }
}