using System.Collections.Generic;
using System.Threading.Tasks;
using MiniSurveyApp.Data.Interfaces;
using MiniSurveyApp.Data.Models;
using MiniSurveyApp.Data.Models.Entities;
using SqlBatis.DataMapper;

namespace MiniSurveyApp.Data.Repositories
{
    public class SurveyRepository : ISurveyRepository
    {
        private readonly ISqlMapper _mapper;
        public SurveyRepository(ISqlMapper mapper)
        {
            _mapper = mapper; 
        }

        public async Task<Survey> GetByIdAsync(int surveyId)
        {
            var survey = _mapper.QueryForObject<Survey>("Surveys.Survey_SelectById", surveyId);
            
            if (survey != null)
            {
                var options = _mapper.QueryForList<SurveyOption>("Surveys.Option_SelectBySurvey", new { SurveyId = surveyId });
                survey.Options = new List<SurveyOption>(options);
            }
            return await Task.FromResult(survey);
        }

        public async Task<List<Survey>> GetByUserAsync(int userId)
        {
            var list = _mapper.QueryForList<Survey>("Surveys.Survey_SelectByUser", new { UserId = userId });
            return await Task.FromResult(new List<Survey>(list));
        }

        public async Task<List<Survey>> GetAllAsync()
        {
            var list = _mapper.QueryForList<Survey>("Surveys.Survey_SelectAll", null);
            return await Task.FromResult(new List<Survey>(list));
        }

        public async Task<int> CreateSurveyAsync(Survey survey, List<string> options)
        {
          
            object newIdObj = _mapper.Insert("Surveys.Survey_Insert", survey);
            int newSurveyId;
            if (newIdObj != null && int.TryParse(newIdObj.ToString(), out int idVal))
                newSurveyId = idVal;
            else
              
                newSurveyId = survey.SurveyId;
           
            foreach (var optText in options)
            {
                var opt = new SurveyOption { SurveyId = newSurveyId, OptionText = optText };
                _mapper.Insert("Surveys.Option_Insert", opt);
            }
            return await Task.FromResult(newSurveyId);
        }

        public async Task<List<SurveyOption>> GetOptionsAsync(int surveyId)
        {
            var list = _mapper.QueryForList<SurveyOption>("Surveys.Option_SelectBySurvey", new { SurveyId = surveyId });
            return await Task.FromResult(new List<SurveyOption>(list));
        }

        public async Task<List<SurveyOption>> GetResultsAsync(int surveyId)
        {
            var list = _mapper.QueryForList<SurveyOption>("Surveys.Result_SelectBySurvey", new { SurveyId = surveyId });
            return await Task.FromResult(new List<SurveyOption>(list));
        }
    }
}
