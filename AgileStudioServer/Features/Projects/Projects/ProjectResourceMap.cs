using AgileStudioServer.Core.Resources;
using AgileStudioServer.Features.Auth.Scopes;
using AgileStudioServer.Features.Resources.Resource;

namespace AgileStudioServer.Features.Projects.Projects
{
    public class ProjectResourceMap : IResourceMap
    {
        public string GetResourceType()
        {
            return ResourceTypes.ProjectsProject;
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
            return Scopes.PROJECT;
        }

        public Type GetResourceModelType()
        {
            return typeof(ProjectModel);
        }

        public Type GetResourceDtoType()
        {
            return typeof(ProjectDto);
        }

        public Type GetResourceDtoCreateType()
        {
            return typeof(ProjectPostDto);
        }

        public Type GetResourceDtoUpdateType()
        {
            return typeof(ProjectPatchDto);
        }

        public Type GetResourceModelServiceType()
        {
            return typeof(ProjectService);
        }

        public Type? GetResourceModelRepositoryType()
        {
            return typeof(ProjectRepository);
        }

        public ParentScope GetParentResourceScope(Object model)
        {
            ProjectModel projectModel = ((ProjectModel)model);
            return new ParentScope(Scopes.ACCOUNT, projectModel.AccountID.ToString());
        }

        public bool IsPermissionedResource()
        {
            return true;
        }
    }
}
