
using MiniSurveyApp.Data.Models;
using MiniSurveyApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Data.Interfaces

{
    public interface ISurveyRepository
    {
        Task<Survey> GetByIdAsync(int surveyId);
        Task<List<Survey>> GetByUserAsync(int userId);
        Task<List<Survey>> GetAllAsync();
        Task<int> CreateSurveyAsync(Survey survey, List<string> options);
        Task<List<SurveyOption>> GetOptionsAsync(int surveyId);
        Task<List<SurveyOption>> GetResultsAsync(int surveyId);
    }
}
