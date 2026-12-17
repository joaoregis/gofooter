using Godot;

namespace GofootMod;

// In-game menu, toggled with F1. Built from plain Godot nodes + signal lambdas:
// subclassing Node from a mod assembly would not get a Godot script binding.
public static class Menu
{
    public record Feature(string Id, string Label);

    // Each feature's Harmony patch checks Settings.On(Id). Add new features here.
    public static readonly List<Feature> Features = new()
    {
        new("salary1", "Salários do elenco = 1 (contrato intacto)"),
        new("juniorsalary1", "Salários dos juniores = 1"),
        new("energy", "Energia sempre 100%"),
        new("noinjury", "Sem lesões"),
        new("noyellow", "Sem cartão amarelo"),
        new("nored", "Sem cartão vermelho"),
        new("nosuspension", "Sem suspensões"),
        new("tryoutmax", "Peneira sempre 5 estrelas"),
        new("tryoutfree", "Peneira de graça"),
        new("nodiscipline", "Juniores sem indisciplina"),
        new("juniorfire", "Juniores com foguinho no máximo (evolução 1,9x)"),
        new("showtalent", "Mostrar talento escondido"),
        new("training", "Evolução 2x (treino)"),
        new("sponsor2x", "Patrocínio em dobro"),
        new("board", "Diretoria sempre satisfeita (use com Nunca ser demitido)"),
        new("fans", "Torcida sempre satisfeita"),
        new("nofire", "Nunca ser demitido"),
        new("transferwindow", "Janela de transferências sempre aberta"),
    };

    static CanvasLayer? _layer;
    static bool _wasDown;

    public static void Create(Node gameManager)
    {
        _layer = new CanvasLayer { Layer = 128, Visible = false };
        var panel = new PanelContainer { Position = new Vector2(24, 24) };
        var cols = new HBoxContainer();
        var box = new VBoxContainer();
        panel.AddChild(cols);
        cols.AddChild(box);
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

        // Match result: one choice out of four, stored as result_win/draw/lose toggles.
        var result = new OptionButton();
        foreach (var t in Patches.MatchResult.Labels) result.AddItem(t);
        result.Selected = Patches.MatchResult.Mode;
        result.ItemSelected += i => Patches.MatchResult.SetMode((int)i);
        box.AddChild(result);

        var phase = new OptionButton();
        foreach (var t in Patches.Phase.Labels) phase.AddItem(t);
        phase.Selected = Patches.Phase.Mode;
        phase.ItemSelected += i => Patches.Phase.SetMode((int)i);
        box.AddChild(phase);

        // "money" is an action, not a toggle.
        box.AddChild(new HSeparator());
        var row = new HBoxContainer();
        var amount = new SpinBox { MinValue = 0, MaxValue = 1e12, Step = 1_000_000, Value = 10_000_000, CustomMinimumSize = new Vector2(170, 0) };
        var category = new OptionButton();
        foreach (var c in Money.Categories) category.AddItem(c.Label);
        var add = new Button { Text = "Adicionar ao caixa" };
        var status = new Label();
        add.Pressed += () => status.Text = Money.Add((long)amount.Value, Money.Categories[Math.Max(0, category.Selected)].Category);
        row.AddChild(amount);
        row.AddChild(category);
        row.AddChild(add);
        box.AddChild(row);
        box.AddChild(status);

        cols.AddChild(new VSeparator());
        var tools = new VBoxContainer { CustomMinimumSize = new Vector2(420, 0) };
        cols.AddChild(tools);
        BuildSquadTools(tools);

        // GameManager is an autoload, so the menu survives scene changes.
        // Deferred: the parent is still inside _Ready.
        gameManager.CallDeferred(Node.MethodName.AddChild, _layer);
        gameManager.GetTree().ProcessFrame += Poll;
        Log.Info("menu ready (F1)");
    }

    static Action? _onOpen;

    static void Poll()
    {
        var down = Input.IsKeyPressed(Key.F1);
        if (down && !_wasDown && _layer != null)
        {
            _layer.Visible = !_layer.Visible;
            if (_layer.Visible) _onOpen?.Invoke();
        }
        _wasDown = down;
    }

    // Lists are rebuilt every time the menu opens (F1), so they follow the current save.
    static void BuildSquadTools(VBoxContainer box)
    {
        box.AddChild(new Label { Text = "Elenco: dispensar de graça" });
        var players = new OptionButton { FitToLongestItem = false };
        var release = new Button { Text = "Dispensar" };
        var pStatus = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        List<Squad.Entry> pList = new();
        bool armed = false;
        void Disarm() { armed = false; release.Text = "Dispensar"; }
        players.ItemSelected += _ => Disarm();
        release.Pressed += () =>
        {
            if (players.Selected < 0 || players.Selected >= pList.Count) return;
            if (!armed) { armed = true; release.Text = "Confirmar dispensa?"; return; }
            pStatus.Text = Squad.Release(pList[players.Selected].Id);
            Disarm();
            Fill(players, pList = Squad.Players());
        };
        box.AddChild(players);
        box.AddChild(release);
        box.AddChild(pStatus);

        box.AddChild(new HSeparator());
        box.AddChild(new Label { Text = "Juniores: % de evolução" });
        var juniors = new OptionButton { FitToLongestItem = false };
        var row = new HBoxContainer();
        var dev = new SpinBox { MinValue = 0, MaxValue = 100, Step = 1, Suffix = "%", UpdateOnTextChanged = true, CustomMinimumSize = new Vector2(110, 0) };
        var apply = new Button { Text = "Aplicar" };
        var jStatus = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        List<Squad.Entry> jList = new();
        void Show(long i) { if (i >= 0 && i < jList.Count) dev.Value = jList[(int)i].Dev; }
        juniors.ItemSelected += Show;
        apply.Pressed += () =>
        {
            if (juniors.Selected < 0 || juniors.Selected >= jList.Count) return;
            int sel = juniors.Selected;
            jStatus.Text = Squad.SetDevelopment(jList[sel].Id, (int)dev.Value);
            Fill(juniors, jList = Squad.Juniors());
            if (sel < jList.Count) juniors.Selected = sel;
        };
        row.AddChild(dev);
        row.AddChild(apply);
        box.AddChild(juniors);
        box.AddChild(row);
        box.AddChild(jStatus);

        _onOpen = () =>
        {
            Disarm();
            pStatus.Text = jStatus.Text = "";
            Fill(players, pList = Squad.Players());
            Fill(juniors, jList = Squad.Juniors());
            Show(juniors.Selected);
        };
    }

    static void Fill(OptionButton o, List<Squad.Entry> items)
    {
        o.Clear();
        foreach (var e in items) o.AddItem(e.Label);
        o.Selected = items.Count > 0 ? 0 : -1;
    }
}
