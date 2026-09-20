
namespace AgileStudioServer.Core.Command
{
    public abstract class AbstractCommandWithResult<TResult> : ICommandWithResult<TResult>
    {
        public TResult? Result
        {
            get {
                return _hasResult ? _result : 
                    throw new Exception("Result has not been set yet.");
            }
        }

        public bool TrySetResult(TResult? result)
        {
            if (_hasResult)
                return false;

            _result = result;
            _hasResult = true;
            return true;
        }

        public bool HasResult { get => _hasResult; }

        protected TResult? _result;

        protected bool _hasResult = false;
    }
}
