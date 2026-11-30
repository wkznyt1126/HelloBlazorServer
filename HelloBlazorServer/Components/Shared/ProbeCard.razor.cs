using Microsoft.AspNetCore.Components;

namespace HelloBlazorServer.Components.Shared;

public partial class ProbeCard : ComponentBase
{
    [Parameter, EditorRequired]
    public ProbeCardModel Model { get; set; } = default!;

    private int _renderCount;

    // マークアップ（BuildRenderTree）の中から呼ばれるので、
    // 「実際にレンダリングが走った回数」をそのまま数えられる
    private int CountRender() => ++_renderCount;

    protected override void OnParametersSet()
        => Console.WriteLine($"[ProbeCard] OnParametersSet  Value={Model.Value}");

    protected override void OnAfterRender(bool firstRender)
        => Console.WriteLine($"[ProbeCard] Rendered #{_renderCount}");
}
