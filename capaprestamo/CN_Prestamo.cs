using System;
using System.Collections.Generic;
using capadatos;
using capaentidad;

namespace capanegocio
{
    public class CN_Prestamo
    {
        private CD_Prestamo objcd_prestamo = new CD_Prestamo();

        public bool RegistrarPrestamo(prestamos obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (obj.id_persona <= 0)
            {
                Mensaje += "Debe seleccionar un alumno válido.\n";
            }
            if (obj.id_recurso <= 0)
            {
                Mensaje += "Debe seleccionar un recurso disponible.\n";
            }
            if (obj.id_usuario <= 0)
            {
                Mensaje += "Error de sesión: No se identificó el usuario encargado.\n";
            }

            if (!string.IsNullOrEmpty(Mensaje))
            {
                return false;
            }

            return objcd_prestamo.Registrar(obj, out Mensaje);
        }

        public bool RegistrarDevolucion(historial objHistorial, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (objHistorial.id_prestamo <= 0)
            {
                Mensaje += "Debe especificar un préstamo válido.\n";
            }
            if (string.IsNullOrWhiteSpace(objHistorial.estado_devolucion))
            {
                Mensaje += "Debe indicar el estado físico del recurso al momento de la devolución.\n";
            }

            if (!string.IsNullOrEmpty(Mensaje))
            {
                return false;
            }

            string nuevoEstadoRecurso = objHistorial.estado_devolucion.Trim().Equals("Dañado", StringComparison.OrdinalIgnoreCase)
                ? "Mantenimiento"
                : "Disponible";

            return objcd_prestamo.RegistrarDevolucion(objHistorial, nuevoEstadoRecurso, out Mensaje);
        }

        public List<recursos> ObtenerComputadorasDisponibles()
        {
            return objcd_prestamo.ObtenerComputadorasDisponibles();
        }

        public List<recursos> ObtenerLibrosDisponibles()
        {
            return objcd_prestamo.ObtenerLibrosDisponibles();
        }

        public List<prestamos> ObtenerHistorialPorAlumno(int idPersona)
        {
            if (idPersona <= 0)
            {
                return new List<prestamos>();
            }

            return objcd_prestamo.ObtenerHistorialPorAlumno(idPersona);
        }
    }
}