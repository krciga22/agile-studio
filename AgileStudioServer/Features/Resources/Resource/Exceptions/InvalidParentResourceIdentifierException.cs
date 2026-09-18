namespace AgileStudioServer.Features.Resources.Resource.Exceptions
{
    public class InvalidParentResourceIdentifierException(string parentType, object[] id) : 
        Exception($"Invalid identifier ({id}) for parent resource type {parentType}")
    {
    }
}
