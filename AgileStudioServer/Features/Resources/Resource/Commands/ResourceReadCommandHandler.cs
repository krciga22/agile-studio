using AgileStudioServer.Core.Command;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Resources;
using AgileStudioServer.Features.Resources.Resource.Exceptions;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceReadCommandHandler : AbstractCommandHandler
    {
        private readonly IEnumerable<IResourceMap> _ResourceMaps;

        private readonly IEnumerable<Repository> _Repositories;

        public ResourceReadCommandHandler(
            IEnumerable<IResourceMap> resourceMaps,
            IEnumerable<Repository> repositories)
        {
            _ResourceMaps = resourceMaps;
            _Repositories = repositories;
        }

        public override Type[] GetCommands()
        {
            return [typeof(ResourceReadCommand)];
        }

        public override void Handle(ICommand command, ICommandResult result)
        {
            ResourceReadCommand cmd = (ResourceReadCommand)command;
            IResourceMap resourceMap = ResourceUtil.GetResourceMap(_ResourceMaps, cmd.Type);

            ResourceAction resourceAction = ResourceAction.Read;
            if (!resourceMap.GetResourceActions().Contains(resourceAction)){
                throw new ResourceActionNotAllowed(cmd.Type, resourceAction);
            }

            Type? repositoryType = resourceMap.GetResourceModelRepositoryType();
            if(repositoryType != null)
            {
                Repository repository = ResourceUtil.GetModelRepository(_Repositories, resourceMap);

                var toIdentifierMethod = repository.GetType().GetMethod("ToIdentifier") ??
                    throw new NotImplementedException(
                        $"Method \"ToIdentifier\" is not yet implemented for repository " +
                        $"\"{nameof(repository)}\"."
                    );

                var identifier = toIdentifierMethod.Invoke(repository, [cmd.ID]) ??
                    throw new Exception("No value returned after getting identifier.");

                var getMethod = repository.GetType().GetMethod("Get") ??
                    throw new NotImplementedException(
                        $"Method \"Get\" is not yet implemented for repository " +
                        $"\"{nameof(repository)}\"."
                    );

                object? model = getMethod.Invoke(repository, [identifier]) ??
                    throw new Exception("No value returned after getting a resource.");

                result.SetValue(model);
            }
            else
            {
                throw new NotImplementedException("The resourceMap for " +
                    $"resource type {cmd.Type} did not specify a resource model respository type.");
            }
        }
    }
}
