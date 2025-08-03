using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MiniSurveyApp.Data.Interfaces;
using MiniSurveyApp.Data.Models;
using MiniSurveyApp.Data.Models.Entities;
using MiniSurveyApp.Service.Interfaces;

namespace MiniSurveyApp.Service.Services
{
    public class SurveyService : ISurveyService
    {
        private readonly ISurveyRepository _surveyRepo;
        private readonly IUserRepository _userRepo;

        public SurveyService(ISurveyRepository surveyRepo, IUserRepository userRepo)
        {
            _surveyRepo = surveyRepo;
            _userRepo = userRepo;
        }

        public async Task<Survey> CreateSurveyAsync(int userId, string title, List<string> options)
        {
             
            var survey = new Survey { Title = title, CreatorUserId = userId };
             
            int newId = await _surveyRepo.CreateSurveyAsync(survey, options);
             
            var createdSurvey = await _surveyRepo.GetByIdAsync(newId);
            return createdSurvey;
        }

        public async Task<bool> VoteAsync(int userId, int surveyId, int optionId)
        { 
            bool alreadyVoted = await _userRepo.HasUserVotedAsync(userId, surveyId);
            if (alreadyVoted)
            {
                return false;  
            }
            
            var vote = new Vote { UserId = userId, SurveyId = surveyId, OptionId = optionId };
            await _userRepo.AddVoteAsync(vote);
            return true;
        }

        public async Task<List<Survey>> GetSurveysByUserAsync(int userId)
        {
            return await _surveyRepo.GetByUserAsync(userId);
        }

        public async Task<List<SurveyOption>> GetSurveyResultsAsync(int surveyId)
        {
            return await _surveyRepo.GetResultsAsync(surveyId);
        }

        public async Task<List<Survey>> GetAllSurveysAsync()
        {
            return await _surveyRepo.GetAllAsync();
        }
    }
}
