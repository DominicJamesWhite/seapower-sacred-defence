using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using Noesis;

namespace SacredDefence.Mod;

/// <summary>The mod's views: XAML embedded in the assembly and parsed at run time, since a mod cannot add to the game's compiled XAML.</summary>
static class Views
{
    internal static FrameworkElement Load(string name)
    {
        using var stream = typeof(Views).Assembly.GetManifestResourceStream("SacredDefence.Views." + name);
        if (stream == null) throw new FileNotFoundException($"View {name} is not embedded in the mod.");
        using var reader = new StreamReader(stream);
        return (FrameworkElement)GUI.ParseXaml(reader.ReadToEnd());
    }
}

/// <summary>A view model the views bind to. Public, as is everything bound: Noesis finds properties by reflection.</summary>
public abstract class Observable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    protected void Changed([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
