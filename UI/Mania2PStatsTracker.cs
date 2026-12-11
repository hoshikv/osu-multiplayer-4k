using System;
using System.Collections.Generic;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Mania.Objects;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Mania2P.UI
{
    public readonly struct PlayerStatsSnapshot
    {
        public int Score { get; init; }
        public double Accuracy { get; init; }
        public int Combo { get; init; }
        public int MaxCombo { get; init; }
        public int Perfect { get; init; }
        public int Great { get; init; }
        public int Good { get; init; }
        public int Ok { get; init; }
        public int Meh { get; init; }
        public int Miss { get; init; }
        public int TotalJudged { get; init; }
    }

    public readonly struct MatchStatsSnapshot
    {
        public PlayerStatsSnapshot P1 { get; init; }
        public PlayerStatsSnapshot P2 { get; init; }
        public bool HasData => P1.TotalJudged > 0 || P2.TotalJudged > 0;
    }

    public class Mania2PStatsTracker
    {
        public static Mania2PStatsTracker? LastPlay { get; set; }

        private readonly SideCounter p1;
        private readonly SideCounter p2;

        public Mania2PStatsTracker(int p1MaxJudgements, int p2MaxJudgements)
        {
            p1 = new SideCounter(Math.Max(1, p1MaxJudgements));
            p2 = new SideCounter(Math.Max(1, p2MaxJudgements));
        }

        public void OnNewResult(JudgementResult result)
        {
            if (!isTrackable(result.Type) || result.HitObject is not ManiaHitObject maniaObj)
                return;

            if (maniaObj.Column < 4)
                p1.Add(result.Type);
            else
                p2.Add(result.Type);
        }

        public void OnRevertResult(JudgementResult result)
        {
            if (!isTrackable(result.Type) || result.HitObject is not ManiaHitObject maniaObj)
                return;

            if (maniaObj.Column < 4)
                p1.Revert();
            else
                p2.Revert();
        }

        public MatchStatsSnapshot GetSnapshot() => new MatchStatsSnapshot
        {
            P1 = p1.ToSnapshot(),
            P2 = p2.ToSnapshot(),
        };

        private static bool isTrackable(HitResult type) => type switch
        {
            HitResult.Perfect or HitResult.Great or HitResult.Good or HitResult.Ok or HitResult.Meh or HitResult.Miss => true,
            _ => false,
        };

        private class SideCounter
        {
            private readonly int maxJudgements;
            private readonly List<HitResult> history = new List<HitResult>();

            public SideCounter(int maxJudgements)
            {
                this.maxJudgements = maxJudgements;
            }

            public void Add(HitResult r) => history.Add(r);

            public void Revert()
            {
                if (history.Count > 0)
                    history.RemoveAt(history.Count - 1);
            }

            public PlayerStatsSnapshot ToSnapshot()
            {
                int perfect = 0, great = 0, good = 0, ok = 0, meh = 0, miss = 0;
                int combo = 0, maxCombo = 0;

                foreach (var r in history)
                {
                    switch (r)
                    {
                        case HitResult.Perfect: perfect++; combo++; break;
                        case HitResult.Great: great++; combo++; break;
                        case HitResult.Good: good++; combo++; break;
                        case HitResult.Ok: ok++; combo++; break;
                        case HitResult.Meh: meh++; combo++; break;
                        case HitResult.Miss: miss++; combo = 0; break;
                    }

                    if (combo > maxCombo)
                        maxCombo = combo;
                }

                int total = history.Count;
                double earned = perfect * 305.0 + great * 300.0 + good * 200.0 + ok * 100.0 + meh * 50.0;
                double acc = total == 0 ? 100.0 : (earned / (total * 305.0)) * 100.0;
                int score = total == 0 ? 0 : (int)Math.Round((earned / (Math.Max(maxJudgements, total) * 305.0)) * 1_000_000.0);

                return new PlayerStatsSnapshot
                {
                    Score = score,
                    Accuracy = acc,
                    Combo = combo,
                    MaxCombo = maxCombo,
                    Perfect = perfect,
                    Great = great,
                    Good = good,
                    Ok = ok,
                    Meh = meh,
                    Miss = miss,
                    TotalJudged = total,
                };
            }
        }
    }
}
