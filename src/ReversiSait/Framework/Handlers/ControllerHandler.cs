using System.Net;
using System.Reflection;
using System.Web;
using ReversiSait.Framework.Attributes;
using ReversiSait.Framework.Http;
using ReversiSait.Framework.Mvc;

namespace ReversiSait.Framework.Handlers;

public class ControllerHandler : Handler
{
    public record Route(string Method, string Template, Type Controller, MethodInfo Action);

    public List<Route> Routes { get; } = new();

    public ControllerHandler(Assembly assembly)
    {
        foreach (Type type in assembly.GetTypes())
        {
            var controllerAttr = type.GetCustomAttribute<HttpControllerAttribute>();
            if (controllerAttr == null) continue;

            foreach (MethodInfo action in type.GetMethods())
            {
                var methodAttr = action.GetCustomAttribute<HttpMethodAttribute>();
                if (methodAttr == null) continue;

                string template = (controllerAttr.Route + "/" + methodAttr.Route).Trim('/');
                Routes.Add(new Route(methodAttr.Method, template, type, action));
            }
        }
    }

    public override async Task HandleRequest(HttpListenerContext context)
    {
        string path = (context.Request.Url?.AbsolutePath ?? "/").Trim('/');
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        Route? route = Routes.FirstOrDefault(r =>
            r.Method == context.Request.HttpMethod && Router.TryMatch(r.Template, path, values));
        if (route == null)
        {
            await PassNext(context);
            return;
        }

        foreach (string? key in context.Request.QueryString.AllKeys)
            if (key != null) values.TryAdd(key, context.Request.QueryString[key] ?? "");
        if (context.Request.HasEntityBody)
        {
            using var reader = new StreamReader(context.Request.InputStream);
            var form = HttpUtility.ParseQueryString(await reader.ReadToEndAsync());
            foreach (string? key in form.AllKeys)
                if (key != null) values[key] = form[key] ?? "";
        }

        var controller = (Controller)Activator.CreateInstance(route.Controller)!;
        controller.Context = context;
        object?[] args = BindArguments(route.Action.GetParameters(), values);

        ActionResult result;
        try
        {
            result = (ActionResult)route.Action.Invoke(controller, args)!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            throw ex.InnerException;
        }
        await result.ExecuteAsync(context.Response);
    }

    public static object?[] BindArguments(ParameterInfo[] parameters, Dictionary<string, string> values)
    {
        var args = new object?[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            values.TryGetValue(parameters[i].Name!, out string? raw);
            if (parameters[i].ParameterType == typeof(int))
            {
                if (!int.TryParse(raw, out int number))
                    throw new HttpException(400, $"Неверное значение параметра «{parameters[i].Name}».");
                args[i] = number;
            }
            else
            {
                args[i] = raw ?? "";
            }
        }
        return args;
    }
}
