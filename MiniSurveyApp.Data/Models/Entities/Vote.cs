using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Data.Models.Entities
{
    public class Vote
    {
        public int VoteId { get; set; }
        public int SurveyId { get; set; }
        public int UserId { get; set; }
        public int OptionId { get; set; }
    }
}
