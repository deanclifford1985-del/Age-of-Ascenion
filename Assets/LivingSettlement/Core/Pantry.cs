using System;
using System.Collections.Generic;
using System.IO;

namespace Ascension.Settlers
{
    public readonly struct WelcomeOffer
    {
        public readonly int group, after, cost, reserve, demand, capacity, stock;
        public int Required=>cost+reserve;
        public int Remaining=>stock-cost;
        public bool Allowed=>after<=capacity && stock>=Required;

        internal WelcomeOffer(Settlement s)
        {
            group=Settlement.GroupSize;
            capacity=s.Capacity;
            after=s.Population+group+s.HeldBeds;
            demand=checked(after*s.rules.foodPerMinute);
            cost=group*s.rules.welcomePerPerson;
            reserve=s.Coverage(demand);
            stock=s.food;
        }

        public string Reason
        {
            get
            {
                string rooms=capacity<after?(after-capacity)+" more beds":"";
                string missing=stock<Required?(Required-stock)+" more food":"";
                return Allowed?"Ready to welcome":"Needs "+rooms+(rooms!="" && missing!=""?" and ":"")+missing;
            }
        }
    }

    public sealed partial class Settlement
    {
        public const int GroupSize=3;
        public int openingSupply, foodEaten, shortfall, welcomeSpent, mealRemainder;
        public int Welcomed
        {
            get
            {
                int n=0;
                foreach(var p in people)if(p.fromHousehold)n++;
                return n;
            }
        }
        public int Capacity=>founded ? rules.campCapacity+rules.cottageCapacity*Built(Facility.Cottage) : 0;
        public int Demand=>Population*rules.foodPerMinute;
        public WelcomeOffer WelcomeQuote=>new WelcomeOffer(this);
        public bool FoodBalanced=>food>=0 && foodEaten>=0 && welcomeSpent>=0 && openingSupply>=0 &&
            (long)openingSupply+foodDelivered==(long)food+foodEaten+welcomeSpent+recruitmentFood+order.food;

        // One deterministic debit after deliveries. No time-scale drift, debt,
        // evictions or death penalty for a missed serving in this playtest.
        void ServeMeals()
        {
            mealRemainder+=Demand;
            if(mealRemainder<600)return;
            int due=mealRemainder/600;
            mealRemainder%=600;
            int served=Math.Min(food,due);
            food-=served;
            foodEaten+=served;
            shortfall+=due-served;
        }

        static readonly string[] NewNames={"Maren","Rowan","Tess","Oswin","Ivar","Edda","Alden","Fern","Ulric","Finn"};

        // Plan every arrival before committing identities or the price. This
        // transaction concerns rescued households only. It never touches gold.
        bool AdmitGroup(int site,int count,bool migration,out string status)
        {
            status="Keep the campsite entrance clear for arrivals";
            if(!founded || wagon || count<=0 || count>map.sites.Length*GroupSize || !stores[0].active ||
                nextPersonId>int.MaxValue-count)return false;
            int price=0;
            if(!migration)
            {
                var quote=WelcomeQuote;
                if(!quote.Allowed){status=quote.Reason;return false;}
                price=quote.cost;
            }
            var cells=new HashSet<int>();
            var arrivals=new List<Person>(count);
            for(int n=0;n<count;n++)
            {
                int id=nextPersonId+n;
                int key=migration?2000000+id:1000000+site*GroupSize+n;
                if(people.Exists(p=>p.admissionKey==key)){status="Already welcomed";return false;}
                int where=ArrivalCell(cells,migration?map.n*2:6);
                if(where<0)return false;
                cells.Add(where);
                int j=id-Names.Length-1;
                string name=NewNames[j%NewNames.Length]+(j>=NewNames.Length?" "+(1+j/NewNames.Length):"");
                var person=NewResident(id,name);
                person.cell=where;
                person.admissionKey=key;
                person.fromHousehold=true;
                arrivals.Add(person);
            }
            people.AddRange(arrivals);
            nextPersonId+=count;
            if(migration)refugees-=count;
            else
            {
                food-=price;
                welcomeSpent+=price;
            }
            sightDirty=true;
            visualRevision++;
            status=count+" settlers joined  ·  "+price+" food shared";
            return true;
        }

        void EnrolLegacyHouseholds()
        {
            if(refugees>0 && !AdmitGroup(-1,refugees,true,out string why))
                throw new InvalidDataException("Cannot place existing residents. "+why);
        }
    }
}
