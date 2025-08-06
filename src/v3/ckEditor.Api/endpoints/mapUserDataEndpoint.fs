module mapUserDataEndpoint

open System
open System.IO
open System.Security.Claims
open System.Threading.Tasks

open Microsoft.AspNetCore.Http
open Microsoft.AspNetCore.Builder
open Microsoft.Extensions.Options
open Microsoft.AspNetCore.Routing

open ckEditor2.Shared.Logic
open ckEditor2.Shared.Options

type UserModel() =

    static member getUserId (httpContext: HttpContext) : string =
        let defaultRes = Guid.Empty.ToString()
        match httpContext.User.Identity with
        | :? ClaimsIdentity as identity ->
            let claims = identity.Claims |> Seq.toList
            claims
            |> List.tryFind (fun x -> x.Type = ClaimTypes.NameIdentifier)
            |> Option.map (fun claim -> claim.Value)
            |> Option.defaultValue defaultRes
        | _ -> defaultRes

    static member saveToBlob (blob: AzureBlob) tFileName : Task<string> =
        task {
                let! defaultSettings = File.ReadAllTextAsync("./data/User_settings.json")
                let! a =  blob.WriteBlob(tFileName, defaultSettings)
                return defaultSettings
            }

    static member get (request: HttpRequest) (optionsUserSettings: IOptions<AzureBlobUserSettings>) : Task<IResult> =
        task {
            let blob = AzureBlob(optionsUserSettings.Value)
            let userId = UserModel.getUserId(request.HttpContext)
            let tFileName = $"{userId}/{optionsUserSettings.Value.BlobNameUserSettings}"

            let! temp = blob.ReadBlob(tFileName)
            let! a =  temp 
                          |> Option.ofObj 
                          |> Option.map Task.FromResult 
                          |> Option.defaultWith (fun () -> UserModel.saveToBlob blob tFileName )

            return Results.Ok(a)
        }

type RouteGroupBuilderExtensions() =
    static member MapUserEndpoints(group: RouteGroupBuilder) =
        group.MapGet("/",
            Func<HttpContext, Task<IResult>>(fun ctx ->
                task {
                    let options =
                        ctx.RequestServices.GetService(typeof<IOptions<AzureBlobUserSettings>>)
                        :?> IOptions<AzureBlobUserSettings>

                    return! UserModel.get ctx.Request options
                }
            )
        )|> ignore

        group