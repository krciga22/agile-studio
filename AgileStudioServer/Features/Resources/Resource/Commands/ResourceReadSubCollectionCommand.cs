using AgileStudioServer.Core.Command;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceReadSubCollectionCommand(
        string childType, string parentType, object[] parentId) : AbstractCommandWithResult<Object>
    {
        public string ChildType { get; set; } = childType;

        public string ParentType { get; set; } = parentType;

        public object[] ParentID { get; set; } = parentId;
    }
}
