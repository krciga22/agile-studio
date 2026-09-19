using AgileStudioServer.Core.Command;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Resources;
using AgileStudioServer.Features.Resources.Resource.Exceptions;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceReadCollectionCommandHandler : AbstractCommandHandler
    {
        private readonly IEnumerable<IResourceMap> _ResourceMaps;

        private readonly IEnumerable<Repository> _Repositories;

        public ResourceReadCollectionCommandHandler(
            IEnumerable<IResourceMap> resourceMaps,
            IEnumerable<Repository> repositories)
        {
            _ResourceMaps = resourceMaps;
            _Repositories = repositories;
        }

        public override Type[] GetCommands()
        {
            return [typeof(ResourceReadCollectionCommand)];
        }

        public override void Handle(ICommand command, ICommandResult result)
        {
            ResourceReadCollectionCommand cmd = (ResourceReadCollectionCommand)command;
            IResourceMap resourceMap = ResourceUtil.GetResourceMap(_ResourceMaps, cmd.Type);

            ResourceAction resourceAction = ResourceAction.List;
            if (!resourceMap.GetResourceActions().Contains(resourceAction)){
                throw new ResourceActionNotAllowed(cmd.Type, resourceAction);
            }

            // query child repository with parent type and identifier
            Repository repository = ResourceUtil.GetModelRepository(
                _Repositories, resourceMap);

            var getCollectionMethod = repository.GetType().GetMethod("GetCollection") ??
                throw new NotImplementedException(
                    $"Method \"GetCollection\" is not yet implemented for repository " +
                    $"\"{nameof(repository)}\"."
                );

            object? collection = getCollectionMethod.Invoke(repository, []) ??
                throw new Exception("No value returned after getting collection.");

            result.SetValue(collection);
        }
    }
}
