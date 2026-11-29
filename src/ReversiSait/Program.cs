using ReversiSait.Framework;
using ReversiSait.Framework.Handlers;
using ReversiSait.Framework.Http;

AppSettings.Current = AppSettings.Load();

Handler staticFiles = new StaticFileHandler(Path.Combine(AppContext.BaseDirectory, "static"));
Handler controllers = new ControllerHandler(typeof(Program).Assembly);
Handler notFound = new NotFoundHandler();
staticFiles.Successor = controllers;
controllers.Successor = notFound;

var server = new HttpServer(AppSettings.Current.Prefix, staticFiles);
Console.WriteLine($"Сервер запущен: {AppSettings.Current.Prefix}  (Ctrl+C — остановить)");
await server.RunAsync();
