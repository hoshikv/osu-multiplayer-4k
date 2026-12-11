using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Localisation;
using osu.Game.Beatmaps;
using osu.Game.Configuration;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Mania;
using osu.Game.Rulesets.Mania.Configuration;
using osu.Game.Rulesets.Mania.Difficulty;
using osu.Game.Rulesets.Mania.UI;
using osu.Game.Rulesets.Mania2P.Mods;
using osu.Game.Rulesets.Mania2P.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.UI;
using osu.Game.Scoring;
using osu.Game.Screens.Ranking.Statistics;
using osu.Game.Skinning;
using osuTK;

namespace osu.Game.Rulesets.Mania2P
{
    public class Mania2PRuleset : Ruleset
    {
        private readonly ManiaRuleset inner = new ManiaRuleset();

        public override string Description => "osu!mania 2P";
        public override string ShortName => "mania2p";
        public override string PlayingVerb => "Smashing 2P keys";
        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;

        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod>? mods = null)
            => new DrawableMania2PRuleset(this, beatmap, mods);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap)
            => inner.CreateBeatmapConverter(beatmap);

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap)
            => new ManiaDifficultyCalculator(RulesetInfo, beatmap);

        public override ScoreProcessor CreateScoreProcessor()
            => inner.CreateScoreProcessor();

        public override HealthProcessor CreateHealthProcessor(double drainStartTime)
            => inner.CreateHealthProcessor(drainStartTime);

        public override ISkin? CreateSkinTransformer(ISkin skin, IBeatmap beatmap)
            => inner.CreateSkinTransformer(skin, beatmap);

        public override IRulesetConfigManager CreateConfig(SettingsStore? settings)
            => new ManiaRulesetConfigManager(settings, RulesetInfo);

        public override RulesetSettingsSubsection CreateSettings()
            => new Mania2PSettingsSubsection(this);

        public override Drawable CreateIcon() => new SpriteIcon
        {
            Icon = FontAwesome.Solid.Users,
            Size = new Vector2(20),
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
        };

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            var baseMods = inner.GetModsFor(type);
            if (type == ModType.Conversion)
                return new Mod[] { new Mania2PModMirror() }.Concat(baseMods);

            return baseMods;
        }

        public override IEnumerable<int> AvailableVariants => inner.AvailableVariants;
        public override LocalisableString VariantDescription => inner.VariantDescription;
        public override LocalisableString GetVariantName(int variant) => inner.GetVariantName(variant);
        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => inner.GetDefaultKeyBindings(variant);
        public override IEnumerable<HitResult> GetValidHitResults() => inner.GetValidHitResults();

        public override StatisticItem[] CreateStatisticsForScore(ScoreInfo score, IBeatmap playableBeatmap)
        {
            var baseStats = inner.CreateStatisticsForScore(score, playableBeatmap);
            var lastPlay = Mania2PStatsTracker.LastPlay;
            if (lastPlay != null)
            {
                var snapshot = lastPlay.GetSnapshot();
                if (snapshot.HasData)
                {
                    var item = new StatisticItem("2P Match Results (P1 vs P2)", () => new Mania2PResultsCard(snapshot), requiresHitEvents: false);
                    return new[] { item }.Concat(baseStats).ToArray();
                }
            }

            return baseStats;
        }

        public override int GetVariantForBeatmap(IBeatmapInfo beatmapInfo, IReadOnlyList<Mod>? mods = null)
        {
            var mirror = mods?.OfType<Mania2PModMirror>().FirstOrDefault();
            if (mirror != null)
                return (int)(mirror.NativeDualStages.Value ? PlayfieldType.Dual : PlayfieldType.Single) + 8;

            return inner.GetVariantForBeatmap(beatmapInfo, mods);
        }

        private partial class Mania2PSettingsSubsection : RulesetSettingsSubsection
        {
            protected override LocalisableString Header => "osu!mania 2P";

            public Mania2PSettingsSubsection(Ruleset ruleset)
                : base(ruleset)
            {
            }

            [BackgroundDependencyLoader]
            private void load()
            {
                var config = (ManiaRulesetConfigManager)Config;
                Children = new Drawable[]
                {
                    new SettingsEnumDropdown<ManiaScrollingDirection>
                    {
                        LabelText = "Left 4K Scroll (Player 1)",
                        Current = Mania2PScrollConfig.LeftDirection,
                    },
                    new SettingsEnumDropdown<ManiaScrollingDirection>
                    {
                        LabelText = "Right 4K Scroll (Player 2)",
                        Current = Mania2PScrollConfig.RightDirection,
                    },
                    new SettingsCheckbox
                    {
                        LabelText = "Show 2P Scoreboard (Left & Right)",
                        Current = Mania2PScrollConfig.ShowScoreboard,
                    },
                    new SettingsSlider<double>
                    {
                        LabelText = "Scroll speed",
                        Current = config.GetBindable<double>(ManiaRulesetSetting.ScrollSpeed),
                        KeyboardStep = 1,
                    },
                };
            }
        }
    }
}
