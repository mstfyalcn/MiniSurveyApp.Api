using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Data.Models.Entities
{
    public class SurveyOption
    {
        public int OptionId { get; set; }
        public int SurveyId { get; set; }
        public string OptionText { get; set; }
        public int VoteCount { get; set; }
    }
}
