using AgileStudioServer.Core.Command;

namespace AgileStudioServer.Features.Accounts.Accounts.Commands
{
    public class GetIndividualAccountForUserCommand(int userId) : 
        AbstractCommandWithResult<AccountModel>
    {
        public int UserID { get; set; } = userId;
    }
}
