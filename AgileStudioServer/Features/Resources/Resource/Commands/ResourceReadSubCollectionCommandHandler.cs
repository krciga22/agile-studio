using AgileStudioServer.Core.Command;
using AgileStudioServer.Core.Hydrator;
using AgileStudioServer.Core.Pagination;
using AgileStudioServer.Core.Repositories;
using AgileStudioServer.Core.Resources;
using AgileStudioServer.Core.Services;
using AgileStudioServer.Features.Resources.Resource.Exceptions;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceReadSubCollectionCommandHandler : AbstractCommandHandler
    {
        private readonly IEnumerable<IResourceMap> _ResourceMaps;

        private readonly IEnumerable<Repository> _Repositories;

        private readonly Hydrator _Hydrator;

        private readonly ServiceContext _ServiceContext;

        public ResourceReadSubCollectionCommandHandler(
            IEnumerable<IResourceMap> resourceMaps,
            IEnumerable<Repository> repositories,
            Hydrator hydrator,
            ServiceContext serviceContext)
        {
            _ResourceMaps = resourceMaps;
            _Repositories = repositories;
            _Hydrator = hydrator;
            _ServiceContext = serviceContext;
        }

        public override Type[] GetCommands()
        {
            return [typeof(ResourceReadSubCollectionCommand)];
        }

        public override void Handle(ICommand command, ICommandResult result)
        {
            ResourceReadSubCollectionCommand cmd = (ResourceReadSubCollectionCommand)command;
            IResourceMap childTypeResourceMap = ResourceUtil.GetResourceMap(_ResourceMaps, cmd.ChildType);

            ResourceAction resourceAction = ResourceAction.List;
            if (!childTypeResourceMap.GetResourceActions().Contains(resourceAction)){
                throw new ResourceActionNotAllowed(cmd.ChildType, resourceAction);
            }

            // query child repository with parent type and identifier
            Repository childRepository = ResourceUtil.GetModelRepository(
                _Repositories, childTypeResourceMap);

            var getSubCollectionMethod = childRepository.GetType().GetMethod("GetSubCollection") ??
                throw new NotImplementedException(
                    $"Method \"GetSubCollection\" is not yet implemented for repository " +
                    $"\"{nameof(childRepository)}\"."
                );

            object? subCollection = getSubCollectionMethod.Invoke(childRepository, [cmd.ParentType, cmd.ParentID]) ??
                throw new Exception("No value returned after getting sub collection.");

            result.SetValue(subCollection);
        }

        private PaginationResults<object> ToGenericPaginatedResults(
            Object result, IResourceMap resourceMap)
        {
            var resultType = result.GetType();
            var itemsProp = resultType.GetProperty("Items");
            var totalProp = resultType.GetProperty("Total");
            var pageProp = resultType.GetProperty("Page");
            var itemsPerPageProp = resultType.GetProperty("ItemsPerPage");

            var items = itemsProp == null ? [] :
                ((IEnumerable<object>)itemsProp.GetValue(result)!).Cast<object>().ToList();

            int total = totalProp == null ? 0 :
                (int)totalProp.GetValue(result)!;

            int page = pageProp == null ? 0 :
                (int)pageProp.GetValue(result)!;

            int itemsPerPage = itemsPerPageProp == null ?
                Constants.ItemsPerPage : (int)itemsPerPageProp.GetValue(result)!;

            var paginationResults = new PaginationResults<object>(items, total, page, itemsPerPage);

            paginationResults.Items = _Hydrator.HydrateList(
                paginationResults.Items,
                resourceMap.GetResourceDtoType(),
                _ServiceContext.HydratorDepth);

            return paginationResults;
        }
    }
}
