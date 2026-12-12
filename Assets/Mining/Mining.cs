using System;
using System.Collections.Generic;

namespace Dream.Mining
{
    public readonly struct Part
    {
        public readonly double Value, Weight;
        public Part(double value, double weight = 1)
        {
            Value = value;
            Weight = weight;
        }
    }

    public readonly struct PropertyRoll
    {
        public readonly double Mean, SD, Penalty, Bonus, Noise, Value;
        public readonly int Seed;

        public PropertyRoll(int seed, double skill, double bonus, params Part[] parts)
        {
            if (!(skill >= 0 && skill <= 1) || parts.Length == 0 ||
                double.IsNaN(bonus) || double.IsInfinity(bonus))
                throw new ArgumentException("Invalid production parameters");

            double total = 0, sum = 0, variance = 0;
            foreach (var p in parts)
            {
                if (!(p.Weight > 0 && p.Weight <= int.MaxValue && p.Value >= 0 && p.Value <= 100))
                    throw new ArgumentException("Invalid material input");
                total += p.Weight;
                sum += p.Value * p.Weight;
            }
            Mean = sum / total;
            foreach (var p in parts)
                variance += p.Weight * (p.Value - Mean) * (p.Value - Mean);
            SD = Math.Sqrt(variance / total);
            Penalty = .1 * SD * (1 - skill);
            Seed = seed;
            Bonus = bonus;
            var random = new Random(seed);
            double normal = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble()))
                * Math.Cos(2 * Math.PI * random.NextDouble());
            Noise = normal * (8 - 7 * skill);
            Value = Math.Max(0, Math.Min(100, Mean - Penalty + Bonus + Noise));
        }

        public override string ToString() =>
            $"seed={Seed} mean={Mean:R} sd={SD:R} penalty={Penalty:R} bonus={Bonus:R} noise={Noise:R} result={Value:R}";
    }

    public sealed class IronBatch
    {
        public int Region, Site, Outing, Quantity;
        public double Accuracy, ToolBonus, AttributeBonus;
        public PropertyRoll Quality, Purity;
    }

    public sealed class Miner
    {
        public int Level, XP, Gathering, GlobalSP, UsedCapacity;
        public int Capacity = 300;
        public double Perception;
        public bool Tuned;
        public bool PreciseExtraction;
        public readonly List<IronBatch> Inventory = new List<IronBatch>();

        public double Skill => Math.Min(1, Level / 100.0);
        public double Glow => Math.Min(1, .06 + Skill + Perception * .01);

        internal void Learn(double accuracy)
        {
            if (accuracy >= .85) PreciseExtraction = true;
            if (UsedCapacity >= Capacity || Level >= 100) return;
            XP += 20 + (int)(accuracy * 10);
            if (Level >= 50 && Perception >= 10) XP += 5;
            if (Level == 24 && !PreciseExtraction) XP = Math.Min(100, XP);
            else if (XP >= 100)
            {
                XP -= 100;
                Level++;
                UsedCapacity++;
                if (Level % 2 == 0)
                {
                    Gathering++;
                    GlobalSP++;
                }
            }
        }
    }

    public sealed class Vein
    {
        public readonly int Region, Site;
        public readonly double Host, Seam, Purity;
        public int Outing { get; private set; }
        public bool Depleted { get; private set; }
        public double Work { get; private set; }
        public double Target { get; private set; }
        double accuracySum;
        int hits;
        long lastSwing = -1;
        readonly int seed;

        public Vein(int region, int site)
        {
            Region = region;
            Site = site;
            seed = unchecked(region * 397 ^ site * 7919);
            Host = 35 + new Random(region).Next(30);
            var random = new Random(seed);
            Seam = Host + random.Next(5, 31);
            Purity = 50 + random.Next(45);
            MoveTarget();
        }

        void MoveTarget() => Target = .15 + .7 * new Random(unchecked(seed + hits * 71)).NextDouble();

        public void ReturnToTown(int nextOuting)
        {
            if (nextOuting <= Outing) return;
            Outing = nextOuting;
            Depleted = false;
            Work = accuracySum = hits = 0;
            MoveTarget();
        }

        // Contact is normalized along the face. Each distinct swing has a monotonic ID.
        public bool Strike(Miner miner, int outing, long swing, bool pick, double contact)
        {
            if (outing != Outing || swing <= lastSwing || Depleted) return false;
            lastSwing = swing;
            if (!pick || !(contact >= 0 && contact <= 1)) return false;
            double accuracy = 1 - Math.Abs(contact - Target) / .22;
            if (accuracy <= 0) return false;
            accuracySum += accuracy;
            hits++;
            Work += (.65 + .35 * accuracy) * (miner.Tuned ? 1.6 : 1);
            MoveTarget();
            if (Work < 3) return true;

            double average = accuracySum / hits;
            int roll = unchecked(seed + Outing * 104729);
            double tool = miner.Tuned ? 2 : 0;
            double attribute = miner.Perception * .05;
            double bonus = tool + attribute + 6 * (average - .5);
            miner.Inventory.Add(new IronBatch {
                Region = Region, Site = Site, Outing = Outing,
                Quantity = miner.Tuned && average >= .7 ? 3 : 2,
                Accuracy = average, ToolBonus = tool, AttributeBonus = attribute,
                Quality = new PropertyRoll(roll, miner.Skill, bonus, new Part(Host), new Part(Seam, 2)),
                Purity = new PropertyRoll(roll ^ 12345, miner.Skill, bonus, new Part(Purity))
            });
            Depleted = true;
            miner.Learn(average);
            return true;
        }
    }
}
