using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ApiGimnasiaAndroid.Dao
{
    public class Conexion
    {

        SqlConnection conexion;
        SqlCommand comando;
        SqlDataReader lector;


        public SqlDataReader getLector ()
        {
            return lector;
           
        }

        public Conexion ()
        {

            string cadenaConexion = "Server=(local);Database=APPMOVILGIMNASIO;Integrated Security=True;";

            conexion = new SqlConnection(cadenaConexion);

            comando = new SqlCommand();

        }


        public void SetearConsulta(string consulta)
        {

            comando.CommandType = CommandType.Text;

            comando.CommandText = consulta;



        }

        public void SetearParametro(string nombre,object valor)
        {


            comando.Parameters.AddWithValue(nombre,valor);
        }

        public void EjecutarLectura()
        {

            comando.Connection = conexion;
            conexion.Open();
            lector = comando.ExecuteReader();



        }

        public void EjecutarAccion()
        {

            comando.Connection = conexion;
            conexion.Open();
            comando.ExecuteNonQuery();



        }

        public void CerrarConexion()
        {


            if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
            {
                conexion.Close();
            }


        }



    }
}