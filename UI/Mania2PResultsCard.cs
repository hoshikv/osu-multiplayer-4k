using System;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Rulesets.Mania2P.UI
{
    public partial class Mania2PResultsCard : CompositeDrawable
    {
        private static readonly Color4 p1Color = new Color4(56, 189, 248, 255);
        private static readonly Color4 p2Color = new Color4(244, 114, 182, 255);
        private static readonly Color4 winColor = new Color4(74, 222, 128, 255);
        private static readonly Color4 mutedColor = new Color4(148, 163, 184, 255);

        public Mania2PResultsCard(MatchStatsSnapshot stats)
        {
            RelativeSizeAxes = Axes.X;
            AutoSizeAxes = Axes.Y;
            Masking = true;
            CornerRadius = 8;

            var p1 = stats.P1;
            var p2 = stats.P2;
            int diff = p1.Score - p2.Score;

            string bannerText;
            Color4 bannerColor;
            if (diff > 0)
            {
                bannerText = $"PLAYER 1 WINS!  (+{diff:N0})";
                bannerColor = p1Color;
            }
            else if (diff < 0)
            {
                bannerText = $"PLAYER 2 WINS!  (+{-diff:N0})";
                bannerColor = p2Color;
            }
            else
            {
                bannerText = "DRAW!";
                bannerColor = Color4.White;
            }

            InternalChildren = new Drawable[]
            {
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = new Color4(15, 20, 32, 220),
                },
                new FillFlowContainer
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Direction = FillDirection.Vertical,
                    Spacing = new Vector2(0, 6),
                    Padding = new MarginPadding(14),
                    Children = new Drawable[]
                    {
                        new OsuSpriteText
                        {
                            Text = bannerText,
                            Font = OsuFont.Default.With(size: 18, weight: FontWeight.Bold),
                            Colour = bannerColor,
                            Anchor = Anchor.TopCentre,
                            Origin = Anchor.TopCentre,
                        },
                        createHeaderRow(),
                        createStatRow("Score", p1.Score.ToString("N0"), p2.Score.ToString("N0"), p1.Score.CompareTo(p2.Score)),
                        createStatRow("Accuracy", $"{p1.Accuracy:0.00}%", $"{p2.Accuracy:0.00}%", p1.Accuracy.CompareTo(p2.Accuracy)),
                        createStatRow("Max Combo", $"{p1.MaxCombo}x", $"{p2.MaxCombo}x", p1.MaxCombo.CompareTo(p2.MaxCombo)),
                        createStatRow("MAX (300+)", p1.Perfect.ToString(), p2.Perfect.ToString(), p1.Perfect.CompareTo(p2.Perfect)),
                        createStatRow("300 (Great)", p1.Great.ToString(), p2.Great.ToString(), p1.Great.CompareTo(p2.Great)),
                        createStatRow("200 (Good)", p1.Good.ToString(), p2.Good.ToString(), 0),
                        createStatRow("100 (Ok)", p1.Ok.ToString(), p2.Ok.ToString(), 0),
                        createStatRow("50 (Meh)", p1.Meh.ToString(), p2.Meh.ToString(), 0),
                        createStatRow("MISS", p1.Miss.ToString(), p2.Miss.ToString(), p2.Miss.CompareTo(p1.Miss)),
                    },
                },
            };
        }

        private static Drawable createHeaderRow() => new GridContainer
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            RowDimensions = new[] { new Dimension(GridSizeMode.AutoSize) },
            ColumnDimensions = new[]
            {
                new Dimension(GridSizeMode.Relative, 0.35f),
                new Dimension(GridSizeMode.Relative, 0.30f),
                new Dimension(GridSizeMode.Relative, 0.35f),
            },
            Content = new[]
            {
                new Drawable[]
                {
                    new OsuSpriteText
                    {
                        Text = "P1  LEFT 4K",
                        Font = OsuFont.Default.With(size: 13, weight: FontWeight.Bold),
                        Colour = p1Color,
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                    },
                    new OsuSpriteText
                    {
                        Text = "VS",
                        Font = OsuFont.Default.With(size: 12, weight: FontWeight.Bold),
                        Colour = mutedColor,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                    },
                    new OsuSpriteText
                    {
                        Text = "P2  RIGHT 4K",
                        Font = OsuFont.Default.With(size: 13, weight: FontWeight.Bold),
                        Colour = p2Color,
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                    },
                },
            },
        };

        private static Drawable createStatRow(string label, string p1Val, string p2Val, int cmp) => new GridContainer
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            RowDimensions = new[] { new Dimension(GridSizeMode.AutoSize) },
            ColumnDimensions = new[]
            {
                new Dimension(GridSizeMode.Relative, 0.35f),
                new Dimension(GridSizeMode.Relative, 0.30f),
                new Dimension(GridSizeMode.Relative, 0.35f),
            },
            Content = new[]
            {
                new Drawable[]
                {
                    new OsuSpriteText
                    {
                        Text = p1Val,
                        Font = OsuFont.Numeric.With(size: 14, weight: cmp > 0 ? FontWeight.Bold : FontWeight.Regular),
                        Colour = cmp > 0 ? winColor : Color4.White,
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                    },
                    new OsuSpriteText
                    {
                        Text = label,
                        Font = OsuFont.Default.With(size: 13),
                        Colour = mutedColor,
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                    },
                    new OsuSpriteText
                    {
                        Text = p2Val,
                        Font = OsuFont.Numeric.With(size: 14, weight: cmp < 0 ? FontWeight.Bold : FontWeight.Regular),
                        Colour = cmp < 0 ? winColor : Color4.White,
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                    },
                },
            },
        };
    }
}
