using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Mania.UI;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.UI;
using osu.Game.Rulesets.UI.Scrolling;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Mania2P.UI
{
    internal partial class Mania2PSideOverlay : CompositeDrawable
    {
        private readonly ScrollingDirection direction;
        private readonly bool includeJudgements;
        private readonly List<HitResult> history = new List<HitResult>();

        private JudgementPooler<DrawableManiaJudgement>? judgementPooler;
        private JudgementContainer<DrawableManiaJudgement>? judgements;
        private OsuSpriteText comboText = null!;

        public Mania2PSideOverlay(ScrollingDirection direction, bool includeJudgements)
        {
            this.direction = direction;
            this.includeJudgements = includeJudgements;

            RelativeSizeAxes = Axes.Y;
            Width = 280;
            Origin = Anchor.TopCentre;
        }

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        {
            var deps = new DependencyContainer(base.CreateChildDependencies(parent));
            var parentInfo = parent.Get<IScrollingInfo>();
            deps.CacheAs<IScrollingInfo>(new OverriddenDirectionScrollingInfo(parentInfo, direction));
            return deps;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            bool isDown = direction == ScrollingDirection.Down;

            comboText = new OsuSpriteText
            {
                Text = string.Empty,
                Font = OsuFont.Numeric.With(size: 36, weight: FontWeight.Bold),
                Colour = Color4.White,
                Anchor = isDown ? Anchor.TopCentre : Anchor.BottomCentre,
                Origin = Anchor.Centre,
                RelativePositionAxes = Axes.Y,
                Y = isDown ? 0.20f : -0.20f,
                Alpha = 0,
            };

            if (includeJudgements)
            {
                judgementPooler = new JudgementPooler<DrawableManiaJudgement>(new[]
                {
                    HitResult.Perfect,
                    HitResult.Great,
                    HitResult.Good,
                    HitResult.Ok,
                    HitResult.Meh,
                    HitResult.Miss,
                });

                judgements = new JudgementContainer<DrawableManiaJudgement>
                {
                    RelativeSizeAxes = Axes.Both,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                };

                InternalChildren = new Drawable[]
                {
                    judgementPooler,
                    judgements,
                    comboText,
                };
            }
            else
            {
                InternalChildren = new Drawable[]
                {
                    comboText,
                };
            }
        }

        public void OnNewResult(DrawableHitObject judgedObject, JudgementResult result)
        {
            if (!result.HasResult)
                return;

            if (includeJudgements && judgements != null && judgementPooler != null && isJudgementDisplayable(result.Type))
            {
                var drawableJudgement = judgementPooler.Get(result.Type, j => j.Apply(result, judgedObject));
                if (drawableJudgement != null)
                {
                    judgements.Clear(false);
                    judgements.Add(drawableJudgement);
                }
            }

            if (isComboResult(result.Type))
            {
                history.Add(result.Type);
                updateComboDisplay(pop: true);
            }
        }

        public void OnRevertResult(JudgementResult result)
        {
            if (isComboResult(result.Type) && history.Count > 0)
            {
                history.RemoveAt(history.Count - 1);
                updateComboDisplay(pop: false);
            }
        }

        private void updateComboDisplay(bool pop)
        {
            int combo = 0;
            foreach (var r in history)
            {
                if (r == HitResult.Miss)
                    combo = 0;
                else
                    combo++;
            }

            Schedule(() =>
            {
                if (combo <= 0)
                {
                    comboText.FadeOut(100);
                    comboText.Text = string.Empty;
                    return;
                }

                comboText.Text = combo.ToString();
                comboText.Alpha = 1;
                if (pop)
                {
                    comboText.ScaleTo(1.22f).ScaleTo(1.0f, 120, Easing.OutQuint);
                }
            });
        }

        private static bool isJudgementDisplayable(HitResult type) => type switch
        {
            HitResult.Perfect or HitResult.Great or HitResult.Good or HitResult.Ok or HitResult.Meh or HitResult.Miss => true,
            _ => false,
        };

        private static bool isComboResult(HitResult type) => type switch
        {
            HitResult.Perfect or HitResult.Great or HitResult.Good or HitResult.Ok or HitResult.Meh or HitResult.Miss => true,
            _ => false,
        };
    }
}
