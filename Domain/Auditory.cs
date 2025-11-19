using System;

namespace Domain
{
    public class Auditory
    {
        public DateTime Timestamp { get; set; }
        public string User { get; set; }
        public string Action { get; set; }
        public string Detail { get; set; }
        
        public int Id  { get; set; }
        public override string ToString() 
        {
            return $"{Timestamp:O} | {User} | {Action} | {Detail}";
        }
    }
}