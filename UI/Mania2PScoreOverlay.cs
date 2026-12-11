using System;
using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Mania.Objects;
using osu.Game.Rulesets.Scoring;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Mania2P.UI
{
    public partial class Mania2PScoreOverlay : CompositeDrawable
    {
        private readonly PlayerScoreState p1State;
        private readonly PlayerScoreState p2State;

        private readonly PlayerScoreCard p1Card;
        private readonly PlayerScoreCard p2Card;

        public Mania2PScoreOverlay(int p1TotalJudgements, int p2TotalJudgements)
        {
            RelativeSizeAxes = Axes.Both;

            p1State = new PlayerScoreState(Math.Max(1, p1TotalJudgements));
            p2State = new PlayerScoreState(Math.Max(1, p2TotalJudgements));

            p1Card = new PlayerScoreCard("P1  LEFT 4K", new Color4(56, 189, 248, 255), Anchor.TopLeft)
            {
                Anchor = Anchor.TopLeft,
                Origin = Anchor.TopLeft,
                Margin = new MarginPadding { Top = 72, Left = 16 },
            };

            p2Card = new PlayerScoreCard("P2  RIGHT 4K", new Color4(244, 114, 182, 255), Anchor.TopRight)
            {
                Anchor = Anchor.TopRight,
                Origin = Anchor.TopRight,
                Margin = new MarginPadding { Top = 72, Right = 16 },
            };

            InternalChildren = new Drawable[]
            {
                p1Card,
                p2Card,
            };

            refreshUI();
        }

        public void OnNewResult(JudgementResult result)
        {
            if (!isTrackableResult(result.Type))
                return;

            int? col = getColumn(result);
            if (!col.HasValue)
                return;

            if (col.Value < 4)
                p1State.Add(result.Type);
            else
                p2State.Add(result.Type);

            Schedule(refreshUI);
        }

        public void OnRevertResult(JudgementResult result)
        {
            if (!isTrackableResult(result.Type))
                return;

            int? col = getColumn(result);
            if (!col.HasValue)
                return;

            if (col.Value < 4)
                p1State.Revert();
            else
                p2State.Revert();

            Schedule(refreshUI);
        }

        private static bool isTrackableResult(HitResult type) => type switch
        {
            HitResult.Perfect or HitResult.Great or HitResult.Good or HitResult.Ok or HitResult.Meh or HitResult.Miss => true,
            _ => false,
        };

        private static int? getColumn(JudgementResult result)
            => result.HitObject is ManiaHitObject maniaObj ? maniaObj.Column : null;

        private void refreshUI()
        {
            int diff = p1State.Score - p2State.Score;
            p1Card.UpdateState(p1State, diff);
            p2Card.UpdateState(p2State, -diff);
        }

        private class PlayerScoreState
        {
            private readonly int maxJudgements;
            private readonly List<HitResult> history = new List<HitResult>();

            public int Perfect { get; private set; }
            public int Great { get; private set; }
            public int Good { get; private set; }
            public int Ok { get; private set; }
            public int Meh { get; private set; }
            public int Miss { get; private set; }
            public int Combo { get; private set; }
            public int MaxCombo { get; private set; }

            public int TotalJudged => history.Count;

            public double Accuracy
            {
                get
                {
                    if (TotalJudged == 0) return 100.0;
                    double earned = Perfect * 305.0 + Great * 300.0 + Good * 200.0 + Ok * 100.0 + Meh * 50.0;
                    double possible = TotalJudged * 305.0;
                    return (earned / possible) * 100.0;
                }
            }

            public int Score
            {
                get
                {
                    if (TotalJudged == 0) return 0;
                    double earned = Perfect * 305.0 + Great * 300.0 + Good * 200.0 + Ok * 100.0 + Meh * 50.0;
                    double maxPossible = Math.Max(maxJudgements, TotalJudged) * 305.0;
                    return (int)Math.Round((earned / maxPossible) * 1_000_000.0);
                }
            }

            public PlayerScoreState(int maxJudgements)
            {
                this.maxJudgements = maxJudgements;
            }

            public void Add(HitResult result)
            {
                history.Add(result);
                applyCounts();
            }

            public void Revert()
            {
                if (history.Count > 0)
                {
                    history.RemoveAt(history.Count - 1);
                    applyCounts();
                }
            }

            private void applyCounts()
            {
                Perfect = Great = Good = Ok = Meh = Miss = 0;
                Combo = MaxCombo = 0;

                foreach (var r in history)
                {
                    switch (r)
                    {
                        case HitResult.Perfect:
                            Perfect++;
                            Combo++;
                            break;
                        case HitResult.Great:
                            Great++;
                            Combo++;
                            break;
                        case HitResult.Good:
                            Good++;
                            Combo++;
                            break;
                        case HitResult.Ok:
                            Ok++;
                            Combo++;
                            break;
                        case HitResult.Meh:
                            Meh++;
                            Combo++;
                            break;
                        case HitResult.Miss:
                            Miss++;
                            Combo = 0;
                            break;
                    }

                    if (Combo > MaxCombo)
                        MaxCombo = Combo;
                }
            }
        }

        private partial class PlayerScoreCard : CompositeDrawable
        {
            private readonly OsuSpriteText scoreText;
            private readonly OsuSpriteText accText;
            private readonly OsuSpriteText comboText;
            private readonly OsuSpriteText diffText;
            private readonly OsuSpriteText countsLine1;
            private readonly OsuSpriteText countsLine2;

            public PlayerScoreCard(string title, Color4 accent, Anchor align)
            {
                Width = 205;
                AutoSizeAxes = Axes.Y;
                Masking = true;
                CornerRadius = 8;

                bool rightAligned = align == Anchor.TopRight;
                var textAnchor = rightAligned ? Anchor.TopRight : Anchor.TopLeft;

                scoreText = new OsuSpriteText
                {
                    Text = "000,000",
                    Font = OsuFont.Numeric.With(size: 26, weight: FontWeight.Bold),
                    Colour = Color4.White,
                    Anchor = textAnchor,
                    Origin = textAnchor,
                };

                accText = new OsuSpriteText
                {
                    Text = "100.00%",
                    Font = OsuFont.Numeric.With(size: 16, weight: FontWeight.SemiBold),
                    Colour = accent,
                    Anchor = textAnchor,
                    Origin = textAnchor,
                };

                comboText = new OsuSpriteText
                {
                    Text = "0x  (Max 0x)",
                    Font = OsuFont.Default.With(size: 14, weight: FontWeight.SemiBold),
                    Colour = new Color4(226, 232, 240, 255),
                    Anchor = textAnchor,
                    Origin = textAnchor,
                };

                diffText = new OsuSpriteText
                {
                    Text = "TIE",
                    Font = OsuFont.Default.With(size: 13, weight: FontWeight.Bold),
                    Colour = new Color4(148, 163, 184, 255),
                    Anchor = textAnchor,
                    Origin = textAnchor,
                };

                countsLine1 = new OsuSpriteText
                {
                    Text = "MAX 0  300 0  200 0",
                    Font = OsuFont.Default.With(size: 12),
                    Colour = new Color4(203, 213, 225, 255),
                    Anchor = textAnchor,
                    Origin = textAnchor,
                };

                countsLine2 = new OsuSpriteText
                {
                    Text = "100 0  50 0  MISS 0",
                    Font = OsuFont.Default.With(size: 12),
                    Colour = new Color4(248, 113, 113, 255),
                    Anchor = textAnchor,
                    Origin = textAnchor,
                };

                InternalChildren = new Drawable[]
                {
                    new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = new Color4(10, 14, 24, 185),
                    },
                    new Box
                    {
                        RelativeSizeAxes = Axes.Y,
                        Width = 4,
                        Anchor = rightAligned ? Anchor.TopRight : Anchor.TopLeft,
                        Origin = rightAligned ? Anchor.TopRight : Anchor.TopLeft,
                        Colour = accent,
                    },
                    new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(0, 3),
                        Padding = new MarginPadding
                        {
                            Top = 8,
                            Bottom = 8,
                            Left = rightAligned ? 10 : 14,
                            Right = rightAligned ? 14 : 10,
                        },
                        Children = new Drawable[]
                        {
                            new OsuSpriteText
                            {
                                Text = title,
                                Font = OsuFont.Default.With(size: 13, weight: FontWeight.Bold),
                                Colour = accent,
                                Anchor = textAnchor,
                                Origin = textAnchor,
                            },
                            scoreText,
                            accText,
                            comboText,
                            diffText,
                            countsLine1,
                            countsLine2,
                        },
                    },
                };
            }

            public void UpdateState(PlayerScoreState state, int scoreDiff)
            {
                scoreText.Text = state.Score.ToString("N0");
                accText.Text = $"{state.Accuracy:0.00}%";
                comboText.Text = $"{state.Combo}x  (Max {state.MaxCombo}x)";

                if (scoreDiff > 0)
                {
                    diffText.Text = $"+{scoreDiff:N0} LEAD";
                    diffText.Colour = new Color4(74, 222, 128, 255);
                }
                else if (scoreDiff < 0)
                {
                    diffText.Text = $"{scoreDiff:N0}";
                    diffText.Colour = new Color4(248, 113, 113, 255);
                }
                else
                {
                    diffText.Text = "TIE";
                    diffText.Colour = new Color4(148, 163, 184, 255);
                }

                countsLine1.Text = $"MAX {state.Perfect}  300 {state.Great}  200 {state.Good}";
                countsLine2.Text = $"100 {state.Ok}  50 {state.Meh}  MISS {state.Miss}";
            }
        }
    }
}
