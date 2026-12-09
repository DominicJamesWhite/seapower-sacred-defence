using System.Windows.Input;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>The panel across the top of our campaign map.</summary>
static class MapPanel
{
    public sealed class Model : Observable
    {
        public string Message { get; private set; } = "Map test: one zone and one ship. Select the ship, then right-click on the map.";
        public ICommand BackCommand { get; } = new DelegateCommand(_ => MapSession.Close());

        internal void Show(string text)
        {
            Message = text;
            Changed(nameof(Message));
        }
    }
}
