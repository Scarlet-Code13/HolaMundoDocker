var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", HelloWorldService.GetMessage);

app.Run();

public static class HelloWorldService
{
    public static string GetMessage()
    {
        return "Hello World!";
    }
}