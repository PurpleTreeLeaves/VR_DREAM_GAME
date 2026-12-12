using System;
using Dream.Mining;

class Program
{
    static int checks;
    static void Check(bool ok)
    {
        if (!ok) throw new Exception("Failed check " + (checks + 1));
        checks++;
    }

    static void Main()
    {
        var p = new PropertyRoll(1, .5, 0, new Part(60), new Part(90, 2));
        Check(p.Mean == 80 && Math.Abs(p.Penalty - Math.Sqrt(200)*.05) < 1e-9);
        var v = new Vein(42, 1);
        var m = new Miner();
        Check(v.Target == new Vein(42, 1).Target);
        Check(!v.Strike(m,0,1,false,v.Target));
        Check(!v.Strike(m,0,2,true,double.NaN));
        Check(!v.Strike(m,0,3,true,v.Target + .3));
        Check(v.Strike(m,0,4,true,v.Target));
        Check(!v.Strike(m,0,4,true,v.Target));
        v.ReturnToTown(0);
        Check(v.Work == 1 && m.XP == 0);
        for (int i=5; i<=6; i++) Check(v.Strike(m,0,i,true,v.Target));
        Check(v.Depleted && m.Inventory[0].Quantity == 2 && m.XP == 30);
        Check(!v.Strike(m,0,7,true,v.Target) && m.Inventory.Count == 1);
        m.Tuned = true;
        m.Capacity = 2;
        for (int outing=1; outing<=10; outing++)
        {
            v.ReturnToTown(outing);
            Check(!v.Strike(m,outing-1,100,true,v.Target));
            for (int i=0; i<2; i++) Check(v.Strike(m,outing,10+outing*2+i,true,v.Target));
            Check(v.Depleted && m.Inventory[outing].Quantity == 3);
        }
        Check(m.Gathering == 1 && m.GlobalSP == 1 && m.Level == 2);
        Check(m.Glow > new Miner().Glow);
        var gated = new Miner { Level=24, XP=95 };
        gated.Learn(.4);
        Check(gated.Level == 24 && gated.XP == 100);
        gated.Learn(.9);
        Check(gated.Level == 25);
        Console.WriteLine($"{checks} checks passed");
    }
}
