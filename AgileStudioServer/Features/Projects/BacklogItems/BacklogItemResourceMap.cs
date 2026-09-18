using AgileStudioServer.Core.Resources;
using AgileStudioServer.Features.Auth.Scopes;
using AgileStudioServer.Features.Resources.Resource;

namespace AgileStudioServer.Features.Projects.BacklogItems
{
    public class BacklogItemResourceMap : IResourceMap
    {
        public string GetResourceType()
        {
            return ResourceTypes.BacklogItemsBacklogItem;
        }

        public ResourceAction[] GetResourceActions()
        {
            return [
                ResourceAction.Create,
                ResourceAction.Read,
                ResourceAction.List,
                ResourceAction.Update,
                ResourceAction.Delete
            ];
        }

        public string GetResourcePermissionScope()
        {
            return Scopes.PROJECT_BACKLOG_ITEM;
        }

        public Type GetResourceModelType()
        {
            return typeof(BacklogItemModel);
        }

        public Type GetResourceDtoType()
        {
            return typeof(BacklogItemDto);
        }

        public Type GetResourceDtoCreateType()
        {
            return typeof(BacklogItemPostDto);
        }

        public Type GetResourceDtoUpdateType()
        {
            return typeof(BacklogItemPatchDto);
        }

        public Type GetResourceModelServiceType()
        {
            return typeof(BacklogItemService);
        }

        public Type? GetResourceModelRepositoryType()
        {
            return typeof(BacklogItemRepository);
        }

        public ParentScope GetParentResourceScope(Object model)
        {
            BacklogItemModel backlogItemModel = ((BacklogItemModel)model);
            return new ParentScope(Scopes.PROJECT, backlogItemModel.ProjectID.ToString());
        }

        public bool IsPermissionedResource()
        {
            return true;
        }
    }
}