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
}
