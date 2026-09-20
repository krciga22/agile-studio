using AgileStudioServer.Core.Command;

namespace AgileStudioServer.Features.Accounts.Accounts.Commands
{
    public class CreateIndividualAccountForUserCommandHandler : AbstractCommandHandler
    {
        private readonly AccountRepository _AccountRepository;

        public CreateIndividualAccountForUserCommandHandler(AccountRepository accountRepository)
        {
            _AccountRepository = accountRepository;
        }

        public override Type[] GetCommands()
        {
            return [typeof(CreateIndividualAccountForUserCommand)];
        }

        public override void Handle(ICommand command)
        {
            var cmd = (CreateIndividualAccountForUserCommand)command;

            AccountModel account = new(AccountTypes.AccountTypes.INDIVIDUAL)
            {
                CreatedByID = cmd.UserID
            };
            account = _AccountRepository.Create(account);

            cmd.TrySetResult(account);
        }
    }
}
