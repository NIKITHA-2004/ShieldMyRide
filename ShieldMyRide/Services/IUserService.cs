using ShieldMyRide.DTOs.ProposalDTO;
using ShieldMyRide.DTOs.UsersDTO;

namespace ShieldMyRide.Services.Interfaces
{
    public interface IUserService
    {
        IEnumerable<ProposalDTO> GetUserProposals(string userId);
        CustomerDTO GetUserProfile(string userId);
        IEnumerable<object> GetUserClaims(int userId);
        IEnumerable<object> GetUserQuotes(string userId);
        IEnumerable<object> GetUserPolicies(string userId);
    }
}
