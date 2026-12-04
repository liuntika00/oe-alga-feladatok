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

// ════════════════════════════════════════════════════════════════════════════════════════
// ZH-TIPPEK – Bináris keresőfa (FaHalmaz)
// ════════════════════════════════════════════════════════════════════════════════════════
//
// FELÉPÍTÉS
//   FaElem   egy csúcs: tart, bal (kisebbek), jobb (nagyobbak).  FaHalmaz: csak a 'gyoker'-et tartja.
//   Minden művelet két részből áll:  public KAPU (a gyökeret adja tovább)  +  protected static MUNKÁS(FaElem<T>? p, ...)
//   A munkás első sora mindig:  if (p == null) ...   (üres részfa – itt áll meg a rekurzió)
//
// 1. TÍPUS – meglévő osztály bővítése
//   Új mező a csúcsban    FaElem-be (pl. darab = 1 – minta ZH). Kétgyerekes törlésnél a KetGyerekesTorles a
//                         felhúzott elem értékét másolja → az új mezőt is másold vele (torlendo.mezo = e.mezo)!
//   Beszur módosítása     az egyenlő értéket az 'else' ág kapja (if > 0 / else if < 0 / else) – ami a lánc UTÁN
//                         állna, az rekurzióból visszatérve az útvonal MINDEN csúcsán lefutna
//   Torol módosítása      a megtalált ág ('else {') ELEJÉRE: darab--; if (darab > 0) return p;  → utána a régi kód
//   Keresős lekérdezés    Darab, Keres, Melyseg(ertek): az Eleme/ReszfaEleme másolata; null → alapérték (0 / false /
//                         kivétel), megtalálva → a kért adat. Egy ágon megy le (balra VAGY jobbra).
//   "Minden csúcs" feladat Magassag, Elemszam, LevelekSzama, Osszeg, Max: null → 0, különben a két rekurzív hívás
//                         eredményéből: Magassag = Max(bal, jobb) + 1;  Elemszam = bal + jobb + 1
//   Legkisebb/Legnagyobb  nem kell rekurzió: p = gyoker; while (p.bal != null) p = p.bal;  (üres fa → NincsElemKivetel)
//   InOrder bejárás       ReszfaBejarasInOrder = növekvő sorrend (pl. "rendezett lista" feladathoz)
//
// 2. TÍPUS – leszármazott
//   A SZÜLŐN ehhez:       gyoker → protected;  Beszur / Torol / Eleme → public virtual;  gyerekben override + base.
//
// CSAPDÁK
//   - a FaHalmaz-nak NINCS bal/jobb mezője, csak a FaElem-nek → a munkás kapja a csúcsot (p.bal, p.jobb)
//   - a hívás eredményét vissza kell írni: gyoker = Reszfa...(gyoker, ...);  p.bal = Reszfa...(p.bal, ...);
//   - összehasonlítás: p.tart.CompareTo(ertek)  > 0 → balra,  < 0 → jobbra,  == 0 → megvan
//   - NincsElemKivetel már létezik (ADT.cs) – ne írd meg újra
