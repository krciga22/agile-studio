using AgileStudioServer.Core.Command;
using AgileStudioServer.Features.Accounts.Accounts.Commands;
using AgileStudioServer.Features.Auth.Roles;

namespace AgileStudioServer.Features.Auth.RoleGrants.Commands
{
    public class GrantIndividualAccountOwnerRoleCommandHandler : AbstractCommandHandler
    {
        private readonly RoleGrantService _RoleGrantService;

        public GrantIndividualAccountOwnerRoleCommandHandler(RoleGrantService roleGrantService)
        {
            _RoleGrantService = roleGrantService;
        }

        public override Type[] GetCommands()
        {
            return [typeof(CreateIndividualAccountForUserCommand)];
        }

        public override int GetPriority()
        {
            return CommandPriority.Low;
        }

        public override void Handle(ICommand command)
        {
            if(command is CreateIndividualAccountForUserCommand cmd)
            {
                var account = cmd.Result;
                if(account == null){
                    throw new InvalidOperationException("Account must be created before granting role.");
                }

                var roleGrant = new RoleGrantModel(
                    RoleKeys.ACCOUNTS_ACCOUNT_OWNER,
                    RoleSubjectTypes.USER,
                    cmd.UserID.ToString(),
                    Scopes.Scopes.ACCOUNT
                )
                {
                    ScopeID = account.ID.ToString(),
                    CreatedByID = cmd.UserID
                };

                _RoleGrantService.Create(roleGrant);
            }
        }
    }
}
