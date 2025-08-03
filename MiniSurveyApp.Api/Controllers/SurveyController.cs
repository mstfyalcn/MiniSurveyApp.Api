using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSurveyApp.Data.Interfaces;
using MiniSurveyApp.Data.Models;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using MiniSurveyApp.Service.Interfaces;
using MiniSurveyApp.Data.Models.Entities;

namespace MiniSurveyApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class SurveyController : ControllerBase
    {
        private readonly ISurveyService _surveyService;
        public SurveyController(ISurveyService surveyService)
        {
            _surveyService = surveyService;
        }
         
        [HttpPost("create")]
        public async Task<IActionResult> CreateSurvey([FromBody] CreateSurveyRequest request)
        { 
            int userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            if (userId == 0) return Unauthorized();
            
            Survey created = await _surveyService.CreateSurveyAsync(userId, request.Title, request.Options);
            return Ok(created);
        }
         
        [HttpGet("my")]
        public async Task<IActionResult> GetMySurveys()
        {
            int userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            var surveys = await _surveyService.GetSurveysByUserAsync(userId);
            return Ok(surveys);
        }
         
        [HttpGet("all")]
        [AllowAnonymous]   
        public async Task<IActionResult> GetAllSurveys()
        {
            var surveys = await _surveyService.GetAllSurveysAsync();
            return Ok(surveys);
        }
         
        [HttpPost("vote")]
        public async Task<IActionResult> Vote([FromBody] VoteRequest request)
        {
            int userId = int.Parse(User.FindFirst("UserId")?.Value ?? "0");
            bool success = await _surveyService.VoteAsync(userId, request.SurveyId, request.OptionId);
            if (!success)
            {
                return BadRequest("User has already voted or vote failed");
            }
            return Ok("Vote recorded");
        }
         
        [HttpGet("{surveyId}/results")]
        public async Task<IActionResult> Results(int surveyId)
        {
            var results = await _surveyService.GetSurveyResultsAsync(surveyId);
            return Ok(results);
        }
    }  
}
