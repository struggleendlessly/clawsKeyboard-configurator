using Microsoft.Identity.Web;

namespace ckEditor2.Server.Enpoints
{
    public static class MapGroups
    {
        public static void MapHidDataGroup(this WebApplication app)
        {
            app.MapGroup("/api/hid")
                .MapHidEndpoints()
                .WithTags("Public").AllowAnonymous();//.RequireAuthorization().RequireScope("access_as_user");

            app.MapGroup("/api/user")
                .MapUserEndpoints()
                .WithTags("Public").RequireAuthorization().RequireScope("access_as_user");

            // create an endpoint for minimal api with requirescope and RequiredScopesConfigurationKey on c# 9

        }
    }
}
