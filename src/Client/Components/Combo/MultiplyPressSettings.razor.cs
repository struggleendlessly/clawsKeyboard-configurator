using ckEditor2.Shared;
using ckEditor2.Shared.Logic;
using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

using System.Collections.Generic;
using System.Net;
using System.Text.Json;

namespace ckEditor2.Client.Components.Combo
{
    public partial class MultiplyPressSettings : AuthenticatedAbstract, IDisposable
    {
        [Inject]
        IJSRuntime JS { get; set; }

        [Inject]
        ApiClient apiClient { get; set; }

        [Inject]
        StateContainerComponentsRefs stateComponentsRefs { get; set; }

        public MultiplyPressModel tempModel = new();
        public LanguageValues tempButtonResult = new();
        Layer currentLayer = new();
        [Parameter]
        public bool isEdit { get; set; }
        [Parameter]
        public bool isNew { get; set; }
        [Parameter]
        public bool isKeySet { get; set; }
        [Parameter]
        public int edtitId { get; set; }
        [Parameter]
        public int hidIdButtonTrigger { get; set; } = 0;
        [Parameter]
        public string hidPageNumberButtonTrigger { get; set; } = StaticValues.hidPageNumberKeys;



        protected override async Task OnInitializedAsync()
        {
            State.OnChange += StateHasChanged;
            await IsUserAuthenticated();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                init();
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            currentLayer = State.UserSettings.layer.Where(x => x.id == State.CurrentLayer).FirstOrDefault();


            if (isNew)
            {
                init();
                isNew = false;
            }
            else if (isKeySet)
            {
                UpdateResultButton();
                isKeySet = false;
            }
            else if (isEdit)
            {
                var toUpdate = currentLayer.multiplyPress.Where(z => z.id.Equals(edtitId)).Single();
                var json = JsonSerializer.Serialize(toUpdate);
                tempModel = JsonSerializer.Deserialize<MultiplyPressModel>(json);

                var resultButton = tempModel.ButtonResultVirtual.buttons.FirstOrDefault();
                tempButtonResult = State.hidModel.Find(tempModel.ButtonResultVirtual.hidPageNumber, resultButton.hidId, State.CurrentLanguage);

                var position = tempModel.ButtonTriggerVirtual.buttons.First().matrixId.Split("_");
                stateComponentsRefs.SvgKeyboard.clickButton(int.Parse(position[0]), int.Parse(position[1]), tempModel.ButtonTriggerVirtual.buttons.First().matrixHalf);
            }

        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void init()
        {
            int id = 0;

            if (State.UserSettings.layer.Count > 0)
            {
                id = (currentLayer.multiplyPress.Max(z => z.id as int?) ?? default) + 1;
            }

            isEdit = false;
            edtitId = 0;

            tempModel.id = id;
            tempModel.title = "";
            tempModel.IsUsePosition = false;
            tempModel.ShowInstant = 0;
            tempModel.NumberOfClicks = 2;
            tempModel.TimeoutBetweenClicks = 300;
            tempModel.TimePressIn = 50;
            tempModel.TimePressOut = 50;

            tempButtonResult = new();

            StateHasChanged();
        }
        public void clickSetNumberOfClicks(int v)
        {
            tempModel.NumberOfClicks = v;
            StateHasChanged();
        }
        public void clickCancelTriggerValue()
        {
            State.IsSetValueKeyForCombo = false;
        }
        public void clickSetValueKeyForCombo()
        {
            State.IsSetValueKeyForCombo = true;
        }
        public async void clickSave()
        {
            var isSaved = SaveData();

            if (isSaved)
            {
                await apiClient.PrivateSaveUserSettings();

                clickCancel();

                StateHasChanged();
            }
        }
        public void clickCancel()
        {
            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            init();
        }
        public async void clickDelete()
        {
            currentLayer.multiplyPress.RemoveAll(z => z.id == tempModel.id);
            await apiClient.PrivateSaveUserSettings();

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayNone;
            init();
        }

        private bool SaveData()
        {
            var res = false;

            UpdateResultButton();

            if (isEdit)
            {
                currentLayer.multiplyPress.RemoveAll(z => z.id.Equals(edtitId));
            }

            if (string.IsNullOrEmpty(tempModel.title))
            {
                tempModel.title = "new combo";
            }

            tempModel.ButtonTriggerVirtual = State.CurrentButton.page;
            tempModel.ButtonInstantVirtual = State.CurrentButton.page;

            CalculateHardware();

            var json = JsonSerializer.Serialize(tempModel);
            var toUpdate = JsonSerializer.Deserialize<MultiplyPressModel>(json);

            currentLayer.multiplyPress.Add(toUpdate);
            res = true;


            return res;
        }

        private void CalculateHardware()
        {
            tempModel.ButtonTriggerHadware =
                Calculations.CaculateHardwareValue(
                    State.hidModel.pages,
                    tempModel.ButtonTriggerVirtual.hidPageNumber,
                    tempModel.ButtonTriggerVirtual.buttons.First().hidId);

            tempModel.ButtonInstantHardware =
                Calculations.CaculateHardwareValue(
                    State.hidModel.pages,
                    tempModel.ButtonInstantVirtual.hidPageNumber,
                    tempModel.ButtonInstantVirtual.buttons.First().hidId);

            tempModel.ButtonResultHardware =
                Calculations.CaculateHardwareValue(
                    State.hidModel.pages,
                    tempModel.ButtonResultVirtual.hidPageNumber,
                    tempModel.ButtonResultVirtual.buttons.First().hidId);
        }

        void UpdateResultButton()
        {
            if (State.hidModel.pages.Count > 0)
            {
                tempButtonResult = State.hidModel.Find(hidPageNumberButtonTrigger, hidIdButtonTrigger, State.CurrentLanguage);

                tempModel.ButtonResultVirtual = new()
                {
                    hidPageNumber = hidPageNumberButtonTrigger,
                    buttons = new()
                            {
                                new()
                                {
                                    hidId = hidIdButtonTrigger
                                }
                            }
                };
            }
        }
    }
}