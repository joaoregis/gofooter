using Godot;

namespace GofootMod;

// In-game menu, toggled with F1. Built from plain Godot nodes + signal lambdas:
// subclassing Node from a mod assembly would not get a Godot script binding.
public static class Menu
{
    public record Feature(string Id, string Label);

    // Each feature's Harmony patch checks Settings.On(Id). Add new features here.
    public static readonly List<Feature> Features = new();

    static CanvasLayer? _layer;
    static bool _wasDown;

    public static void Create(Node gameManager)
    {
        _layer = new CanvasLayer { Layer = 128, Visible = false };
        var panel = new PanelContainer { Position = new Vector2(24, 24) };
        var box = new VBoxContainer();
        panel.AddChild(box);
        _layer.AddChild(panel);

        box.AddChild(new Label { Text = "Gofoot Mod  (F1 fecha)" });
        if (Features.Count == 0) box.AddChild(new Label { Text = "Nenhuma feature ainda." });
        foreach (var f in Features)
        {
            var cb = new CheckBox { Text = f.Label, ButtonPressed = Settings.On(f.Id) };
            var id = f.Id;
            cb.Toggled += on => Settings.Set(id, on);
            box.AddChild(cb);
        }

        // GameManager is an autoload, so the menu survives scene changes.
        // Deferred: the parent is still inside _Ready.
        gameManager.CallDeferred(Node.MethodName.AddChild, _layer);
        gameManager.GetTree().ProcessFrame += Poll;
        Log.Info("menu ready (F1)");
    }

    static void Poll()
    {
        var down = Input.IsKeyPressed(Key.F1);
        if (down && !_wasDown && _layer != null) _layer.Visible = !_layer.Visible;
        _wasDown = down;
    }
}
