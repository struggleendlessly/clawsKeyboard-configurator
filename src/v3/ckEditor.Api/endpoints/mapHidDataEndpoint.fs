module mapHidDataEndpoint

open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Http
open System.Collections.Generic
open System.IO
open System.Threading.Tasks
open Microsoft.Extensions.Options
open ckEditor2.Shared.Options
open ckEditor2.Shared.Logic
open Microsoft.AspNetCore.Routing
open System

type HidModel() =
    static let firmwareFiles = [ ".bin"; ".hash.txt"; ".version.txt" ]

    static member GetHidData(request: HttpRequest) =
        task {
            let! jsonString = File.ReadAllTextAsync("./data/Hid_KeyboardButtons.json")
            return Results.Json(jsonString)
        }

    static member GetLanguages(request: HttpRequest) =
        task {
            let! jsonString = File.ReadAllTextAsync("./data/Languages.json")
            return Results.Ok(jsonString)
            }

    static member GetGeneralSettingsTypes(request: HttpRequest) =
        task {
            let! jsonString = File.ReadAllTextAsync("./data/GeneralSettings_types.json")
            return Results.Ok(jsonString)
            }

    static member GetMacrosTypes(request: HttpRequest) =
        task {
            let! jsonString = File.ReadAllTextAsync("./data/Macros_types.json")
            return Results.Ok(jsonString)
            }

    static member GetLinking(request: HttpRequest) =
        task {
            let! jsonString = File.ReadAllTextAsync("./data/Linking.json")
            return Results.Ok(jsonString)
            }

    static member GetExample(request: HttpRequest) =
        task {
            let! jsonString = File.ReadAllTextAsync("./data/User_settings_exmple.json")
            return Results.Ok(jsonString)
        }

    static member KeyboardOSAsync(optionsKeyboardOS: IOptions<AzureBlobKeyboardOS>) =
        task {
            let res = Dictionary<string, byte[]>()
            let blob = AzureBlob(optionsKeyboardOS.Value)

            for item in firmwareFiles do
                let tFileName = $"latest/keyboardOS/{optionsKeyboardOS.Value.BlobNameKeyboardOs}{item}"
                let! t = blob.ReadBlobBytes(tFileName)
                res.Add(tFileName, t)

            return Results.Ok(res)
        }

    static member KeyboardOSLoaderAsync(optionsKeyboardOS: IOptions<AzureBlobKeyboardOS>) =
        task {
            let res = Dictionary<string, byte[]>()
            let blob = AzureBlob(optionsKeyboardOS.Value)

            for item in firmwareFiles do
                let tFileName = $"latest/loader/{optionsKeyboardOS.Value.BlobNameKeyboardOsLoader}{item}"
                let! t = blob.ReadBlobBytes(tFileName)

                res.Add(tFileName, t)

            return Results.Ok(res)
        }

type RouteGroupBuilderExtensions() =
    static member MapHidEndpoints(group: RouteGroupBuilder) =
        group.MapGet("/keyboardOs",
            Func<HttpContext, Task<IResult>>(fun ctx ->
                task {
                    let options =
                        ctx.RequestServices.GetService(typeof<IOptions<AzureBlobKeyboardOS>>)
                        :?> IOptions<AzureBlobKeyboardOS> // Cast the object to IOptions<AzureBlobKeyboardOS>

                    return! HidModel.KeyboardOSAsync(options) // Use return! to execute the async operation
                }
            )
        )|> ignore

        group.MapGet("/keyboardOs/loader",
            Func<HttpContext, Task<IResult>>(fun ctx ->
                task {
                    let options =
                        ctx.RequestServices.GetService(typeof<IOptions<AzureBlobKeyboardOS>>)
                        :?> IOptions<AzureBlobKeyboardOS> // Cast the object to the correct type

                    return! HidModel.KeyboardOSLoaderAsync(options) // Use return! to handle async logic
                }
            ))|> ignore

        group.MapGet("/example", Func<HttpRequest, Task<IResult>>(fun ctx  -> HidModel.GetExample(ctx))) |> ignore
        group.MapGet("/keyboard", Func<HttpRequest, Task<IResult>>(fun ctx ->HidModel.GetHidData(ctx))) |> ignore
        group.MapGet("/linking", Func<HttpRequest, Task<IResult>>(fun ctx -> HidModel.GetLinking(ctx))) |> ignore
        group.MapGet("/languages", Func<HttpRequest, Task<IResult>>(fun ctx  -> HidModel.GetLanguages(ctx))) |> ignore
        group.MapGet("/macrosTypes", Func<HttpRequest, Task<IResult>>(fun ctx -> HidModel.GetMacrosTypes(ctx))) |> ignore
        group.MapGet("/generalSettingsTypes", Func<HttpRequest, Task<IResult>>(fun ctx -> HidModel.GetGeneralSettingsTypes(ctx))) |> ignore

        group

