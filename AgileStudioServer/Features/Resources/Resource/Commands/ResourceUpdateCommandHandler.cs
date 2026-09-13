using AgileStudioServer.Core.Command;
using AgileStudioServer.Core.Events;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Resources;
using AgileStudioServer.Features.Resources.Resource.Events;
using AgileStudioServer.Features.Resources.Resource.Exceptions;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceUpdateCommandHandler : AbstractCommandHandler
    {
        private readonly EventDispatcher _EventDispatcher;

        private readonly IEnumerable<IResourceMap> _ResourceMaps;

        private readonly IEnumerable<Repository> _Repositories;

        public ResourceUpdateCommandHandler(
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
            return [typeof(ResourceUpdateCommand)];
        }

        public override void Handle(ICommand command, ICommandResult result)
        {
            ResourceUpdateCommand cmd = (ResourceUpdateCommand)command;
            IResourceMap resourceMap = ResourceUtil.GetResourceMap(_ResourceMaps, cmd.Type);

            ResourceAction resourceAction = ResourceAction.Update;
            if (!resourceMap.GetResourceActions().Contains(resourceAction)) {
                throw new ResourceActionNotAllowed(cmd.Type, resourceAction);
            }

            Type? repositoryType = resourceMap.GetResourceModelRepositoryType();
            if(repositoryType != null)
            {
                Repository repository = ResourceUtil.GetModelRepository(_Repositories, resourceMap);

                var updateMethod = repository.GetType().GetMethod("Update") ??
                    throw new NotImplementedException(
                        $"Method \"Update\" is not yet implemented for repository " +
                        $"\"{nameof(repository)}\"."
                    );

                object? updatedModel = updateMethod.Invoke(repository, [cmd.Model]) ??
                    throw new Exception("No value returned after updating a resource.");

                result.SetValue(updatedModel);

                _EventDispatcher.Dispatch(new ResourceUpdatedEvent(
                    cmd.Type, updatedModel));
            }
            else
            {
                throw new NotImplementedException("The resourceMap for " +
                    $"resource type {cmd.Type} did not specify a resource model respository type.");
            }
        }
    }
}
