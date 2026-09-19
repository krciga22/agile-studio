using AgileStudioServer.Core.Command;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceUpdateCommand(string type, object model) : AbstractCommandWithResult<Object>
    {
        public string Type { get; set; } = type;

        public object Model { get; set; } = model;
    }
}
