using System;
using System.Collections.Generic;

namespace Ascension.Settlers
{
    [Serializable]
    public sealed class Delivery
    {
        public int tick, quantity, batch;
        public Goods kind;
    }

    public sealed partial class Person
    {
        public List<Delivery> recent=new List<Delivery>();

        // Record the deposited quantity, never a prediction or unfinished load.
        internal void RememberDelivery(int time)
        {
            recent.RemoveAll(d=>d.tick<=time-600);
            recent.Add(new Delivery{tick=time,quantity=load,batch=lastPaid,kind=cargo});
        }
    }

    public sealed partial class Settlement
    {
        public int RecentFood
        {
            get
            {
                int total=0;
                foreach(var p in people)
                    foreach(var d in p.recent)
                        if(d.tick>ticks-60*TicksPerSecond && d.kind==Goods.Food)total+=d.quantity;
                return total;
            }
        }

        public int WorkersLeft(Person trainee)
        {
            int count=0;
            foreach(var p in people)
                if(p!=trainee && !p.bio.dead && !p.bio.commanding && !p.Enrolled && p.Role==trainee.Role)count++;
            return count;
        }

        public string EstimatedLoss(Person p)
        {
            int drops=0,food=0,wood=0,gold=0,stone=0;
            foreach(var d in p.recent)
            {
                if(d.tick<=ticks-600)continue;
                if(p.Role==Job.Lumber && d.kind==Goods.Wood)wood+=d.quantity;
                else if(p.Role==Job.Harvester && d.kind==Goods.Food)food+=d.quantity;
                else if(p.Role==Job.Miner && d.kind==Goods.Gold)gold+=d.quantity;
                else if(p.Role==Job.Miner && d.kind==Goods.Stone)stone+=d.quantity;
                else continue;
                drops++;
            }
            if(ticks<600 || drops<2)return "Unavailable";
            if(wood!=0)return wood+" wood/min";
            if(food!=0)return food+" food/min";
            return gold==0?stone+" stone/min":stone==0?gold+" gold/min":gold+" gold + "+stone+" stone/min";
        }

        bool ValidDeliveries(Person p)
        {
            if(p.recent==null || p.recent.Count>600)return false;
            int time=-1,last=p.lastPaid-p.recent.Count;
            foreach(var d in p.recent)
            {
                if(d==null || d.tick<=time || d.tick>ticks || d.batch!=++last ||
                    d.quantity<=0 || d.quantity>10000 || d.kind<=Goods.None || d.kind>Goods.Gold)return false;
                time=d.tick;
            }
            return true;
        }
    }
}
