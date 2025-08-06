using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components
{
    public abstract class AuthenticatedAbstract : ComponentBase
    {
        [Inject]
        AuthenticationStateProvider AuthenticationStateProvider { get; set; }

        protected bool isUserAuthenticated { get; set; }
        protected async Task<bool> IsUserAuthenticated()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            isUserAuthenticated = user.Identity.IsAuthenticated;    

            return user.Identity.IsAuthenticated;

        }

    }   
}
