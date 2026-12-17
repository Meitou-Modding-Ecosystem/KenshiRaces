using System.Numerics;
using GutenStructure.Localisation;
using Meitou.Game.Ui;

namespace KenshiRaces.LoadCheck;

/// <summary>
/// The load check's warning window (docs/kenshi-races.md "Load check"): its lines in a panel over the game's windows, until the player presses OK.
/// A window too tall for <see cref="MostHeight"/> fills the screen's height less <see cref="Edge"/> at each end and scrolls its lines, so OK stays on
/// screen. <see cref="Show"/> may be called from any thread; the window is drawn on the host's.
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
    /// The tallest window placed at <see cref="Top"/> by its content, pixels: it fits a screen 540 pixels high.
    /// </summary>
    public const float MostHeight = 400;

    /// <summary>
    /// A taller window's distance from the top and bottom of the screen, pixels.
    /// </summary>
    public const float Edge = 40;

    /// <summary>
    /// The height above the lines: the margin, the title and its gap (pixels).
    /// </summary>
    const float Header = Margin + Line + 6;

    /// <summary>
    /// The height below the lines: the gap, the OK button and the margin (pixels).
    /// </summary>
    const float Footer = 8 + Line + 6 + Margin;

    /// <summary>
    /// The scroll view's node id.
    /// </summary>
    const string Lines = "lines";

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
    /// The registration, to scroll the lines back to the top on closing; null until registered.
    /// </summary>
    UiRegistration? _registration;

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
        _close = registration.RegisterAction("load-warning-close", _ => Close());
        _registration = registration;

        string control = registration.RegisterControl("load-warning", _ => Build());
        registration.Contribute(UiSlots.Overlay, frame => frame.CreateControl(control), order: 100);
    }

    /// <summary>
    /// A label style in <paramref name="colour"/> at <paramref name="scale"/>.
    /// </summary>
    static UiStyle Text(Vector4 colour, float scale) => new() { Text = colour, TextScale = scale, TextAlign = "Left VCenter" };

    /// <summary>
    /// Closes the window, and scrolls its lines back to the top for the next one.
    /// </summary>
    void Close()
    {
        _lines = null;
        _registration?.ScrollTo(Lines, 0);
    }

    /// <summary>
    /// The window's node this frame: hidden while closed.
    /// </summary>
    internal UiNode Build()
    {
        if (_lines is not { } lines) return new UiNode("window") { Visible = false };

        var rows = lines.SelectMany(Wrap).ToList();
        var window = new UiNode("window") { Placement = WindowPlacement(rows.Count), Style = _window, Layer = UiOverlayLayer.Popup };
        window.Children.Add(Title());
        window.Children.Add(LineView(rows));
        window.Children.Add(OkButton());
        return window;
    }

    /// <summary>
    /// The window's placement for <paramref name="rows"/> wrapped lines: at <see cref="Top"/> as tall as its content up to
    /// <see cref="MostHeight"/>, else the screen's height less <see cref="Edge"/> at each end.
    /// </summary>
    static UiPlacement WindowPlacement(int rows)
    {
        var left = new UiLength(-Width / 2, 0.5f);
        float height = Header + rows * Line + Footer;
        if (height <= MostHeight) return new UiPlacement(Width, height, Left: left, Top: Top);

        return new UiPlacement(Width, new UiLength(-2 * Edge, 1), Left: left, Top: Edge);
    }

    /// <summary>
    /// The title at the top.
    /// </summary>
    UiNode Title() => new("title", UiNodeKind.Label)
    {
        Placement = new UiPlacement(Width - 2 * Margin, Line, Left: Margin, Top: Margin),
        Style = _title,
        Text = ModText.Get(WarningText.Title),
    };

    /// <summary>
    /// The lines, one under the other in a scroll view between the title and the OK button; it shows its bar when they overflow.
    /// </summary>
    UiNode LineView(IReadOnlyList<string> rows)
    {
        var view = new UiNode(Lines, UiNodeKind.ScrollView)
        {
            Placement = new UiPlacement(Width - 2 * Margin, new UiLength(-Header - Footer, 1), Left: Margin, Top: Header),
            Flow = UiFlow.Column,
            ScrollStep = Line,
        };
        for (int i = 0; i < rows.Count; i++) view.Children.Add(Label(i, rows[i]));
        return view;
    }

    /// <summary>
    /// Wrapped line <paramref name="index"/>, the width of the scroll view less its bar.
    /// </summary>
    UiNode Label(int index, string text) => new($"line{index}", UiNodeKind.Label)
    {
        Placement = new UiPlacement(UiLength.Fill, Line),
        Style = _text,
        Text = text,
    };

    /// <summary>
    /// The OK button at the bottom right: closes the window.
    /// </summary>
    UiNode OkButton() => new("ok", UiNodeKind.Button)
    {
        Placement = new UiPlacement(100, Line + 6, Right: Margin, Bottom: Margin),
        Style = _button,
        Text = ModText.Get("OK"),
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
