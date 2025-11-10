using Domain;
using Repository;
using System.Text;
using ClosedXML.Excel;

namespace Services
{
    public class AuditService
    {
        private readonly AuditoryRepository _auditoryRepository;

        public AuditService(AuditoryRepository auditoryRepository)
        {
            _auditoryRepository = auditoryRepository;
        }

        public void Register(string user, string action, string detail)
        {
            var entry = new Auditory
            {
                Timestamp = DateTime.UtcNow,
                User = user,
                Action = action,
                Detail = detail
            };

            _auditoryRepository.addAuditory(entry);
            Console.WriteLine(entry.ToString());
        }

        public IEnumerable<Auditory> GetLogs()
        {
            return _auditoryRepository.GetAuditories();
        }
        
        public string ExportCsv(DateTime fromUtc, DateTime toUtc, char separator = ';')
        {
            var rows = _auditoryRepository
                .GetAuditories()
                .Where(a => a.Timestamp >= fromUtc && a.Timestamp <= toUtc)
                .OrderBy(a => a.Timestamp)
                .ToList();

            var sb = new StringBuilder();

     
            sb.AppendLine(string.Join(separator, new[] { "Timestamp", "User", "Action", "Detail" }));

   
            foreach (var a in rows)
            {
                string ts = a.Timestamp.ToUniversalTime().ToString("o"); // ISO-8601 en UTC
                sb.AppendLine(string.Join(separator, new[]
                {
                    Csv(ts, separator),
                    Csv(a.User ?? string.Empty, separator),
                    Csv(a.Action ?? string.Empty, separator),
                    Csv(a.Detail ?? string.Empty, separator)
                }));
            }

            return sb.ToString();
            
            static string Csv(string value, char sep)
            {
                if (value.IndexOfAny(new[] { '\n', '\r', '"', sep }) >= 0)
                {
                    value = value.Replace("\"", "\"\"");
                    return $"\"{value}\"";
                }
                return value;
            }
        }

    
        public byte[] ExportXlsx(DateTime fromUtc, DateTime toUtc)
        {
            var rows = _auditoryRepository
                .GetAuditories()
                .Where(a => a.Timestamp >= fromUtc && a.Timestamp <= toUtc)
                .OrderBy(a => a.Timestamp)
                .ToList();

            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("Audits");
            
            ws.Cell(1, 1).Value = "Timestamp";
            ws.Cell(1, 2).Value = "User";
            ws.Cell(1, 3).Value = "Action";
            ws.Cell(1, 4).Value = "Detail";
            ws.Range(1, 1, 1, 4).Style.Font.Bold = true;
            
            var r = 2;
            foreach (var a in rows)
            {
                ws.Cell(r, 1).Value = a.Timestamp.ToUniversalTime();
                ws.Cell(r, 1).Style.DateFormat.Format = "yyyy-MM-ddTHH:mm:ss.fffZ";

                ws.Cell(r, 2).Value = a.User ?? string.Empty;
                ws.Cell(r, 3).Value = a.Action ?? string.Empty;
                ws.Cell(r, 4).Value = a.Detail ?? string.Empty;
                r++;
            }

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }
    }

}