using System;
using System.Collections.Generic;
using Domain;

namespace Services
{
    public class AuditService
    {
        private readonly List<Auditory> _logs = new List<Auditory>();

        public void Registrar(string usuario, string accion, string detalle)
        {
            var entry = new Auditory()
            {
                Timestamp = DateTime.UtcNow,
                Usuario = usuario,
                Accion = accion,
                Detalle = detalle
            };

            _logs.Add(entry);
            Console.WriteLine(entry.ToString()); // También lo imprime por consola
        }

        public IEnumerable<Auditory> ObtenerLogs()
        {
            return _logs;
        }
    }
}