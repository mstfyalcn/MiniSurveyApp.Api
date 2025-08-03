
using MiniSurveyApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Data.Models
{
    public class Survey
    {
        public int SurveyId { get; set; }
        public string Title { get; set; }
        public int CreatorUserId { get; set; } 
        public List<SurveyOption> Options { get; set; }
    }
}
