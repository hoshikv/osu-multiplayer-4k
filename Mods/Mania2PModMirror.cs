using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Bindables;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Configuration;
using osu.Game.Rulesets.Mania.Beatmaps;
using osu.Game.Rulesets.Mania.Mods;
using osu.Game.Rulesets.Mania.Objects;
using osu.Game.Rulesets.Mania.UI;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.Mania2P.Mods
{
    public enum ScrollDirectionOption
    {
        FollowSettings,
        Down,
        Up,
    }

    public class Mania2PModMirror : Mod, IApplicableToBeatmapConverter, IApplicableAfterBeatmapConversion
    {
        public override string Name => "2P Identical (4K+4K)";
        public override string Acronym => "2P";
        public override LocalisableString Description => "Automatically converts any beatmap to 4K and duplicates every note identically to Left 4K & Right 4K (8K).";
        public override ModType Type => ModType.Conversion;
        public override bool Ranked => false;
        public override IconUsage? Icon => FontAwesome.Solid.Users;

        public override Type[] IncompatibleMods => new[]
        {
            typeof(ManiaModDualStages),
            typeof(ManiaModKey1),
            typeof(ManiaModKey2),
            typeof(ManiaModKey3),
            typeof(ManiaModKey4),
            typeof(ManiaModKey5),
            typeof(ManiaModKey6),
            typeof(ManiaModKey7),
            typeof(ManiaModKey8),
            typeof(ManiaModKey9),
        };

        [SettingSource("Left 4K Scroll (Player 1)", "Follow Ruleset Settings (FollowSettings), Down (Downscroll), or Up (Upscroll).")]
        public Bindable<ScrollDirectionOption> LeftScrollDirection { get; } = new Bindable<ScrollDirectionOption>(ScrollDirectionOption.FollowSettings);

        [SettingSource("Right 4K Scroll (Player 2)", "Follow Ruleset Settings (FollowSettings), Down (Downscroll), or Up (Upscroll).")]
        public Bindable<ScrollDirectionOption> RightScrollDirection { get; } = new Bindable<ScrollDirectionOption>(ScrollDirectionOption.FollowSettings);

        [SettingSource("Native Dual Stages (4K+4K)", "Split into two native 4K stages (uses 4K skin) instead of a single 8K stage (uses 8K-Split skin).")]
        public BindableBool NativeDualStages { get; } = new BindableBool(false);

        public void ApplyToBeatmapConverter(IBeatmapConverter beatmapConverter)
        {
            if (beatmapConverter is ManiaBeatmapConverter maniaConverter)
            {
                maniaConverter.TargetColumns = 4;
                maniaConverter.Dual = false;
            }
        }

        public void ApplyToBeatmap(IBeatmap beatmap)
        {
            if (beatmap is not ManiaBeatmap maniaBeatmap)
                return;

            const int halfCols = 4;

            maniaBeatmap.Stages.Clear();
            if (NativeDualStages.Value)
            {
                maniaBeatmap.Stages.Add(new StageDefinition(halfCols));
                maniaBeatmap.Stages.Add(new StageDefinition(halfCols));
            }
            else
            {
                maniaBeatmap.Stages.Add(new StageDefinition(halfCols * 2));
            }

            var mirroredObjects = new List<ManiaHitObject>(maniaBeatmap.HitObjects.Count);

            foreach (var obj in maniaBeatmap.HitObjects)
            {
                int col = ((obj.Column % halfCols) + halfCols) % halfCols;
                obj.Column = col;

                switch (obj)
                {
                    case HoldNote hold:
                        var holdClone = new HoldNote
                        {
                            StartTime = hold.StartTime,
                            Duration = hold.Duration,
                            Column = col + halfCols,
                            Samples = new List<HitSampleInfo>(hold.Samples),
                            NodeSamples = hold.NodeSamples
                                .Select(s => (IList<HitSampleInfo>)new List<HitSampleInfo>(s))
                                .ToList(),
                        };
                        mirroredObjects.Add(holdClone);
                        break;

                    case Note note:
                        var noteClone = new Note
                        {
                            StartTime = note.StartTime,
                            Column = col + halfCols,
                            Samples = new List<HitSampleInfo>(note.Samples),
                        };
                        mirroredObjects.Add(noteClone);
                        break;
                }
            }

            maniaBeatmap.HitObjects.AddRange(mirroredObjects);
            maniaBeatmap.HitObjects.Sort((a, b) =>
            {
                int cmp = a.StartTime.CompareTo(b.StartTime);
                return cmp != 0 ? cmp : a.Column.CompareTo(b.Column);
            });
        }
    }
}
