using System;
using System.IO;
using osu.Framework.Bindables;
using osu.Game.Rulesets.Mania.UI;

namespace osu.Game.Rulesets.Mania2P
{
    public static class Mania2PScrollConfig
    {
        private static readonly string configPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "osu",
            "mania2p_scroll.ini");

        public static readonly Bindable<ManiaScrollingDirection> LeftDirection = new Bindable<ManiaScrollingDirection>(ManiaScrollingDirection.Down);
        public static readonly Bindable<ManiaScrollingDirection> RightDirection = new Bindable<ManiaScrollingDirection>(ManiaScrollingDirection.Down);
        public static readonly BindableBool ShowScoreboard = new BindableBool(false);

        static Mania2PScrollConfig()
        {
            load();
            LeftDirection.BindValueChanged(_ => save());
            RightDirection.BindValueChanged(_ => save());
            ShowScoreboard.BindValueChanged(_ => save());
        }

        private static void load()
        {
            try
            {
                if (!File.Exists(configPath))
                    return;

                foreach (var raw in File.ReadAllLines(configPath))
                {
                    var parts = raw.Split('=', 2);
                    if (parts.Length != 2) continue;
                    var key = parts[0].Trim();
                    var val = parts[1].Trim();
                    if (key == "Left" && Enum.TryParse<ManiaScrollingDirection>(val, out var l))
                        LeftDirection.Value = l;
                    else if (key == "Right" && Enum.TryParse<ManiaScrollingDirection>(val, out var r))
                        RightDirection.Value = r;
                    else if (key == "ShowScoreboard" && bool.TryParse(val, out var s))
                        ShowScoreboard.Value = s;
                }
            }
            catch
            {
            }
        }

        private static void save()
        {
            try
            {
                var dir = Path.GetDirectoryName(configPath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(configPath, $"Left={LeftDirection.Value}\nRight={RightDirection.Value}\nShowScoreboard={ShowScoreboard.Value}\n");
            }
            catch
            {
            }
        }
    }
}
