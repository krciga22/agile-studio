using AgileStudioServer.Core.Command;

namespace AgileStudioServer.Features.Accounts.Accounts.Commands
{
    public class CreateIndividualAccountForUserCommand(int userId) : 
        AbstractCommandWithResult<AccountModel>
    {
        public int UserID { get; set; } = userId;
    }
}
