// Installs/uninstalls the GofootMod loader into the game. Run from the repo root:
//   dotnet run --project tools/Patcher -- install|uninstall [gameDataDir]
// install: GameManager._Ready gets `Entry.Init(this)` prepended, deps.json lists the mod DLLs
// (so .NET loads them from the trusted assembly list), and the mod DLLs are copied in.
// Always patches from backup/pristine, so it is safe to run repeatedly.
using System.Text.Json;
using System.Text.Json.Nodes;
using Mono.Cecil;
using Mono.Cecil.Cil;

const string ModAsm = "GofootMod";
string[] modFiles = ["GofootMod.dll", "0Harmony.dll"];

var cmd = args.ElementAtOrDefault(0);
var game = args.ElementAtOrDefault(1) ?? @"E:\SteamLibrary\steamapps\common\Gofoot\data_BrasfootRevival_windows_x86_64";
var pristine = Path.GetFullPath(Path.Combine("backup", "pristine"));
var gameDll = Path.Combine(game, "BrasfootRevival.dll");
var gameDeps = Path.Combine(game, "BrasfootRevival.deps.json");
var modBuild = Path.GetFullPath(Path.Combine("src", "GofootMod", "bin", "Release", "net8.0"));

switch (cmd)
{
    case "install": Install(); break;
    case "uninstall": Uninstall(); break;
    default: Console.Error.WriteLine("usage: Patcher install|uninstall [gameDataDir]"); return 1;
}
return 0;

bool IsPatched(string dll)
{
    using var m = ModuleDefinition.ReadModule(dll);
    return m.AssemblyReferences.Any(r => r.Name == ModAsm);
}

void Install()
{
    // Unpatched game DLL = first install or a Steam update: refresh the pristine copy from it.
    if (!IsPatched(gameDll))
    {
        Directory.CreateDirectory(pristine);
        File.Copy(gameDll, Path.Combine(pristine, "BrasfootRevival.dll"), true);
        File.Copy(gameDeps, Path.Combine(pristine, "BrasfootRevival.deps.json"), true);
        Console.WriteLine(File.Exists(Path.Combine(pristine, ".installed"))
            ? "WARNING: the game was updated (unpatched DLL found). Pristine backup refreshed. Run /game-update to re-validate every patch target."
            : "pristine backup created from game");
        File.WriteAllText(Path.Combine(pristine, ".installed"), DateTime.Now.ToString("s"));
    }

    foreach (var f in modFiles)
    {
        var src = Path.Combine(modBuild, f);
        if (!File.Exists(src)) throw new FileNotFoundException("build the mod first (dotnet build src/GofootMod -c Release)", src);
    }

    // 1. IL: prepend `ldarg.0; call void [GofootMod]GofootMod.Entry::Init(object)` to GameManager._Ready
    var resolver = new DefaultAssemblyResolver();
    resolver.AddSearchDirectory(game);
    using (var asm = AssemblyDefinition.ReadAssembly(Path.Combine(pristine, "BrasfootRevival.dll"), new ReaderParameters { AssemblyResolver = resolver }))
    {
        var module = asm.MainModule;
        var ready = module.GetType("GameManager").Methods.Single(m => m.Name == "_Ready" && !m.HasParameters);
        var asmRef = new AssemblyNameReference(ModAsm, new Version(1, 0, 0, 0));
        module.AssemblyReferences.Add(asmRef);
        var init = new MethodReference("Init", module.TypeSystem.Void, new TypeReference(ModAsm, "Entry", module, asmRef)) { HasThis = false };
        init.Parameters.Add(new ParameterDefinition(module.TypeSystem.Object));
        var il = ready.Body.GetILProcessor();
        var first = ready.Body.Instructions[0];
        il.InsertBefore(first, il.Create(OpCodes.Ldarg_0));
        il.InsertBefore(first, il.Create(OpCodes.Call, init));
        asm.Write(gameDll + ".tmp"); // never leave a half-written DLL in the game folder
    }
    File.Move(gameDll + ".tmp", gameDll, true);

    // 2. deps.json: add GofootMod.dll to the app's runtime assets. Only GofootMod: 0Harmony must
    //    stay out (see Entry.HookHarmonyResolution), it is resolved by the mod itself.
    var deps = JsonNode.Parse(File.ReadAllText(Path.Combine(pristine, "BrasfootRevival.deps.json")))!;
    var target = deps["runtimeTarget"]!["name"]!.GetValue<string>();
    var app = deps["targets"]![target]!.AsObject().First(kv => kv.Key.StartsWith("BrasfootRevival/")).Value!;
    var runtime = app["runtime"]!.AsObject();
    runtime["GofootMod.dll"] = new JsonObject();
    File.WriteAllText(gameDeps, deps.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));

    // 3. mod files
    foreach (var f in modFiles) File.Copy(Path.Combine(modBuild, f), Path.Combine(game, f), true);

    // Self-check
    if (!IsPatched(gameDll) || !File.ReadAllText(gameDeps).Contains("GofootMod.dll"))
        throw new Exception("install verification failed");
    Console.WriteLine($"installed into {game}");
}

void Uninstall()
{
    File.Copy(Path.Combine(pristine, "BrasfootRevival.dll"), gameDll, true);
    File.Copy(Path.Combine(pristine, "BrasfootRevival.deps.json"), gameDeps, true);
    foreach (var f in modFiles) File.Delete(Path.Combine(game, f));
    Console.WriteLine("uninstalled (gofootmod.json/.log kept)");
}
