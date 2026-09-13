using AgileStudioServer.Core.Command;

namespace AgileStudioServer.Features.Resources.Resource.Commands
{
    public class ResourceReadCommand(string type, object[] id) : AbstractCommand
    {
        public string Type { get; set; } = type;

        public object[] ID { get; set; } = id;
    }
}
