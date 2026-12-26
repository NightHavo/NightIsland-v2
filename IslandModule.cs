namespace NightIsland.Core;

public sealed record ModuleInfo(string Id, string Title, string Subtitle, string Symbol);

public interface IIslandModule
{
    ModuleInfo Info { get; }
    System.Windows.UIElement CreateView(AppSettings settings, Action settingsChanged);
}

public sealed class ModuleRegistry
{
    private readonly Dictionary<string, IIslandModule> _modules = new(StringComparer.OrdinalIgnoreCase);
    public IEnumerable<IIslandModule> All => _modules.Values;
    public void Register(IIslandModule module) => _modules[module.Info.Id] = module;
    public bool TryGet(string id, out IIslandModule module) => _modules.TryGetValue(id, out module!);
}
