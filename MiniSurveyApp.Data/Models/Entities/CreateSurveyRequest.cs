using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Data.Models.Entities
{
    public class CreateSurveyRequest
    {
        public string Title { get; set; }
        public List<string> Options { get; set; }
    }
}
