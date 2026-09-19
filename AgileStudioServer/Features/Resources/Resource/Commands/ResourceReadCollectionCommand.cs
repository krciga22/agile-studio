using AgileStudioServer.Core.Command;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceReadCollectionCommand(string type) : AbstractCommandWithResult<Object>
    {
        public string Type { get; set; } = type;
    }
}
