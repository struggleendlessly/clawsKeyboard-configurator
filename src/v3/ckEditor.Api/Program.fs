open System
open System.IO
open Microsoft.AspNetCore.Builder
open Microsoft.Extensions.Hosting
open Microsoft.Extensions.DependencyInjection
open ckEditor2.Shared.Options
open mapGroups
open Microsoft.AspNetCore.Http
open Microsoft.AspNetCore.Authentication.JwtBearer
open Microsoft.Identity.Web


[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)

    builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"))
            |> ignore

    builder.Services.AddCors(fun options ->
        options.AddDefaultPolicy(fun builder ->
            builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader() |> ignore
        )
    ) |> ignore

    builder.Services.Configure<AzureBlobUserSettings>(
        builder.Configuration.GetSection(AzureBlobUserSettings.Position)
    ) |> ignore

    builder.Services.Configure<AzureBlobKeyboardOS>(
        builder.Configuration.GetSection(AzureBlobKeyboardOS.Position)
    ) |> ignore

    let app = builder.Build()


    app.UseCors() |> ignore
    app.UseRouting() |> ignore

    app.UseAuthentication() |> ignore
    app.UseAuthorization() |> ignore
    //app.UseEndpoints(fun endpoints -> endpoints.MapControllers() |> ignore) |> ignore
    app.MapGet("/", Func<string>(fun () -> "Hello World!")) |> ignore

    app.MapGet("/test", Func<IResult>(fun () ->
        let jsonString = File.ReadAllText("./data/Hid_KeyboardButtons.json")
        Results.Ok(jsonString)
    )) |> ignore

    MapGroups.MapHidDataGroup(app) |> ignore
    MapGroups.MapUserGroup(app) |> ignore

    app.Run()

    0 // Exit code
