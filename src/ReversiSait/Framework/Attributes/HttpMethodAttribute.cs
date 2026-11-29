namespace ReversiSait.Framework.Attributes;

[AttributeUsage(AttributeTargets.Method)]
public abstract class HttpMethodAttribute : Attribute
{
    public string Method { get; }
    public string Route { get; }

    protected HttpMethodAttribute(string method, string route)
    {
        Method = method;
        Route = route.Trim().Trim('/');
    }
}

public class GetAttribute : HttpMethodAttribute
{
    public GetAttribute(string route = "") : base("GET", route) { }
}

public class PostAttribute : HttpMethodAttribute
{
    public PostAttribute(string route = "") : base("POST", route) { }
}
