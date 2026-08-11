using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using capaentidad;

namespace capadatos
{
    public class CD_Usuarios
    {
        public List<usuarios> Listar()
        {
            List<usuarios> lista = new List<usuarios>();
            using (MySqlConnection oconexion = new MySqlConnection(Conexion.cadena))
            {
                try
                {
                    string query = "SELECT id_usuario, nombre, apellido, usuario, contrasena, id_rol, activo FROM usuarios";
                    MySqlCommand cmd = new MySqlCommand(query, oconexion);
                    cmd.CommandType = System.Data.CommandType.Text;

                    oconexion.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new usuarios()
                            {
                                id_usuario = Convert.ToInt32(dr["id_usuario"]),
                                nombre = dr["nombre"].ToString(),
                                apellido = dr["apellido"].ToString(),
                                usuario = dr["usuario"].ToString(),
                                contrasena = dr["contrasena"].ToString(),
                                id_rol = Convert.ToInt32(dr["id_rol"]),
                                activo = Convert.ToBoolean(dr["activo"])
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    lista = new List<usuarios>();
                }
            }
            return lista;
        }
    }
}