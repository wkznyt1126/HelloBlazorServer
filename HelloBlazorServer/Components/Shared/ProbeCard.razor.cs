using Microsoft.AspNetCore.Components;

namespace HelloBlazorServer.Components.Shared;

public partial class ProbeCard : ComponentBase
{
    [Parameter, EditorRequired]
    public ProbeCardModel Model { get; set; } = default!;

    private int _renderCount;
    private int CountRender() => ++_renderCount;
}
