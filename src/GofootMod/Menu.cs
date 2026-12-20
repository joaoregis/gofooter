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
        _onOpen = null;
        _layer = new CanvasLayer { Layer = 128, Visible = false };
        // Slightly see-through background; text and controls stay opaque.
        var panel = new PanelContainer { Position = new Vector2(24, 24), SelfModulate = new Color(1, 1, 1, 0.85f) };
        var cols = new HBoxContainer();
        var box = new VBoxContainer();
        panel.AddChild(cols);
        cols.AddChild(box);
        _layer.AddChild(panel);

        // Drag the window by its title.
        var title = new Label { Text = "Gofoot Mod  (F1 fecha, arraste aqui)", MouseFilter = Control.MouseFilterEnum.Stop, MouseDefaultCursorShape = Control.CursorShape.Move };
        title.GuiInput += e =>
        {
            if (e is InputEventMouseMotion m && (m.ButtonMask & MouseButtonMask.Left) != 0) panel.Position += m.Relative;
        };
        box.AddChild(title);
        if (Features.Count == 0) box.AddChild(new Label { Text = "Nenhuma feature ainda." });
        foreach (var f in Features)
        {
            var cb = new CheckBox { Text = f.Label, ButtonPressed = Settings.On(f.Id) };
            var id = f.Id;
            cb.Toggled += on => Settings.Set(id, on);
            box.AddChild(cb);
        }

        // Match result: one choice, stored as result_win/draw/lose/fixed toggles; "Placar fixo" shows the score.
        var result = new OptionButton();
        foreach (var t in Patches.MatchResult.Labels) result.AddItem(t);
        result.Selected = Patches.MatchResult.Mode;
        box.AddChild(result);
        var score = new HBoxContainer { Visible = result.Selected == 4 };
        var mine = new SpinBox { MinValue = 0, MaxValue = 15, Value = Patches.MatchResult.For, Prefix = "Meu time" };
        var theirs = new SpinBox { MinValue = 0, MaxValue = 15, Value = Patches.MatchResult.Against, Prefix = "x Adversário" };
        mine.ValueChanged += v => Settings.SetNum("result_for", (int)v);
        theirs.ValueChanged += v => Settings.SetNum("result_against", (int)v);
        score.AddChild(mine);
        score.AddChild(theirs);
        box.AddChild(score);
        result.ItemSelected += i => { Patches.MatchResult.SetMode((int)i); score.Visible = i == 4; };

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
        var tools = new VBoxContainer();
        cols.AddChild(tools);
        BuildSquadTools(tools);

        // Competitions column: hidden until the button opens it.
        var leaguesSep = new VSeparator { Visible = false };
        var leagues = new VBoxContainer { Visible = false };
        cols.AddChild(leaguesSep);
        cols.AddChild(leagues);
        BuildLeagueTools(leagues);
        var showLeagues = new Button { Text = "Competições ▸" };
        showLeagues.Pressed += () =>
        {
            leaguesSep.Visible = leagues.Visible = !leagues.Visible;
            showLeagues.Text = leagues.Visible ? "Competições ◂" : "Competições ▸";
            panel.ResetSize(); // shrink back when hidden
        };
        box.AddChild(showLeagues);

        // Job offer column, same idea.
        var offersSep = new VSeparator { Visible = false };
        var offers = new VBoxContainer { Visible = false };
        cols.AddChild(offersSep);
        cols.AddChild(offers);
        var loadOffers = BuildOfferTools(offers);
        var showOffers = new Button { Text = "Proposta de clube ▸" };
        showOffers.Pressed += () =>
        {
            offersSep.Visible = offers.Visible = !offers.Visible;
            showOffers.Text = offers.Visible ? "Proposta de clube ◂" : "Proposta de clube ▸";
            if (offers.Visible) loadOffers();
            panel.ResetSize();
        };
        box.AddChild(showOffers);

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

    // Tables are rebuilt every time the menu opens (F1), so they follow the current save.
    static void BuildSquadTools(VBoxContainer box)
    {
        var status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(460, 0) };

        box.AddChild(new Label { Text = "Elenco" });
        var players = Table(box, "Pos", "Nome", "Idade", "Força", "");
        box.AddChild(new HSeparator());
        box.AddChild(new Label { Text = "Juniores (evolução %)" });
        var juniors = Table(box, "Pos", "Nome", "Idade", "Evolução", "");
        box.AddChild(status);

        void Refresh()
        {
            Clear(players);
            foreach (var e in Squad.Players())
            {
                Cells(players, e);
                players.AddChild(new Label { Text = e.Num.ToString() });
                var release = new Button { Text = "Dispensar" };
                bool armed = false;
                var id = e.Id;
                release.Pressed += () =>
                {
                    if (!armed) { armed = true; release.Text = "Confirmar?"; return; }
                    status.Text = Squad.Release(id);
                    Callable.From(Refresh).CallDeferred(); // not while this button is emitting
                };
                players.AddChild(release);
            }

            Clear(juniors);
            foreach (var e in Squad.Juniors())
            {
                Cells(juniors, e);
                var dev = new SpinBox { MinValue = 0, MaxValue = 100, Step = 1, Suffix = "%", Value = e.Num, UpdateOnTextChanged = true };
                var id = e.Id;
                dev.ValueChanged += v => status.Text = Squad.SetDevelopment(id, (int)v);
                var max = new Button { Text = "Máx" };
                max.Pressed += () => dev.Value = 100;
                juniors.AddChild(dev);
                juniors.AddChild(max);
            }
        }

        _onOpen += () => { status.Text = ""; Refresh(); };
    }

    // Competitions of the human team's country; "Inscrever" enrols it from next season.
    static void BuildLeagueTools(VBoxContainer box)
    {
        var status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(460, 0) };
        box.AddChild(new Label { Text = "Competições (inscrição vale na próxima temporada)" });
        var table = Table(box, "Competição", "Times", "Agora", "");
        table.GetParent<ScrollContainer>().CustomMinimumSize = new Vector2(460, 640);
        box.AddChild(status);

        void Refresh()
        {
            Clear(table);
            foreach (var r in Leagues.List())
            {
                table.AddChild(new Label { Text = r.Name, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true });
                table.AddChild(new Label { Text = r.Teams.ToString() });
                table.AddChild(new Label { Text = r.Now ? "Sim" : "—" });
                var b = new Button { Text = r.Pending ? "Cancelar" : "Inscrever" };
                var id = r.Id;
                b.Pressed += () =>
                {
                    status.Text = Leagues.Toggle(id);
                    Callable.From(Refresh).CallDeferred();
                };
                table.AddChild(b);
            }
        }

        _onOpen += () => { status.Text = ""; Refresh(); };
    }

    // Any club of the career, with search + filters; "Propor" makes it offer you its job.
    static Action BuildOfferTools(VBoxContainer box)
    {
        const int Max = 150; // rows shown; filters narrow the rest
        var status = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart, CustomMinimumSize = new Vector2(560, 0) };
        box.AddChild(new Label { Text = "Proposta de clube (o clube oferece o cargo de técnico pra você)" });
        var search = new LineEdit { PlaceholderText = "Buscar clube...", ClearButtonEnabled = true };
        box.AddChild(search);
        var filters = new HBoxContainer();
        var country = new OptionButton { CustomMinimumSize = new Vector2(170, 0), FitToLongestItem = false };
        var comp = new OptionButton { CustomMinimumSize = new Vector2(220, 0), FitToLongestItem = false };
        var vacant = new CheckBox { Text = "Sem técnico" };
        filters.AddChild(country); filters.AddChild(comp); filters.AddChild(vacant);
        box.AddChild(filters);
        var count = new Label { Modulate = new Color(1, 1, 1, 0.6f) };
        box.AddChild(count);
        var table = Table(box, "Clube", "País", "Rep.", "Técnico", "");
        table.GetParent<ScrollContainer>().CustomMinimumSize = new Vector2(560, 560);
        box.AddChild(status);

        List<JobOffer.Club> clubs = new();
        List<JobOffer.Comp> comps = new();
        List<string> countryIds = new();   // index 0 = all
        List<JobOffer.Comp> compItems = new(); // index 0 = all

        void FillComps(string? keep = null)
        {
            var c = country.Selected > 0 ? countryIds[country.Selected] : null;
            compItems = comps.Where(x => c == null || x.CountryId == c).ToList();
            comp.Clear();
            comp.AddItem("Todas as competições");
            foreach (var x in compItems) comp.AddItem(x.Name);
            comp.Selected = compItems.FindIndex(x => x.Id == keep) + 1; // 0 = all when not found
        }

        void Refresh()
        {
            Clear(table);
            var q = JobOffer.Fold(search.Text.Trim());
            var c = country.Selected > 0 ? countryIds[country.Selected] : null;
            var members = comp.Selected > 0 ? compItems[comp.Selected - 1].Teams : null;
            var hits = clubs.Where(x =>
                (q == "" || JobOffer.Fold(x.Name).Contains(q)) &&
                (c == null || x.CountryId == c) &&
                (members == null || members.Contains(x.Id)) &&
                (!vacant.ButtonPressed || x.Vacant)).ToList();
            count.Text = hits.Count > Max ? $"{hits.Count} clubes (mostrando os {Max} de maior reputação; use a busca ou os filtros)" : $"{hits.Count} clubes";
            foreach (var x in hits.Take(Max))
            {
                table.AddChild(new Label { Text = x.Name, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true });
                table.AddChild(new Label { Text = x.Country, ClipText = true, CustomMinimumSize = new Vector2(90, 0) });
                table.AddChild(new Label { Text = x.Rep.ToString() });
                table.AddChild(new Label { Text = x.Vacant ? "(vago)" : x.Coach, ClipText = true, CustomMinimumSize = new Vector2(110, 0) });
                var b = new Button { Text = "Propor" };
                var id = x.Id;
                b.Pressed += () => status.Text = JobOffer.Send(id);
                table.AddChild(b);
            }
        }

        search.TextChanged += _ => Refresh();
        country.ItemSelected += _ => { FillComps(); Refresh(); };
        comp.ItemSelected += _ => Refresh();
        vacant.Toggled += _ => Refresh();

        void Load()
        {
            status.Text = "";
            clubs = JobOffer.Clubs();
            comps = JobOffer.Comps();
            var keep = country.Selected > 0 ? countryIds[country.Selected] : null;
            var keepComp = comp.Selected > 0 ? compItems[comp.Selected - 1].Id : null;
            countryIds = new List<string> { "" };
            country.Clear();
            country.AddItem("Todos os países");
            foreach (var g in clubs.GroupBy(x => x.CountryId).OrderBy(g => g.First().Country))
            {
                countryIds.Add(g.Key);
                country.AddItem(g.First().Country);
            }
            country.Selected = Math.Max(0, countryIds.IndexOf(keep ?? ""));
            FillComps(keepComp);
            Refresh();
        }

        _onOpen += () => { if (box.Visible) Load(); }; // only while the column is open
        return Load;
    }

    static GridContainer Table(VBoxContainer box, params string[] headers)
    {
        var scroll = new ScrollContainer { CustomMinimumSize = new Vector2(460, 300), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        var grid = new GridContainer { Columns = headers.Length, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        grid.AddThemeConstantOverride("h_separation", 12);
        grid.SetMeta("headers", headers.Length);
        foreach (var h in headers) grid.AddChild(new Label { Text = h, Modulate = new Color(1, 1, 1, 0.6f) });
        scroll.AddChild(grid);
        box.AddChild(scroll);
        return grid;
    }

    // Removes the data rows, keeps the header row.
    static void Clear(GridContainer grid)
    {
        int headers = grid.GetMeta("headers").AsInt32();
        foreach (var c in grid.GetChildren().Skip(headers)) { grid.RemoveChild(c); c.QueueFree(); }
    }

    static void Cells(GridContainer grid, Squad.Entry e)
    {
        grid.AddChild(new Label { Text = e.Pos });
        grid.AddChild(new Label { Text = e.Name, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, ClipText = true });
        grid.AddChild(new Label { Text = e.Age.ToString() });
    }
}
