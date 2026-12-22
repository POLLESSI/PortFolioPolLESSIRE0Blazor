using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace PortFolioPolLESSIRE0Blazor
{
    public partial class MainLayout
    {
#nullable disable
        [Inject]
        private IJSRuntime JSRuntime { get; set; }
        private static string GetBackgroundImage() => "images/background.jpg";

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    await JSRuntime.InvokeVoidAsync("initAnimatedBackground");
                    await JSRuntime.InvokeVoidAsync("initParallax");
                }
                catch (JSException jsEx)
                {
                    Console.WriteLine($"Error JSInterop : {jsEx.Message}");
                }
            }
        }

    }
}
