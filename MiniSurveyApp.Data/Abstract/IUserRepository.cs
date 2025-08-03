
using MiniSurveyApp.Data.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniSurveyApp.Data.Interfaces

{
    public interface IUserRepository
    {
        Task<User> GetByCredentialsAsync(string username, string password);
        Task<int> CreateUserAsync(User user);
        Task<bool> HasUserVotedAsync(int userId, int surveyId);
        Task AddVoteAsync(Vote vote);
    }
}
