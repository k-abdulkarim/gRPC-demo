using BlazorApp.GrpcService.Client.Services;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped<IEmployeesClientService, EmployeesClientService>();
builder.Services.AddScoped(services =>
{
    IConfiguration config =
    services.GetRequiredService<IConfiguration>();
    string backEndUrl = config["gRPC:ServicesUrl"]!;
    var httpHandler =
    new GrpcWebHandler(GrpcWebMode.GrpcWebText,
    new HttpClientHandler());
    return GrpcChannel.ForAddress(backEndUrl,
    new GrpcChannelOptions { HttpHandler = httpHandler });
});

await builder.Build().RunAsync();
