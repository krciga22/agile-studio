namespace AgileStudioServer.Core.Command
{
    public class CommandDispatcher(IEnumerable<ICommandHandler> commandHandlers)
    {
        private readonly IEnumerable<ICommandHandler> _CommandHandlers = commandHandlers;

        public void Dispatch(ICommand command)
        {
            List<ICommandHandler> handlers = _CommandHandlers.Where(
                    l => l.GetCommands().Contains(command.GetType())).ToList();

            if (handlers.Count == 0) {
                return;
            }

            handlers = handlers.OrderBy(l => l.GetPriority()).ToList();

            handlers.ForEach(handler => {
                if (handler.CanHandle(command)) {
                    handler.Handle(command);
                }
            });

            if (command is ICommandWithResult commandWithResult)
            {
                if (!commandWithResult.HasResult)
                {
                    throw new Exception($"Command of type {command.GetType().Name} was " +
                        "expected to have a result, but no result was set by any handler.");
                }
            }
        }
    }
}
