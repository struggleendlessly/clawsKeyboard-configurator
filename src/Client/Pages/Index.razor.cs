using ckEditor2.Shared;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

using System.Net.Http;

namespace ckEditor2.Client.Pages
{
    public partial class Index : IDisposable
    {
        [Inject]
        ApiClient apiClient { get; set; }

        [Inject]
        StateContainer State { get; set; }

        [Inject]
        StateContainerComponentsRefs stateComponentsRefs { get; set; }

        [Inject]
        AuthenticationStateProvider AuthenticationStateProvider { get; set; }

        private Dictionary<string, string> activeMenus = new Dictionary<string, string>();

        private async Task BeginLogout(MouseEventArgs args)
        {
            await SignOutManager.SetSignOutState();
            Navigation.NavigateTo("authentication/logout");
        }

        public Index()
        {
            activeMenus.Add(StaticValues.isActiveSetKeys, "");
            activeMenus.Add(StaticValues.isActiveGeneralSettings, "");
            activeMenus.Add(StaticValues.isActiveLayers, "");
            activeMenus.Add(StaticValues.isActiveMacros, "");
            activeMenus.Add(StaticValues.isActiveDownloads, "");
            activeMenus.Add(StaticValues.isActiveMultiplyPress, "");
            activeMenus.Add(StaticValues.isActiveComboPress, "");
        }

        protected override async Task OnInitializedAsync()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            await apiClient.GetPublicApi();
            apiClient.SelectButtons();


            if (user.Identity.IsAuthenticated)
            {
                await apiClient.GetPrivateApi();
            }
            else
            {
                await apiClient.PublicUserSettingsExample();
            }

            State.OnChange += StateHasChanged;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {


            if (firstRender)
            {
                //objRef = DotNetObjectReference.Create(this); onLoadJsNavScroller
                await JS.InvokeVoidAsync(JSInvokeMethodList.onLoad);
            }
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void clickLayers()
        {
            CalculateActiveMenu(StaticValues.isActiveLayers);

            State.DisplayLayersList = StaticValues.displayInline;

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            State.DisplaySetKeys = StaticValues.displayNone;
            State.DisplayMacros = StaticValues.displayNone;
            State.DisplayGeneralSettings = StaticValues.displayNone;
            State.DisplayDownloads = StaticValues.displayNone;
            State.DisplayComboPressKeys = StaticValues.displayNone;
            State.DisplayMultiplyPressKeys = StaticValues.displayNone;
        }

        public void clickGeneralSettings()
        {
            CalculateActiveMenu(StaticValues.isActiveGeneralSettings);

            State.DisplayGeneralSettings = StaticValues.displayInline;

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            State.DisplayLayersList = StaticValues.displayNone;
            State.DisplaySetKeys = StaticValues.displayNone;
            State.DisplayMacros = StaticValues.displayNone;
            State.DisplayDownloads = StaticValues.displayNone;
            State.DisplayComboPressKeys = StaticValues.displayNone;
            State.DisplayMultiplyPressKeys = StaticValues.displayNone;
        }

        public void clickMacros()
        {
            CalculateActiveMenu(StaticValues.isActiveMacros);

            State.DisplayMacros = StaticValues.displayInline;

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            State.DisplayLayersList = StaticValues.displayNone;
            State.DisplaySetKeys = StaticValues.displayNone;
            State.DisplayGeneralSettings = StaticValues.displayNone;
            State.DisplayDownloads = StaticValues.displayNone;
            State.DisplayComboPressKeys = StaticValues.displayNone;
            State.DisplayMultiplyPressKeys = StaticValues.displayNone;
        }
        public void clickSetKeys()
        {
            CalculateActiveMenu(StaticValues.isActiveSetKeys);

            if (!State.IsSetValueKeyForCombo)
            {
                State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
                State.DisplayMultiplyPressKeys = StaticValues.displayNone;
            }

            State.DisplayLayersList = StaticValues.displayInline;
            State.DisplaySetKeys = StaticValues.displayInline;

            State.DisplayMacros = StaticValues.displayNone;
            State.DisplayGeneralSettings = StaticValues.displayNone;
            State.DisplayDownloads = StaticValues.displayNone;
        }

        public void clickDownloads()
        {
            CalculateActiveMenu(StaticValues.isActiveDownloads);

            State.DisplayDownloads = StaticValues.displayInline;

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            State.DisplayLayersList = StaticValues.displayNone;
            State.DisplaySetKeys = StaticValues.displayNone;
            State.DisplayMacros = StaticValues.displayNone;
            State.DisplayGeneralSettings = StaticValues.displayNone;
            State.DisplayComboPressKeys = StaticValues.displayNone;
            State.DisplayMultiplyPressKeys = StaticValues.displayNone;
        }

        private void CalculateActiveMenu(string val)
        {
            foreach (var item in activeMenus)
            {
                activeMenus[item.Key] = StaticValues.displayNone;
            }

            activeMenus[val] = StaticValues.displayActive;
        }
        private void clickComboPress()
        {
            CalculateActiveMenu(StaticValues.isActiveComboPress);

            State.DisplayComboPressKeys = StaticValues.displayInline;
            State.DisplayLayersList = StaticValues.displayInline;

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            State.DisplayMultiplyPressKeys = StaticValues.displayNone;
            State.DisplayLayersSettings = StaticValues.displayNone;
            State.DisplaySetKeys = StaticValues.displayNone;
            State.DisplayMacros = StaticValues.displayNone;
            State.DisplayGeneralSettings = StaticValues.displayNone;
        }    
        
        private void clickDebouncing()
        {
            CalculateActiveMenu(StaticValues.isActiveComboPress);

            State.DisplayComboPressKeys = StaticValues.displayInline;
            State.DisplayLayersList = StaticValues.displayInline;

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            State.DisplayMultiplyPressKeys = StaticValues.displayNone;
            State.DisplayLayersSettings = StaticValues.displayNone;
            State.DisplaySetKeys = StaticValues.displayNone;
            State.DisplayMacros = StaticValues.displayNone;
            State.DisplayGeneralSettings = StaticValues.displayNone;
        }
        private void clickMultiplyPress()
        {
            CalculateActiveMenu(StaticValues.isActiveMultiplyPress);

            State.DisplayMultiplyPressKeys = StaticValues.displayInline;
            State.DisplayLayersList = StaticValues.displayInline;

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            State.DisplayComboPressKeys = StaticValues.displayNone;
            State.DisplayLayersSettings = StaticValues.displayNone;
            State.DisplaySetKeys = StaticValues.displayNone;
            State.DisplayMacros = StaticValues.displayNone;
            State.DisplayGeneralSettings = StaticValues.displayNone;
        }
    }


}