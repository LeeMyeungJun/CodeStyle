#if DEVELOPMENT_BUILD || UNITY_EDITOR
#define LOG_DODGE
#endif// DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;

using System;
using System.Collections.Generic;

namespace Project.Dodge
{
    public partial class Simulator
    {
        [Serializable]
        public class BalanceInfo
        {
            [Serializable]
            public class PhaseInfo
            {
                public long durationMs;
                public List<ShootInfo> shoots;

                [NonSerialized] public int phase;
                [NonSerialized] public long startMs;
                [NonSerialized] public long endMs;

                public void Setup(int phase, long startMs, long endMs)
                {
                    this.phase = phase;
                    this.startMs = startMs;
                    this.endMs = endMs;
                }
            }

            [Serializable]
            public class ShootInfo
            {
                public int type;
                public int count;
                public int limit;
                public long waitMs;
                public long delayMs;
                public bool repeat;
                public bool targeting;
            }

            public List<PhaseInfo> phases;
        }

        [SerializeField] BalanceInfo balance;
        public BalanceInfo Balance => this.balance;

        BalanceInfo.PhaseInfo phase;
        public BalanceInfo.PhaseInfo Phase => this.phase;
        public BalanceInfo.PhaseInfo GetPhaseInfo(int phaseNumber) =>
            -1 < phaseNumber && phaseNumber < this.balance?.phases?.Count ? this.balance.phases[phaseNumber] : default;
    }
}
