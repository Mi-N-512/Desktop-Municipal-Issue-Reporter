using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROG7312_POE.Models
{
    public class Feedback
    {
        public string[] Answers { get; set; }
        public string[] ExtraAnswers { get; set; }
        public DateTime DateSubmitted { get; set; } = DateTime.Now;
    }
}
