namespace HelloBlazorServer.Components.Shared;

/// <summary>
/// ProbeCard に渡す状態モデル（自作クラス＝Blazor の「既知のイミュータブル型」ではない）
/// </summary>
public class ProbeCardModel
{
    public string Title { get; set; } = "";
    public int Value { get; set; }
}
