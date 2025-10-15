using System;

namespace Domain
{
    public class Auditory
    {
        public DateTime Timestamp { get; set; }
        public string Usuario { get; set; }
        public string Accion { get; set; }
        public string Detalle { get; set; }

        public override string ToString()
        {
            return $"{Timestamp:O} | {Usuario} | {Accion} | {Detalle}";
        }
    }
}