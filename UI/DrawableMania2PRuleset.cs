using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Mania;
using osu.Game.Rulesets.Mania.Beatmaps;
using osu.Game.Rulesets.Mania.Objects;
using osu.Game.Rulesets.Mania.UI;
using osu.Game.Rulesets.Mania2P.Mods;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.UI.Scrolling;
using osu.Game.Rulesets.UI.Scrolling.Algorithms;
using osuTK;

namespace osu.Game.Rulesets.Mania2P.UI
{
    public partial class DrawableMania2PRuleset : DrawableManiaRuleset
    {
        private Mania2PScoreOverlay? scoreOverlay;
        private Mania2PStatsTracker? statsTracker;

        public DrawableMania2PRuleset(Ruleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod>? mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            var mirror = Mods?.OfType<Mania2PModMirror>().FirstOrDefault();
            if (mirror != null)
            {
                int p1Total = 0;
                int p2Total = 0;

                foreach (var obj in Beatmap.HitObjects)
                {
                    int weight = obj is HoldNote ? 2 : 1;
                    if (obj.Column < 4)
                        p1Total += weight;
                    else
                        p2Total += weight;
                }

                statsTracker = new Mania2PStatsTracker(p1Total, p2Total);
                Mania2PStatsTracker.LastPlay = statsTracker;

                NewResult += statsTracker.OnNewResult;
                RevertResult += statsTracker.OnRevertResult;

                if (Mania2PScrollConfig.ShowScoreboard.Value)
                {
                    scoreOverlay = new Mania2PScoreOverlay(p1Total, p2Total);
                    Overlays.Add(scoreOverlay);

                    NewResult += scoreOverlay.OnNewResult;
                    RevertResult += scoreOverlay.OnRevertResult;
                }
            }
        }

        protected override void Dispose(bool isDisposing)
        {
            if (statsTracker != null)
            {
                NewResult -= statsTracker.OnNewResult;
                RevertResult -= statsTracker.OnRevertResult;
            }

            if (scoreOverlay != null)
            {
                NewResult -= scoreOverlay.OnNewResult;
                RevertResult -= scoreOverlay.OnRevertResult;
            }

            base.Dispose(isDisposing);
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

        private Mania2PSideOverlay? leftSideOverlay;
        private Mania2PSideOverlay? rightSideOverlay;
        private Mania2PSideOverlay? singleStageOverlay;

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

        protected override void LoadComplete()
        {
            base.LoadComplete();

            hideSharedComboCounters(this);

            if (Definition.Columns == 8)
            {
                DisplayJudgements.Value = false;

                leftSideOverlay = new Mania2PSideOverlay(leftDirection, includeJudgements: true)
                {
                    Depth = float.MinValue,
                };
                rightSideOverlay = new Mania2PSideOverlay(rightDirection, includeJudgements: true)
                {
                    Depth = float.MinValue,
                };

                AddInternal(leftSideOverlay);
                AddInternal(rightSideOverlay);
            }
            else if (Definition.Columns == 4)
            {
                var stageDir = stageFirstColumnIndex < 4 ? leftDirection : rightDirection;
                singleStageOverlay = new Mania2PSideOverlay(stageDir, includeJudgements: false)
                {
                    Anchor = Anchor.TopCentre,
                    Origin = Anchor.TopCentre,
                    Depth = float.MinValue,
                };
                AddInternal(singleStageOverlay);
            }

            NewResult += onStageNewResult;
            RevertResult += onStageRevertResult;
        }

        protected override void Update()
        {
            base.Update();

            if (leftSideOverlay != null && rightSideOverlay != null && Columns.Length >= 8)
            {
                var p0 = Columns[0].ToSpaceOfOtherDrawable(Vector2.Zero, this);
                var p3 = Columns[3].ToSpaceOfOtherDrawable(new Vector2(Columns[3].DrawWidth, 0), this);
                leftSideOverlay.X = (p0.X + p3.X) * 0.5f;

                var p4 = Columns[4].ToSpaceOfOtherDrawable(Vector2.Zero, this);
                var p7 = Columns[7].ToSpaceOfOtherDrawable(new Vector2(Columns[7].DrawWidth, 0), this);
                rightSideOverlay.X = (p4.X + p7.X) * 0.5f;
            }
        }

        private void onStageNewResult(DrawableHitObject judgedObject, JudgementResult result)
        {
            if (result.HitObject is not ManiaHitObject maniaObj)
                return;

            if (leftSideOverlay != null && rightSideOverlay != null)
            {
                if (maniaObj.Column < 4)
                    leftSideOverlay.OnNewResult(judgedObject, result);
                else
                    rightSideOverlay.OnNewResult(judgedObject, result);
            }
            else if (singleStageOverlay != null)
            {
                singleStageOverlay.OnNewResult(judgedObject, result);
            }
        }

        private void onStageRevertResult(JudgementResult result)
        {
            if (result.HitObject is not ManiaHitObject maniaObj)
                return;

            if (leftSideOverlay != null && rightSideOverlay != null)
            {
                if (maniaObj.Column < 4)
                    leftSideOverlay.OnRevertResult(result);
                else
                    rightSideOverlay.OnRevertResult(result);
            }
            else if (singleStageOverlay != null)
            {
                singleStageOverlay.OnRevertResult(result);
            }
        }

        private static readonly PropertyInfo? internalChildrenProp =
            typeof(CompositeDrawable).GetProperty("InternalChildren", BindingFlags.Instance | BindingFlags.NonPublic);

        private static void hideSharedComboCounters(CompositeDrawable root)
        {
            if (internalChildrenProp?.GetValue(root) is not IReadOnlyList<Drawable> children)
                return;

            foreach (var child in children)
            {
                if (child.GetType().Name.Contains("ComboCounter"))
                {
                    child.Alpha = 0;
                    continue;
                }

                if (child is CompositeDrawable composite)
                    hideSharedComboCounters(composite);
            }
        }

        protected override void Dispose(bool isDisposing)
        {
            NewResult -= onStageNewResult;
            RevertResult -= onStageRevertResult;
            base.Dispose(isDisposing);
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
