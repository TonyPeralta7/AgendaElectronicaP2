using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace AgendaProgramacion2
{
    internal class ContactoDAO
    {
        public static void Insertar(Contacto c)
        {
            using (var con = Conexion.ObtenerConexion())
            {
                
                string query = "INSERT INTO Contactos (Nombre, Apellido, FechaNacimiento, Direccion, Genero, EstadoCivil, Movil, Telefono, Correo) " +
                               "VALUES (@Nombre, @Apellido, @Fecha, @Dir, @Gen, @Est, @Mov, @Tel, @Cor)";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                    cmd.Parameters.AddWithValue("@Fecha", c.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Dir", c.Direccion);
                    cmd.Parameters.AddWithValue("@Gen", c.Genero);
                    cmd.Parameters.AddWithValue("@Est", c.EstadoCivil);
                    cmd.Parameters.AddWithValue("@Mov", c.Movil);
                    cmd.Parameters.AddWithValue("@Tel", c.Telefono);
                    cmd.Parameters.AddWithValue("@Cor", c.Correo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ACTUALIZAR
        public static void Modificar(Contacto c)
        {
            using (var con = Conexion.ObtenerConexion())
            {
               
                string query = "UPDATE Contactos SET Nombre=@Nombre, Apellido=@Apellido, FechaNacimiento=@Fecha, Direccion=@Dir, " +
                               "Genero=@Gen, EstadoCivil=@Est, Movil=@Mov, Telefono=@Tel, Correo=@Cor WHERE Id=@Id";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    cmd.Parameters.AddWithValue("@Nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@Apellido", c.Apellido);
                    cmd.Parameters.AddWithValue("@Fecha", c.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@Dir", c.Direccion);
                    cmd.Parameters.AddWithValue("@Gen", c.Genero);
                    cmd.Parameters.AddWithValue("@Est", c.EstadoCivil);
                    cmd.Parameters.AddWithValue("@Mov", c.Movil);
                    cmd.Parameters.AddWithValue("@Tel", c.Telefono);
                    cmd.Parameters.AddWithValue("@Cor", c.Correo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // BUSCAR
        public static Contacto BuscarPorNombre(string nombre)
        {
            using (var con = Conexion.ObtenerConexion())
            {
                
                string query = "SELECT * FROM Contactos WHERE Nombre=@Nombre";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Contacto
                            {
                                Id = (int)dr["Id"],
                                Nombre = dr["Nombre"].ToString(),
                                Apellido = dr["Apellido"].ToString(),
                                FechaNacimiento = (DateTime)dr["FechaNacimiento"],
                                Direccion = dr["Direccion"].ToString(),
                                Genero = dr["Genero"].ToString(),
                                EstadoCivil = dr["EstadoCivil"].ToString(),
                                Movil = dr["Movil"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Correo = dr["Correo"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        // ELIMINAR
        public static void Eliminar(int id)
        {
            using (var con = Conexion.ObtenerConexion())
            {
             
                string query = "DELETE FROM Contactos WHERE Id=@Id";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
