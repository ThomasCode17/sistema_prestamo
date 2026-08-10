using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using capaentidad;

namespace capadatos
{
    public class CD_Prestamo
    {
        public bool Registrar(prestamos obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;

            using (MySqlConnection oconexion = new MySqlConnection(Conexion.cadena))
            {
                try
                {
                    oconexion.Open();
                    MySqlTransaction tr = oconexion.BeginTransaction();

                    // 1. Insertar el Préstamo
                    string queryPrestamo = @"INSERT INTO prestamos (id_persona, id_recurso, id_usuario, fecha_prestamo, observaciones) 
                                             VALUES (@id_persona, @id_recurso, @id_usuario, NOW(), @observaciones);";

                    MySqlCommand cmdPrestamo = new MySqlCommand(queryPrestamo, oconexion, tr);
                    cmdPrestamo.Parameters.AddWithValue("@id_persona", obj.id_persona);
                    cmdPrestamo.Parameters.AddWithValue("@id_recurso", obj.id_recurso);
                    cmdPrestamo.Parameters.AddWithValue("@id_usuario", obj.id_usuario);
                    cmdPrestamo.Parameters.AddWithValue("@observaciones", obj.observaciones ?? "");
                    cmdPrestamo.ExecuteNonQuery();

                    // 2. Cambiar estado del Recurso a 'Prestado'
                    string queryRecurso = "UPDATE recursos SET estado = 'Prestado' WHERE id_recurso = @id_recurso;";
                    MySqlCommand cmdRecurso = new MySqlCommand(queryRecurso, oconexion, tr);
                    cmdRecurso.Parameters.AddWithValue("@id_recurso", obj.id_recurso);
                    cmdRecurso.ExecuteNonQuery();

                    tr.Commit();
                    respuesta = true;
                }
                catch (Exception ex)
                {
                    Mensaje = ex.Message;
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public bool RegistrarDevolucion(historial objHistorial, string nuevoEstadoRecurso, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;

            using (MySqlConnection oconexion = new MySqlConnection(Conexion.cadena))
            {
                try
                {
                    oconexion.Open();
                    MySqlTransaction tr = oconexion.BeginTransaction();

                    // 1. Registrar entrada en tabla historial (Sin fecha_devolucion_real)
                    string queryHistorial = @"INSERT INTO historial (id_prestamo, estado_devolucion, observaciones) 
                                              VALUES (@id_prestamo, @estado_devolucion, @observaciones);";

                    MySqlCommand cmdHistorial = new MySqlCommand(queryHistorial, oconexion, tr);
                    cmdHistorial.Parameters.AddWithValue("@id_prestamo", objHistorial.id_prestamo);
                    cmdHistorial.Parameters.AddWithValue("@estado_devolucion", objHistorial.estado_devolucion);
                    cmdHistorial.Parameters.AddWithValue("@observaciones", objHistorial.observaciones ?? "");
                    cmdHistorial.ExecuteNonQuery();

                    // 2. Actualizar fecha_devolucion en prestamos
                    string queryPrestamo = "UPDATE prestamos SET fecha_devolucion = NOW() WHERE id_prestamo = @id_prestamo;";
                    MySqlCommand cmdPrestamo = new MySqlCommand(queryPrestamo, oconexion, tr);
                    cmdPrestamo.Parameters.AddWithValue("@id_prestamo", objHistorial.id_prestamo);
                    cmdPrestamo.ExecuteNonQuery();

                    // 3. Actualizar estado del recurso (Disponible o Mantenimiento)
                    string queryRecurso = @"UPDATE recursos r 
                                             INNER JOIN prestamos p ON r.id_recurso = p.id_recurso 
                                             SET r.estado = @nuevoEstado 
                                             WHERE p.id_prestamo = @id_prestamo;";
                    MySqlCommand cmdRecurso = new MySqlCommand(queryRecurso, oconexion, tr);
                    cmdRecurso.Parameters.AddWithValue("@nuevoEstado", nuevoEstadoRecurso);
                    cmdRecurso.Parameters.AddWithValue("@id_prestamo", objHistorial.id_prestamo);
                    cmdRecurso.ExecuteNonQuery();

                    tr.Commit();
                    respuesta = true;
                }
                catch (Exception ex)
                {
                    Mensaje = ex.Message;
                    respuesta = false;
                }
            }
            return respuesta;
        }

        public List<recursos> ObtenerRecursosDisponibles()
        {
            List<recursos> lista = new List<recursos>();
            using (MySqlConnection oconexion = new MySqlConnection(Conexion.cadena))
            {
                try
                {
                    string query = "SELECT id_recurso, tipo, estado, observaciones, activo FROM recursos WHERE estado = 'Disponible' AND activo = 1;";
                    MySqlCommand cmd = new MySqlCommand(query, oconexion);
                    oconexion.Open();

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new recursos()
                            {
                                id_recurso = Convert.ToInt32(dr["id_recurso"]),
                                tipo = dr["tipo"].ToString(),
                                estado = dr["estado"].ToString(),
                                observaciones = dr["observaciones"] != DBNull.Value ? dr["observaciones"].ToString() : "",
                                activo = Convert.ToBoolean(dr["activo"])
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    lista = new List<recursos>();
                }
            }
            return lista;
        }

        public List<prestamos> ObtenerHistorialPorAlumno(int idPersona)
        {
            List<prestamos> lista = new List<prestamos>();
            using (MySqlConnection oconexion = new MySqlConnection(Conexion.cadena))
            {
                try
                {
                    string query = @"SELECT id_prestamo, id_persona, id_recurso, id_usuario, 
                                    fecha_prestamo, fecha_devolucion, observaciones 
                             FROM prestamos 
                             WHERE id_persona = @id_persona 
                             ORDER BY id_prestamo DESC;";
                    MySqlCommand cmd = new MySqlCommand(query, oconexion);
                    cmd.Parameters.AddWithValue("@id_persona", idPersona);
                    oconexion.Open();

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new prestamos()
                            {
                                id_prestamo = Convert.ToInt32(dr["id_prestamo"]),
                                id_persona = Convert.ToInt32(dr["id_persona"]),
                                id_recurso = Convert.ToInt32(dr["id_recurso"]),
                                id_usuario = Convert.ToInt32(dr["id_usuario"]),
                                fecha_prestamo = Convert.ToDateTime(dr["fecha_prestamo"]).ToString("yyyy-MM-dd HH:mm:ss"),
                                fecha_devolucion = dr["fecha_devolucion"] != DBNull.Value ? Convert.ToDateTime(dr["fecha_devolucion"]).ToString("yyyy-MM-dd HH:mm:ss") : null,
                                observaciones = dr["observaciones"] != DBNull.Value ? dr["observaciones"].ToString() : ""
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    lista = new List<prestamos>();
                }
            }
            return lista;
        }
    }
}