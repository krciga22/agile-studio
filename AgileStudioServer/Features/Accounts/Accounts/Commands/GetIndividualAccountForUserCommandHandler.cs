using AgileStudioServer.Core.Command;
using AgileStudioServer.Core.Services.Exceptions;

namespace AgileStudioServer.Features.Accounts.Accounts.Commands
{
    public class GetIndividualAccountForUserCommandHandler : AbstractCommandHandler
    {
        private readonly AccountRepository _AccountRepository;

        public GetIndividualAccountForUserCommandHandler(AccountRepository accountRepository)
        {
            _AccountRepository = accountRepository;
        }

        public override Type[] GetCommands()
        {
            return [typeof(GetIndividualAccountForUserCommand)];
        }

        public override void Handle(ICommand command)
        {
            var cmd = (GetIndividualAccountForUserCommand)command;

            AccountModel? accountModel = _AccountRepository.GetIndividualAccountForUser(cmd.UserID);
            cmd.TrySetResult(accountModel);
        }
    }
}
