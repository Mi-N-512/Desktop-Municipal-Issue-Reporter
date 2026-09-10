using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312_POE.Models
{
    public class ReportIssue
    {
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public List<string> AttachedFiles { get; set; } = new List<string>();
        public DateTime DateReported { get; set; } = DateTime.Now;
    }
}
