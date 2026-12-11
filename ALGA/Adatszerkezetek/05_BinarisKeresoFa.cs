using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 5. heti labor feladat - Tesztek: 05_BinarisKeresoFaTesztek.cs

    public class FaElem<T> where T : IComparable
    {
        public T tart;
        public FaElem<T>? bal;
        public FaElem<T>? jobb;

        public FaElem(T tart, FaElem<T>? bal, FaElem<T>? jobb)
        {
            this.tart = tart;
            this.bal = bal;
            this.jobb = jobb;
        }
    }

    public class FaHalmaz<T> : Halmaz<T> where T : IComparable
    {
        FaElem<T>? gyoker;

        public FaHalmaz()
        {
            gyoker = null;
        }

        public void Beszur(T ertek)
        {
            gyoker = ReszfabaBeszur(gyoker, ertek);
        }

        protected static FaElem<T> ReszfabaBeszur(FaElem<T>? p, T ertek)
        {
            if (p == null)
                return new FaElem<T>(ertek, null, null);

            int hasonlitas = p.tart.CompareTo(ertek);
            if (hasonlitas > 0)
                p.bal = ReszfabaBeszur(p.bal, ertek);
            else if (hasonlitas < 0)
                p.jobb = ReszfabaBeszur(p.jobb, ertek);
            return p;
        }

        public bool Eleme(T ertek)
        {
            return ReszfaEleme(gyoker, ertek);
        }

        protected static bool ReszfaEleme(FaElem<T>? p, T ertek)
        {
            if (p == null)
                return false;

            int hasonlitas = p.tart.CompareTo(ertek);
            if (hasonlitas > 0)
                return ReszfaEleme(p.bal, ertek);
            if (hasonlitas < 0)
                return ReszfaEleme(p.jobb, ertek);
            return true;
        }

        public void Torol(T ertek)
        {
            gyoker = ReszfabolTorol(gyoker, ertek);
        }

        protected static FaElem<T>? ReszfabolTorol(FaElem<T>? p, T ertek)
        {
            if (p == null)
                throw new NincsElemKivetel();

            int hasonlitas = p.tart.CompareTo(ertek);
            if (hasonlitas > 0)
            {
                p.bal = ReszfabolTorol(p.bal, ertek);
            }
            else if (hasonlitas < 0)
            {
                p.jobb = ReszfabolTorol(p.jobb, ertek);
            }
            else
            {
                if (p.bal == null)
                    return p.jobb;
                if (p.jobb == null)
                    return p.bal;
                p.bal = KetGyerekesTorles(p.bal, p);
            }
            return p;
        }

        protected static FaElem<T>? KetGyerekesTorles(FaElem<T> e, FaElem<T> torlendo)
        {
            if (e.jobb != null)
            {
                e.jobb = KetGyerekesTorles(e.jobb, torlendo);
                return e;
            }
            torlendo.tart = e.tart;
            return e.bal;
        }

        public void Bejar(Action<T> muvelet)
        {
            ReszfaBejarasPreOrder(gyoker, muvelet);
        }

        protected static void ReszfaBejarasPreOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p != null)
            {
                muvelet(p.tart);
                ReszfaBejarasPreOrder(p.bal, muvelet);
                ReszfaBejarasPreOrder(p.jobb, muvelet);
            }
        }

        protected static void ReszfaBejarasInOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p != null)
            {
                ReszfaBejarasInOrder(p.bal, muvelet);
                muvelet(p.tart);
                ReszfaBejarasInOrder(p.jobb, muvelet);
            }
        }

        protected static void ReszfaBejarasPostOrder(FaElem<T>? p, Action<T> muvelet)
        {
            if (p != null)
            {
                ReszfaBejarasPostOrder(p.bal, muvelet);
                ReszfaBejarasPostOrder(p.jobb, muvelet);
                muvelet(p.tart);
            }
        }
    }

    // ===================== ZH1 / 1. feladat - MEGOLDAS (kommentben) =====================
    // Hasznalathoz: vedd ki a kommentbol, ES az alap kodban (FaHalmaz) ird at:
    //     FaElem<T>? gyoker;   ->  protected FaElem<T>? gyoker;   (hogy a leszarmazott lassa)
    // A feladatlap FaCsucs<T>-t ir: az alap kodban ez FaElem<T> neven van. Ha a ZH
    // FaCsucs nevet ker, nevezd at a FaElem osztalyt (F2 / Rename) mindenhol FaCsucs-ra.
    // =====================================================================================
    //
    // public class EgyensulyEllenorzoFaHalmaz<T> : FaHalmaz<T> where T : IComparable
    // {
    //     // 1. pont: a p gyokeru reszfa csucsainak szama (ures fa -> 0)
    //     public int ReszfaCsucsSzam(FaElem<T>? p)
    //     {
    //         int db = 0;
    //         ReszfaBejarasPreOrder(p, x => db++);    // barmilyen bejaras jo, minden csucsnal +1
    //         return db;
    //     }
    //
    //     // 2. pont: csak olvashato tulajdonsag -> csak get
    //     public bool Kiegyensulyozott
    //     {
    //         get { return KiegyensulyozottE(gyoker); }
    //     }
    //
    //     // rekurziv bejaras: minden csucsnal megnezi a bal es jobb reszfa meretet
    //     private bool KiegyensulyozottE(FaElem<T>? p)
    //     {
    //         if (p == null)                          // ures fa kiegyensulyozott
    //         {
    //             return true;
    //         }
    //
    //         int balDb = ReszfaCsucsSzam(p.bal);
    //         int jobbDb = ReszfaCsucsSzam(p.jobb);
    //
    //         if (Math.Abs(balDb - jobbDb) > 1)       // tobb mint 1 a kulonbseg -> nem kiegyensulyozott
    //         {
    //             return false;
    //         }
    //
    //         // ez a csucs rendben, johet a bal es a jobb reszfa minden csucsa
    //         return KiegyensulyozottE(p.bal) && KiegyensulyozottE(p.jobb);
    //     }
    // }

    // ===================== ZH2 / 2. feladat - MEGOLDAS (kommentben) =====================
    // Hasznalathoz: vedd ki a kommentbol, ES az alap kodban (FaHalmaz) ird at:
    //     FaElem<T>? gyoker;   ->  protected FaElem<T>? gyoker;
    // =====================================================================================
    //
    // public class BovitettFaHalmaz<T> : FaHalmaz<T> where T : IComparable
    // {
    //     // ami ebben IS es a masikban IS benne van
    //     public FaHalmaz<T> Metszet(FaHalmaz<T> faHalmaz)
    //     {
    //         FaHalmaz<T> metszet = new FaHalmaz<T>();
    //         this.Bejar(x =>
    //         {
    //             if (faHalmaz.Eleme(x))
    //             {
    //                 metszet.Beszur(x);
    //             }
    //         });
    //         return metszet;
    //     }
    //
    //     // ami ebben VAGY a masikban benne van (a duplikatumot a fa kiszuri)
    //     public FaHalmaz<T> Unio(FaHalmaz<T> faHalmaz)
    //     {
    //         FaHalmaz<T> unio = new FaHalmaz<T>();
    //         this.Bejar(x => unio.Beszur(x));
    //         faHalmaz.Bejar(x => unio.Beszur(x));
    //         return unio;
    //     }
    //
    //     // MEZO, nem parameter: igy minden rekurziv hivas ugyanazt az egy szamlalot noveli
    //     int sorszam;
    //
    //     public void MindenMasodikElem(Action<T> muvelet)
    //     {
    //         sorszam = 0;
    //         ReszfaMindenMasodikElem(gyoker, muvelet);
    //     }
    //
    //     // InOrder bejaras (bal, csucs, jobb) = novekvo sorrend; minden paros sorszamunal muvelet
    //     protected void ReszfaMindenMasodikElem(FaElem<T>? p, Action<T> muvelet)
    //     {
    //         if (p != null)
    //         {
    //             ReszfaMindenMasodikElem(p.bal, muvelet);
    //             sorszam++;
    //             if (sorszam % 2 == 0)
    //             {
    //                 muvelet(p.tart);
    //             }
    //             ReszfaMindenMasodikElem(p.jobb, muvelet);
    //         }
    //     }
    // }

    // ===================== ZH3 / 1. feladat - MEGOLDAS (kommentben) =====================
    // Hasznalathoz: vedd ki a kommentbol, ES az alap kodban (FaHalmaz) ird at:
    //     public void Beszur(T ertek)  ->  public virtual void Beszur(T ertek)
    //     public void Torol(T ertek)   ->  public virtual void Torol(T ertek)
    // Lenyeg: a FA tarolja az elemeket (MI van bent), a SOR a beszurasi sorrendet
    // (MIKOR jott be) -> a sor eleje a legregebbi elem.
    // =====================================================================================
    //
    // public class MeretKorlatosFaHalmaz<T> : FaHalmaz<T> where T : IComparable
    // {
    //     int kapacitas;
    //     Sor<T> beszurasiSorrend;
    //
    //     public MeretKorlatosFaHalmaz(int kapacitas)
    //     {
    //         this.kapacitas = kapacitas;
    //         beszurasiSorrend = new LancoltSor<T>();   // LancoltSor: nincs merethatara
    //     }
    //
    //     // a FaHalmaz nem tarolja az elemszamot, ezert Bejar-ral megszamoljuk
    //     int Elemszam()
    //     {
    //         int darab = 0;
    //         this.Bejar(x => darab++);
    //         return darab;
    //     }
    //
    //     // a legregebben beszurt elem: a sor elejen all
    //     void LegregebbiTorlese()
    //     {
    //         T legregebbi = beszurasiSorrend.Sorbol();   // kivesszuk a SORBOL
    //         base.Torol(legregebbi);                     // es a FABOL (csak ott, a sorbol mar kivettuk)
    //     }
    //
    //     // 3. pont
    //     public override void Beszur(T ertek)
    //     {
    //         if (this.Eleme(ertek))          // mar bent van -> nem uj elem, semmi nem valtozik
    //         {
    //             return;
    //         }
    //
    //         if (Elemszam() == kapacitas)    // ii. tele van -> a legregebbi kimegy
    //         {
    //             LegregebbiTorlese();
    //         }
    //
    //         beszurasiSorrend.Sorba(ertek);  // i. a sorba
    //         base.Beszur(ertek);             // a faba (az os metodusa)
    //     }
    //
    //     // 4. pont
    //     public override void Torol(T ertek)
    //     {
    //         base.Torol(ertek);              // a FABOL
    //
    //         // a sornak nincs torles muvelete: minden torlendotol kulonbozo elemet
    //         // atmasolunk egy uj sorba (eleje -> vege, igy a sorrend megmarad)
    //         Sor<T> uj = new LancoltSor<T>();
    //         while (!beszurasiSorrend.Ures)
    //         {
    //             T x = beszurasiSorrend.Sorbol();
    //             if (x.CompareTo(ertek) != 0)
    //             {
    //                 uj.Sorba(x);
    //             }
    //         }
    //         beszurasiSorrend = uj;
    //     }
    //
    //     // 5. pont
    //     public int Kapacitas
    //     {
    //         get { return kapacitas; }               // i.
    //         set
    //         {
    //             kapacitas = value;                  // ii.
    //             while (Elemszam() > kapacitas)      // amig tul sok elem van
    //             {
    //                 LegregebbiTorlese();
    //             }
    //         }
    //     }
    // }
}
