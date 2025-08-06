module mapGroups

open Microsoft.Identity.Web
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Http

open mapHidDataEndpoint
open mapUserDataEndpoint


type MapGroups() =
    static member MapHidDataGroup(app: WebApplication) =
        let group = app.MapGroup("/api/hid")
        RouteGroupBuilderExtensions.MapHidEndpoints(group) |> ignore
        group.
            WithTags("Public").
            AllowAnonymous() 
            |> ignore


    static member MapUserGroup(app: WebApplication) =
        let group = app.MapGroup("/api/user")
        RouteGroupBuilderExtensions.MapUserEndpoints(group) |> ignore
        group.
            WithTags("Private").
            RequireAuthorization().
            RequireScope("access_as_user")
            |> ignore