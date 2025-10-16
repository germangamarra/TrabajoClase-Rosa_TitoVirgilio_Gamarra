using System;
using System.Collections.Generic;
using Domain;

namespace Services
{
    public class AuditService
    {
        private readonly List<Auditory> _logs = new List<Auditory>();

        public void Register(string user, string action, string detail)
        {
            var entry = new Auditory()
            {
                Timestamp = DateTime.UtcNow,
                User = user,
                Action = action,
                Detail = detail
            };

            _logs.Add(entry);
            Console.WriteLine(entry.ToString()); 
        }

        public IEnumerable<Auditory> GetLogs()
        {
            return _logs;
        }
    }
}