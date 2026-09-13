using AgileStudioServer.Core.Resources;

namespace AgileStudioServer.Features.Resources.Resource.Exceptions
{
    public class ResourceActionNotAllowed : Exception
    {
        public ResourceActionNotAllowed(string type, ResourceAction resourceAction) : base($"Action '{resourceAction}' is now allowed for resource type '{type}'")
        {

        }
    }
}
