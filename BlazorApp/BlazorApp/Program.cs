using BlazorApp.Components;
using BlazorApp.GrpcService.Client.Services;
using Grpc.Net.Client;
using Grpc.Net.Client.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();


builder.Services.AddScoped<IEmployeesClientService, EmployeesClientService>();
builder.Services.AddGrpc();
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
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseGrpcWeb();
app.MapGrpcService<EmployeesClientService>().EnableGrpcWeb();


app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorApp.Client._Imports).Assembly);

app.Run();
