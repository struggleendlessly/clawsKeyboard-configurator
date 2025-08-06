
using ckEditor2.Shared;
using ckEditor2.Shared.v2;

using ckEditorV3.Web;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

//builder.Services.AddMsalAuthentication(options =>
//{
//    builder.Configuration.Bind("AzureAd", options.ProviderOptions.Authentication);
//});
var baseAddress = builder.Configuration["ApiBaseUrl"];

builder.Services.AddScoped<GraphAPIAuthorizationMessageHandler>();

//builder.Services.AddHttpClient("ckEditor2.ServerAPI.oauth", client => client.BaseAddress = new Uri(baseAddress))
//    .AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();

builder.Services.AddHttpClient("ckEditor2.ServerAPI.Anonymous", client => client.BaseAddress = new Uri(baseAddress));

builder.Services.AddHttpClient("GraphAPI", client => client.BaseAddress = new Uri("https://graph.microsoft.com"))
    .AddHttpMessageHandler<GraphAPIAuthorizationMessageHandler>();

// Supply HttpClient instances that include access tokens when making requests to the server project
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("ckEditor2.ServerAPI"));

builder.Services.AddMsalAuthentication(options =>
{
    builder.Configuration.Bind("AzureAd", options.ProviderOptions.Authentication);
    options.ProviderOptions.DefaultAccessTokenScopes.Add("https://clawsKeyboard.onmicrosoft.com/5e6fe3b4-6a8e-45d4-8150-40fe8ead7e0e/access_as_user");
    //options.ProviderOptions.DefaultAccessTokenScopes.Add("openid");
    //options.ProviderOptions.DefaultAccessTokenScopes.Add("offline_access");
    //options.ProviderOptions.DefaultAccessTokenScopes.Add("User.Read");
    //options.ProviderOptions.DefaultAccessTokenScopes.Add("Mail.Read");
});

builder.Services.AddHttpClient("ckEditor2.ServerAPI.oauth", client =>
    client.BaseAddress = new Uri(baseAddress))
    .AddHttpMessageHandler(sp =>
        sp.GetRequiredService<AuthorizationMessageHandler>()
            .ConfigureHandler(
                authorizedUrls: new[] { baseAddress },
                scopes: new[] { "https://clawsKeyboard.onmicrosoft.com/5e6fe3b4-6a8e-45d4-8150-40fe8ead7e0e/access_as_user" }
            ));

builder.Services.AddSingleton<StateContainer>();
builder.Services.AddSingleton<StateContainerComponentsRefs>();

builder.Services.AddScoped(x => new ApiClient(
    x.GetRequiredService<StateContainer>(),
    x.GetRequiredService<IHttpClientFactory>()));

builder.Services.AddScoped(x => new StaticProperties(
    x.GetRequiredService<StateContainer>()));

await builder.Build().RunAsync();
