using System.Data.SqlClient;   

namespace AgendaProgramacion2
{
    public static class Conexion
    {
        private static string cadena = @"Data Source=DESKTOP-Q4HUTQK\SQLEXPRESS;Initial Catalog=AgendaDB;Integrated Security=True;";


        public static SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}

