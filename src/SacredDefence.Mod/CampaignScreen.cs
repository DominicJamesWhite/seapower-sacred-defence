using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;

namespace SacredDefence.Mod;

/// <summary>
/// The campaign screen, shown in the game's menu in place of the main menu: the campaign's log, a box to type
/// orders in, buttons for the common ones, and a row for each battle waiting to be fought.
/// </summary>
public sealed class CampaignScreen : Observable, IMenuSystemPage
{
    public object PreviousWindow { get; set; }
    public LanguageResourceHandler LanguageResourceHandler => Singleton<LanguageResourceHandler>.Instance;

    public string LogText { get; private set; }
    public string Input { get; set; } = "";
    public string Title { get; private set; }
    public string NewText => confirmNew ? "CONFIRM NEW CAMPAIGN" : "NEW CAMPAIGN";
    public List<BattleRow> Battles { get; private set; } = new List<BattleRow>();
    public bool HasBattles => Battles.Count > 0;

    public ICommand SendCommand { get; }
    public ICommand RunCommand { get; }
    public ICommand BackCommand { get; }
    public ICommand NewCommand { get; }

    ScrollViewer scroller;
    bool confirmNew;

    CampaignScreen()
    {
        SendCommand = new DelegateCommand(_ =>
        {
            string line = Input;
            Input = "";
            Changed(nameof(Input));
            Session.Run(line);
        });
        RunCommand = new DelegateCommand(p => Session.Run(p as string ?? ""));
        BackCommand = new DelegateCommand(_ =>
        {
            Session.Said -= Refresh;
            if (PreviousWindow != null) Singleton<MenuSystemViewModel>.Instance.CurrentWindow = PreviousWindow;
        });
        NewCommand = new DelegateCommand(_ =>
        {
            if (!confirmNew)
            {
                confirmNew = true;
                Changed(nameof(NewText));
                return;
            }
            confirmNew = false;
            Changed(nameof(NewText));
            Session.New(System.Environment.TickCount & 0x7fffffff);
            Refresh();
        });
    }

    internal static void Show()
    {
        try
        {
            Session.Open();
        }
        catch (Exception e)
        {
            Entry.Log.LogError($"Could not open the campaign: {e}");
            return;
        }
        var view = Views.Load("CampaignScreen.xaml");
        var screen = new CampaignScreen { scroller = view.FindName("LogScroller") as ScrollViewer };
        Session.Said += screen.Refresh;
        screen.Refresh();
        Singleton<MenuSystemViewModel>.Instance.CurrentWindow = new UserControl { Content = view, DataContext = screen };
    }

    void Refresh()
    {
        var c = Session.Commands.Campaign;
        LogText = string.Join("\n", Session.Output.Skip(Math.Max(0, Session.Output.Count - 600)));
        Title = $"SACRED DEFENCE · {c.Theatre.Name.ToUpperInvariant()} · {c.When.ToUpperInvariant()}";
        Battles = c.PendingBattles.Select(z => new BattleRow(z, c.Theatre.Zones[z])).ToList();
        Changed(nameof(LogText));
        Changed(nameof(Title));
        Changed(nameof(Battles));
        Changed(nameof(HasBattles));
        scroller?.ScrollToEnd();
    }

    public sealed class BattleRow
    {
        public string Text { get; }
        public ICommand FightCommand { get; }
        public ICommand AutoCommand { get; }

        public BattleRow(int zone, string name)
        {
            Text = $"Battle in zone {zone + 1}, {name}";
            FightCommand = new DelegateCommand(_ => Session.Run($"fight {zone + 1}"));
            AutoCommand = new DelegateCommand(_ => Session.Run($"auto {zone + 1}"));
        }
    }
}
