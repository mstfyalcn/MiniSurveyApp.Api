
using MiniSurveyApp.Data.Models;
using MiniSurveyApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Service.Interfaces


{
    public interface ISurveyService
    {
        Task<Survey> CreateSurveyAsync(int userId, string title, List<string> options);
        Task<bool> VoteAsync(int userId, int surveyId, int optionId);
        Task<List<Survey>> GetSurveysByUserAsync(int userId);
        Task<List<SurveyOption>> GetSurveyResultsAsync(int surveyId);
        Task<List<Survey>> GetAllSurveysAsync();
    }
}
