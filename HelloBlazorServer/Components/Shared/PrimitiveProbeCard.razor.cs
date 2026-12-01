using Microsoft.AspNetCore.Components;

namespace HelloBlazorServer.Components.Shared;

public partial class PrimitiveProbeCard : ComponentBase
{
    [Parameter] public string Title { get; set; } = "";
    [Parameter] public int Value { get; set; }

    private int _renderCount;
    private int CountRender() => _renderCount++;
}
