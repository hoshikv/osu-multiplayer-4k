using System.Collections.Generic;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Mania;
using osu.Game.Rulesets.Mania.Beatmaps;
using osu.Game.Rulesets.Mania.UI;
using osu.Game.Rulesets.Mania2P.Mods;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.UI.Scrolling;
using osu.Game.Rulesets.UI.Scrolling.Algorithms;

namespace osu.Game.Rulesets.Mania2P.UI
{
    public partial class DrawableMania2PRuleset : DrawableManiaRuleset
    {
        public DrawableMania2PRuleset(Ruleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod>? mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        private static ScrollingDirection resolveDirection(ScrollDirectionOption opt, ManiaScrollingDirection fallback) => opt switch
        {
            ScrollDirectionOption.Up => ScrollingDirection.Up,
            ScrollDirectionOption.Down => ScrollingDirection.Down,
            _ => fallback == ManiaScrollingDirection.Up ? ScrollingDirection.Up : ScrollingDirection.Down,
        };

        protected override Playfield CreatePlayfield()
        {
            var mirror = Mods?.OfType<Mania2PModMirror>().FirstOrDefault();
            if (mirror != null)
            {
                Mania2PPlayfield.ActiveLeftDirection = resolveDirection(mirror.LeftScrollDirection.Value, Mania2PScrollConfig.LeftDirection.Value);
                Mania2PPlayfield.ActiveRightDirection = resolveDirection(mirror.RightScrollDirection.Value, Mania2PScrollConfig.RightDirection.Value);
                return new Mania2PPlayfield(Beatmap.Stages);
            }

            return base.CreatePlayfield();
        }
    }

    internal partial class Mania2PPlayfield : ManiaPlayfield
    {
        internal static ScrollingDirection ActiveLeftDirection = ScrollingDirection.Down;
        internal static ScrollingDirection ActiveRightDirection = ScrollingDirection.Down;

        public Mania2PPlayfield(List<StageDefinition> stageDefinitions)
            : base(stageDefinitions)
        {
        }

        protected override Stage CreateStage(int firstColumnIndex, StageDefinition stageDefinition, ref ManiaAction columnAction)
            => new Mania2PStage(firstColumnIndex, stageDefinition, ref columnAction);
    }

    internal partial class Mania2PStage : Stage
    {
        private readonly int stageFirstColumnIndex;
        private readonly ScrollingDirection leftDirection;
        private readonly ScrollingDirection rightDirection;

        public Mania2PStage(int firstColumnIndex, StageDefinition definition, ref ManiaAction columnStartAction)
            : base(firstColumnIndex, definition, ref columnStartAction)
        {
            stageFirstColumnIndex = firstColumnIndex;
            leftDirection = Mania2PPlayfield.ActiveLeftDirection;
            rightDirection = Mania2PPlayfield.ActiveRightDirection;
        }

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        {
            var deps = new DependencyContainer(base.CreateChildDependencies(parent));
            if (Definition.Columns <= 4)
            {
                var parentInfo = parent.Get<IScrollingInfo>();
                var stageDir = stageFirstColumnIndex < 4 ? leftDirection : rightDirection;
                deps.CacheAs<IScrollingInfo>(new OverriddenDirectionScrollingInfo(parentInfo, stageDir));
            }
            return deps;
        }

        protected override Column CreateColumn(int index, bool isSpecial)
        {
            var dir = index < 4 ? Mania2PPlayfield.ActiveLeftDirection : Mania2PPlayfield.ActiveRightDirection;
            return new Mania2PColumn(index, isSpecial, dir);
        }
    }

    internal partial class Mania2PColumn : Column
    {
        private readonly ScrollingDirection direction;

        public Mania2PColumn(int index, bool isSpecial, ScrollingDirection direction)
            : base(index, isSpecial)
        {
            this.direction = direction;
        }

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        {
            var deps = new DependencyContainer(base.CreateChildDependencies(parent));
            var parentInfo = parent.Get<IScrollingInfo>();
            deps.CacheAs<IScrollingInfo>(new OverriddenDirectionScrollingInfo(parentInfo, direction));
            return deps;
        }
    }

    internal class OverriddenDirectionScrollingInfo : IScrollingInfo
    {
        public IBindable<ScrollingDirection> Direction { get; }
        public IBindable<double> TimeRange { get; }
        public IBindable<IScrollAlgorithm> Algorithm { get; }

        public OverriddenDirectionScrollingInfo(IScrollingInfo parent, ScrollingDirection direction)
        {
            Direction = new Bindable<ScrollingDirection>(direction);
            TimeRange = parent.TimeRange;
            Algorithm = parent.Algorithm;
        }
    }
}
