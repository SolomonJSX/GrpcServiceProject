using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using GrpcServiceProject.Frontend.Client;
using Grpc.Net.Client.Web;
using Grpc.Net.Client;
using GrpcServiceProject;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddSingleton(services =>
{
    var handler = new GrpcWebHandler(new HttpClientHandler());

    var channel = GrpcChannel.ForAddress("https://localhost:7077", new GrpcChannelOptions
    {
        HttpHandler = handler 
    });

    return new StudentService.StudentServiceClient(channel);
});

await builder.Build().RunAsync();
