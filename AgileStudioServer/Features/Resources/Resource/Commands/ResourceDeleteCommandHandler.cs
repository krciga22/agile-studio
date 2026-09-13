using AgileStudioServer.Core.Command;
using AgileStudioServer.Core.Events;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Resources;
using AgileStudioServer.Features.Resources.Resource.Events;
using AgileStudioServer.Features.Resources.Resource.Exceptions;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceDeleteCommandHandler : AbstractCommandHandler
    {
        private readonly EventDispatcher _EventDispatcher;

        private readonly IEnumerable<IResourceMap> _ResourceMaps;

        private readonly IEnumerable<Repository> _Repositories;

        public ResourceDeleteCommandHandler(
            EventDispatcher eventDispatcher,
            IEnumerable<IResourceMap> resourceMaps,
            IEnumerable<Repository> repositories)
        {
            _EventDispatcher = eventDispatcher;
            _ResourceMaps = resourceMaps;
            _Repositories = repositories;
        }

        public override Type[] GetCommands()
        {
            return [typeof(ResourceDeleteCommand)];
        }

        public override void Handle(ICommand command, ICommandResult result)
        {
            ResourceDeleteCommand cmd = (ResourceDeleteCommand)command;
            IResourceMap resourceMap = ResourceUtil.GetResourceMap(_ResourceMaps, cmd.Type);

            ResourceAction resourceAction = ResourceAction.Delete;
            if (!resourceMap.GetResourceActions().Contains(resourceAction)) {
                throw new ResourceActionNotAllowed(cmd.Type, resourceAction);
            }

            Type? repositoryType = resourceMap.GetResourceModelRepositoryType();
            if(repositoryType != null)
            {
                Repository repository = ResourceUtil.GetModelRepository(_Repositories, resourceMap);

                var deleteMethod = repository.GetType().GetMethod("Delete") ??
                    throw new NotImplementedException(
                        $"Method \"Delete\" is not yet implemented for repository " +
                        $"\"{nameof(repository)}\"."
                    );

                deleteMethod.Invoke(repository, [cmd.Model]);

                // todo implement result status

                _EventDispatcher.Dispatch(new ResourceDeletedEvent(
                    cmd.Type, cmd.Model));
            }
            else
            {
                throw new NotImplementedException("The resourceMap for " +
                    $"resource type {cmd.Type} did not specify a resource model respository type.");
            }
        }
    }
}
