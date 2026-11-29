using System.Numerics;
using Meitou.Game.Ui;

namespace KenshiRaces.LoadCheck;

/// <summary>
/// The load check's warning window (docs/kenshi-races.md "Load check"): its lines in a panel over the game's windows, until the player presses OK.
/// <see cref="Show"/> may be called from any thread; the window is drawn on the host's.
/// </summary>
sealed class LoadWarning : IUiExtension
{
    #region Window

    /// <summary>
    /// The window's width in pixels.
    /// </summary>
    const float Width = 680;

    /// <summary>
    /// The inner margin in pixels.
    /// </summary>
    const float Margin = 16;

    /// <summary>
    /// A text line's height in pixels.
    /// </summary>
    const float Line = 22;

    /// <summary>
    /// The window's distance from the top of the screen in pixels.
    /// </summary>
    const float Top = 140;

    /// <summary>
    /// The width of a character, for wrapping (pixels).
    /// </summary>
    const float CharWidth = 7.5f;

    /// <summary>
    /// Guards <see cref="Show"/>'s read and write of the lines.
    /// </summary>
    readonly Lock _showing = new();

    /// <summary>
    /// The lines shown, null while closed.
    /// </summary>
    volatile IReadOnlyList<string>? _lines;

    /// <summary>
    /// The registered style and action names.
    /// </summary>
    string _window = "", _title = "", _text = "", _button = "", _close = "";

    public string Id => KenshiRacesMod.Id + ".load-warning";

    /// <summary>
    /// Opens the window with <paramref name="lines"/>, after any lines it already shows.
    /// </summary>
    public void Show(IReadOnlyList<string> lines)
    {
        lock (_showing)
        {
            _lines = _lines is { } shown ? [.. shown, "", .. lines] : lines;
        }
    }

    public void Register(UiRegistration registration)
    {
        _window = registration.RegisterStyle("load-warning-window", new UiStyle { Background = new Vector4(0.09f, 0.05f, 0.04f, 0.96f) });
        _title = registration.RegisterStyle("load-warning-title", Text(new Vector4(1f, 0.6f, 0.4f, 1), 1.15f));
        _text = registration.RegisterStyle("load-warning-text", Text(new Vector4(0.94f, 0.92f, 0.88f, 1), 1));
        _button = registration.RegisterStyle("load-warning-button", new UiStyle
        {
            Background = new Vector4(0.3f, 0.18f, 0.12f, 1),
            Hover = new Vector4(0.45f, 0.27f, 0.18f, 1),
            Text = new Vector4(0.95f, 0.92f, 0.85f, 1),
            TextAlign = "Center",
        });
        _close = registration.RegisterAction("load-warning-close", _ => _lines = null);

        string control = registration.RegisterControl("load-warning", _ => Build());
        registration.Contribute(UiSlots.Overlay, frame => frame.CreateControl(control), order: 100);
    }

    /// <summary>
    /// A label style in <paramref name="colour"/> at <paramref name="scale"/>.
    /// </summary>
    static UiStyle Text(Vector4 colour, float scale) => new() { Text = colour, TextScale = scale, TextAlign = "Left VCenter" };

    /// <summary>
    /// The window's node this frame: hidden while closed.
    /// </summary>
    UiNode Build()
    {
        if (_lines is not { } lines) return new UiNode("window") { Visible = false };

        var nodes = new List<UiNode>();
        float top = Margin;
        nodes.Add(Label(WarningText.Title, _title, ref top));
        top += 6;
        foreach (string row in lines.SelectMany(Wrap)) nodes.Add(Label(row, _text, ref top));
        top += 8;
        nodes.Add(OkButton(top));
        top += Line + 6 + Margin;

        var placement = new UiPlacement(Width, top, Left: new UiLength(-Width / 2, 0.5f), Top: Top);
        var window = new UiNode("window") { Placement = placement, Style = _window, Layer = UiOverlayLayer.Popup };
        window.Children.AddRange(nodes);
        return window;
    }

    /// <summary>
    /// A label at <paramref name="top"/>, which moves down a line.
    /// </summary>
    static UiNode Label(string text, string style, ref float top)
    {
        var node = new UiNode($"line{top}", UiNodeKind.Label)
        {
            Placement = new UiPlacement(Width - 2 * Margin, Line, Left: Margin, Top: top),
            Style = style,
            Text = text,
        };
        top += Line;
        return node;
    }

    /// <summary>
    /// The OK button at <paramref name="top"/>: closes the window.
    /// </summary>
    UiNode OkButton(float top) => new("ok", UiNodeKind.Button)
    {
        Placement = new UiPlacement(100, Line + 6, Left: Width - Margin - 100, Top: top),
        Style = _button,
        Text = "OK",
        Action = _close,
    };

    #endregion

    #region Wrapping

    /// <summary>
    /// <paramref name="text"/> in lines that fit the window, broken at spaces; a list line's later lines are indented.
    /// </summary>
    public static IEnumerable<string> Wrap(string text)
    {
        int most = (int)((Width - 2 * Margin) / CharWidth);
        string indent = text.StartsWith("- ", StringComparison.Ordinal) ? "  " : "";
        string line = "";
        foreach (string word in text.Split(' '))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > most)
            {
                yield return line;
                line = indent + word;
                continue;
            }

            line = line.Length == 0 ? word : line + " " + word;
        }

        yield return line;
    }

    #endregion
}
