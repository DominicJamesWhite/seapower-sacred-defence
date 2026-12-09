using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;
using SeaPower;
using SeapowerUI;

namespace SacredDefence.Mod;

/// <summary>The bar across the top of our campaign map, and the campaign log below it.</summary>
static class MapPanel
{
    public sealed class Model : Observable
    {
        public string Status { get; private set; } = "";
        public string Message { get; private set; } = "Select one of your forces, then right-click the zone it should go to.";
        public string NextText { get; private set; } = "NEXT MONTH";
        public bool ShowLog { get; private set; }
        public List<string> LogLines { get; private set; } = new List<string>();

        public ICommand BackCommand { get; } = new DelegateCommand(_ => MapSession.Close());
        public ICommand NextCommand { get; }
        public ICommand LogCommand { get; }

        public Model()
        {
            NextCommand = new DelegateCommand(_ => Next());
            LogCommand = new DelegateCommand(_ =>
            {
                ShowLog = !ShowLog;
                Changed(nameof(ShowLog));
            });
            Refresh();
        }

        /// <summary>
        /// Ends the month, or the day in war. A day with battles stops for them; until battles can be fought from the
        /// map, they are settled at once.
        /// </summary>
        void Next()
        {
            var c = Session.Commands.Campaign;
            int logBefore = c.Log.Count;
            Session.Answer("next");
            if (c.PendingBattles.Count > 0) Session.Answer("auto");
            var news = c.Log.Skip(logBefore).Select(Plain).ToList();
            Show(news.Count == 0 ? $"{c.When}. Nothing to report." : string.Join("\n", news.Skip(Math.Max(0, news.Count - 4))));
            MapSession.Sync();
        }

        /// <summary>A log entry without its date, which the status line already shows.</summary>
        static string Plain(string entry)
        {
            int colon = entry.IndexOf(": ", StringComparison.Ordinal);
            return colon > 0 && colon < 30 ? entry.Substring(colon + 2) : entry;
        }

        internal void Show(string text)
        {
            Message = text;
            Changed(nameof(Message));
            Refresh();
        }

        internal void Refresh()
        {
            var c = Session.Commands?.Campaign;
            if (c == null) return;
            Status = $"{c.When}   Money {Campaign.Money(c.Player.Treasury)}   Budget {Campaign.Money(c.PlayerBudget)} a year   Support for the navy {c.Support:P0}";
            NextText = c.Phase == Phase.Peace ? "NEXT MONTH" : c.Phase == Phase.Over ? "CAMPAIGN OVER" : "NEXT DAY";
            LogLines = c.Log.Skip(Math.Max(0, c.Log.Count - 40)).Reverse().ToList();
            Changed(nameof(Status));
            Changed(nameof(NextText));
            Changed(nameof(LogLines));
        }
    }
}
