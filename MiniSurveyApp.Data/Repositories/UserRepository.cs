using System.Threading.Tasks;
using MiniSurveyApp.Data.Interfaces;
using MiniSurveyApp.Data.Models.Entities;
using SqlBatis.DataMapper;

namespace MiniSurveyApp.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ISqlMapper _mapper;
        public UserRepository(ISqlMapper mapper)
        {
            _mapper = mapper;
        }

        public async Task<User> GetByCredentialsAsync(string username, string password)
        {
            
            var user = _mapper.QueryForObject<User>("Users.User_SelectByCredentials",
                                                    new { Username = username, PasswordHash = password });
            return await Task.FromResult(user);
        }

        public async Task<int> CreateUserAsync(User user)
        {
           
            _mapper.Insert("Users.User_Insert", user);
            
            return await Task.FromResult(user.UserId);
        }

        public async Task<bool> HasUserVotedAsync(int userId, int surveyId)
        {
          
            int count = _mapper.QueryForObject<int>("Users.Vote_Exists", new { UserId = userId, SurveyId = surveyId });
            return await Task.FromResult(count > 0);
        }

        public async Task AddVoteAsync(Vote vote)
        {
            _mapper.Insert("Users.Vote_Insert", vote);
            await Task.CompletedTask;
        }
    }
}
