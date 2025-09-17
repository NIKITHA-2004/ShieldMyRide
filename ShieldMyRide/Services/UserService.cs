//using ShieldMyRide.DTOs.ProposalDTO;
//using ShieldMyRide.DTOs.UsersDTO;
//using ShieldMyRide.Repositary.Interfaces;
//using ShieldMyRide.Services.Interfaces;

//namespace ShieldMyRide.Services
//{
//    public class UserService : IUserService
//    {
//        private readonly IUserRepository _userRepository;

//        public UserService(IUserRepository userRepository)
//        {
//            _userRepository = userRepository;
//        }

//        public IEnumerable<ProposalDTO> GetUserProposals(string userId)
//        {
//            // Fetch proposals of the logged-in user (dummy for now)
//            return new List<ProposalDTO>
//            {
//                new ProposalDTO { ProposalId = 1, UserId = userId, ProposalDetails = "Bike Insurance Proposal" }
//            };
//        }

//        public CustomerDTO GetUserProfile(string userId)
//        {
//            // Dummy mapping, replace with actual repository data
//            return new CustomerDTO
//            {
//                Id = 1,
//                UserName = "Test User",
//                Email = "user@test.com"
//            };
//        }
//    }
//}
