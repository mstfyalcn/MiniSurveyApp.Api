using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Data.Models.Entities
{
    public class VoteRequest
    {
        public int SurveyId { get; set; }
        public int OptionId { get; set; }
    }
}
