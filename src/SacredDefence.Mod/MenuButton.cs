using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Windows.Input;
using Noesis;
using SeaPower;
using SeapowerUI;
using SeapowerUI.ViewModels;
using UnityEngine;

namespace SacredDefence.Mod;

/// <summary>
/// The main menu's SACRED DEFENCE entry: its title, then CONTINUE and NEW CAMPAIGN as the game's menu buttons, at the right edge of the screen below the middle, added to the menu's root
/// panel. It shows only while the main menu is the menu's window. Each return to the menu builds a new menu, so the
/// button is attached again to whichever root the menu has.
/// </summary>
public class MenuButton : MonoBehaviour
{
    const float CheckSeconds = 0.25f;
    const float DesignHeight = 1080f;

    readonly Model model = new Model();
    FrameworkElement button;
    FrameworkElement attachedTo;
    float nextCheck;
    bool failed;

    internal static bool AtMainMenu =>
        Singleton<MenuSystemViewModel>.InstanceExists(false) && !Singleton<MissionManager>.InstanceExists(false);

    void Update()
    {
        if (failed || Time.realtimeSinceStartup < nextCheck) return;
        nextCheck = Time.realtimeSinceStartup + CheckSeconds;
        try { CommissionScreen.Poll?.Invoke(); }
        catch (Exception e)
        {
            CommissionScreen.Poll = null;
            Entry.Log.LogError($"Unit reference: {e}");
        }
        try { Tick(); }
        catch (Exception e)
        {
            failed = true;
            Entry.Log.LogError($"Main menu button disabled: {e}");
        }
    }

    void Tick()
    {
        if (!AtMainMenu)
        {
            button = attachedTo = null;
            return;
        }
        var menu = Singleton<MenuSystemViewModel>.Instance;
        var root = menu.RootControl;
        if (root == null) return;
        if (attachedTo != root || button == null || button.Parent == null) { Attach(root); model.Refresh(); }
        if (button == null) return;

        model.Lapse();
        bool show = menu.CurrentWindow is MainMenuView;
        button.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        if (!show) return;
        Scale(menu, root);
    }

    void Attach(FrameworkElement root)
    {
        var host = HostPanel(root);
        if (host == null) return;
        button = Views.Load("MenuButton.xaml");
        button.DataContext = model;
        Grid.SetRowSpan(button, 99);
        Grid.SetColumnSpan(button, 99);
        host.Children.Add(button);
        attachedTo = root;
    }

    static Panel HostPanel(FrameworkElement root)
    {
        var queue = new Queue<DependencyObject>();
        queue.Enqueue(root);
        for (int visited = 0; queue.Count > 0 && visited < 512; visited++)
        {
            var node = queue.Dequeue();
            if (node is Panel panel) return panel;
            int children = VisualTreeHelper.GetChildrenCount(node);
            for (int i = 0; i < children; i++) queue.Enqueue(VisualTreeHelper.GetChild(node, i));
        }
        return null;
    }

    /// <summary>Laid out at 1080p, scaled as the menu scales its pages.</summary>
    void Scale(MenuSystemViewModel menu, FrameworkElement root)
    {
        float view = root.ActualWidth > 0f && Screen.width > 0 ? root.ActualWidth / Screen.width : 1f;
        float scale = menu.ScaleValueY * view;
        if (scale <= 0.2f || scale >= 6f) scale = Screen.height / DesignHeight;
        if (button.LayoutTransform is ScaleTransform current && Math.Abs(current.ScaleX - scale) < 0.005f) return;
        button.LayoutTransform = new ScaleTransform(scale, scale);
    }

    public sealed class Model : Observable
    {
        /// <summary>CONTINUE loads the saved campaign. It is greyed out when there is none.</summary>
        public ICommand ContinueCommand { get; } = new DelegateCommand(_ => Play(Session.Open));
        public bool CanContinue => Session.HasSave;

        /// <summary>NEW CAMPAIGN opens the setup screen. It asks in the game's message box first if a campaign is saved, since
        /// starting one ends it. If that box will not open, the button asks to be pressed again within a few seconds instead.</summary>
        public ICommand NewCommand { get; }
        public string NewText => confirming && Time.realtimeSinceStartup - askedAt < 5f ? "PRESS AGAIN TO START OVER" : "NEW CAMPAIGN";

        /// <summary>Reads again whether a saved campaign exists, each time the main menu shows.</summary>
        internal void Refresh() => Changed(nameof(CanContinue));
        bool confirming;
        float askedAt;

        public Model()
        {
            NewCommand = new DelegateCommand(_ =>
            {
                if (confirming && Time.realtimeSinceStartup - askedAt < 5f)
                {
                    confirming = false;
                    Changed(nameof(NewText));
                    Start();
                    return;
                }
                if (!Session.HasSave) { Start(); return; }
                if (GameAsk(MainMenuView.Instance, "Start a new campaign? The saved campaign will be lost.", Start)) return;
                confirming = true;
                askedAt = Time.realtimeSinceStartup;
                Changed(nameof(NewText));
            });
        }

        /// <summary>Opens the setup screen, where START begins the new campaign.</summary>
        static void Start()
        {
            try { SetupScreen.Show(); }
            catch (Exception e) { Entry.Log.LogError($"Setup screen: {e}"); }
        }

        /// <summary>Opens the campaign, saved or new, and loads it as its tactical mission.</summary>
        static void Play(Action open)
        {
            try
            {
                open();
                // A campaign left before its starting navy was commissioned goes back to that page.
                if (Session.Commands.Campaign.Commissioning)
                    CommissionScreen.Show(Session.Commands.Campaign, Singleton<MenuSystemViewModel>.Instance.CurrentWindow);
                else BattleMission.LaunchCampaign(Session.Commands.Campaign);
            }
            catch (Exception e) { Entry.Log.LogError($"Campaign: {e}"); }
        }

        /// <summary>Puts the button's words back once the fallback question has lapsed.</summary>
        internal void Lapse()
        {
            if (confirming && Time.realtimeSinceStartup - askedAt >= 5f)
            {
                confirming = false;
                Changed(nameof(NewText));
            }
        }
    }

    /// <summary>Asks in the game's own message box, with its OK and Cancel, as the game asks before a merge. False if the
    /// box could not be opened. The box's type is internal to the game, so it is made by name.</summary>
    internal static bool GameAsk(UIElement host, string message, Action yes)
    {
        try
        {
            var type = AccessTools.TypeByName("SeapowerUI.ViewModels.MessageBoxViewModel");
            if (type == null || host == null) return false;
            object box = Activator.CreateInstance(type, true);
            void Close() => WindowHostCommands.CloseWindowCommand.Execute(box, host);
            var t = Traverse.Create(box);
            t.Property("Message").SetValue(message);
            t.Property("AcknowledgeCommand").SetValue(new DelegateCommand(_ => { Close(); try { yes(); } catch (Exception e) { Entry.Log.LogError($"Main menu, a question: {e}"); } }));
            t.Property("CancelCommand").SetValue(new DelegateCommand(_ => Close()));
            WindowHostCommands.OpenWindowCommand.Execute(box, host);
            return true;
        }
        catch (Exception e)
        {
            Entry.Log.LogWarning($"Main menu: the game's message box did not open: {e.Message}");
            return false;
        }
    }
}
