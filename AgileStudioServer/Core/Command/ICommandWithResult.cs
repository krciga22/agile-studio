using AgileStudioServer.Core.Services;

namespace AgileStudioServer.Core.Command
{
    public interface ICommandWithResult : ICommand;

    public interface ICommandWithResult<TResult> : ICommandWithResult
    {   
        TResult Result { get; }

        bool TrySetResult(TResult result);

        bool HasResult { get; }
    }
}
