using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 4. heti labor feladat - Tesztek: 04_LancoltImplementacioTesztek.cs

    public class LancElem<T>
    {
        public T tart;
        public LancElem<T>? kov;

        public LancElem(T tart, LancElem<T>? kov)
        {
            this.tart = tart;
            this.kov = kov;
        }
    }

    public class LancoltVerem<T> : Verem<T>
    {
        LancElem<T>? fej;

        public LancoltVerem()
        {
            fej = null;
        }

        public bool Ures
        {
            get { return fej == null; }
        }

        public void Verembe(T ertek)
        {
            fej = new LancElem<T>(ertek, fej);
        }

        public T Verembol()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            T ertek = fej.tart;
            fej = fej.kov;
            return ertek;
        }

        public T Felso()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            return fej.tart;
        }
    }

    public class LancoltSor<T> : Sor<T>
    {
        LancElem<T>? fej;
        LancElem<T>? vege;

        public LancoltSor()
        {
            fej = null;
            vege = null;
        }

        public bool Ures
        {
            get { return fej == null; }
        }

        public void Sorba(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);
            if (vege == null)
                fej = uj;
            else
                vege.kov = uj;
            vege = uj;
        }

        public T Sorbol()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            T ertek = fej.tart;
            fej = fej.kov;
            if (fej == null)
                vege = null;
            return ertek;
        }

        public T Elso()
        {
            if (fej == null)
                throw new NincsElemKivetel();
            return fej.tart;
        }
    }

    public class LancoltLista<T> : Lista<T>, IEnumerable<T>
    {
        LancElem<T>? fej;
        int n;

        public LancoltLista()
        {
            fej = null;
            n = 0;
        }

        public int Elemszam
        {
            get { return n; }
        }

        private LancElem<T> Elem(int index)
        {
            if (index < 0 || index >= n)
                throw new HibasIndexKivetel();
            LancElem<T> p = fej!;
            for (int i = 0; i < index; i++)
                p = p.kov!;
            return p;
        }

        public T Kiolvas(int index)
        {
            return Elem(index).tart;
        }

        public void Modosit(int index, T ertek)
        {
            Elem(index).tart = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            LancElem<T> uj = new LancElem<T>(ertek, null);
            if (fej == null)
            {
                fej = uj;
            }
            else
            {
                LancElem<T> p = fej;
                while (p.kov != null)
                    p = p.kov;
                p.kov = uj;
            }
            n++;
        }

        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n)
                throw new HibasIndexKivetel();
            if (index == 0)
            {
                fej = new LancElem<T>(ertek, fej);
            }
            else
            {
                LancElem<T> elozo = Elem(index - 1);
                elozo.kov = new LancElem<T>(ertek, elozo.kov);
            }
            n++;
        }

        public void Torol(T ertek)
        {
            LancElem<T>? elozo = null;
            LancElem<T>? p = fej;
            while (p != null)
            {
                if (EqualityComparer<T>.Default.Equals(p.tart, ertek))
                {
                    if (elozo == null)
                        fej = p.kov;
                    else
                        elozo.kov = p.kov;
                    n--;
                }
                else
                {
                    elozo = p;
                }
                p = p.kov;
            }
        }

        public void Bejar(Action<T> muvelet)
        {
            LancElem<T>? p = fej;
            while (p != null)
            {
                muvelet(p.tart);
                p = p.kov;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new LancoltListaBejaro<T>(fej);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class LancoltListaBejaro<T> : IEnumerator<T>
    {
        LancElem<T>? fej;
        LancElem<T>? aktualisElem;
        bool elindult;

        public LancoltListaBejaro(LancElem<T>? fej)
        {
            this.fej = fej;
            Reset();
        }

        public T Current
        {
            get { return aktualisElem!.tart; }
        }

        object IEnumerator.Current
        {
            get { return Current!; }
        }

        public bool MoveNext()
        {
            if (!elindult)
            {
                aktualisElem = fej;
                elindult = true;
            }
            else if (aktualisElem != null)
            {
                aktualisElem = aktualisElem.kov;
            }
            return aktualisElem != null;
        }

        public void Reset()
        {
            aktualisElem = null;
            elindult = false;
        }

        public void Dispose()
        {
        }
    }
}

// ════════════════════════════════════════════════════════════════════════════════════════
// ZH-TIPPEK – Láncolt lista / verem / sor
// ════════════════════════════════════════════════════════════════════════════════════════
//
// FELÉPÍTÉS
//   LancElem: tart + kov.  LancoltLista: fej + n (elemszám).  Bejárás: p = fej; while (p != null) { ...; p = p.kov; }
//   Elem(index) – privát segéd, ami az index-edik láncelemet adja (HibasIndexKivetel, ha rossz az index).
//
// 2. TÍPUS – leszármazott (minta ZH: FeltetelesLancoltLista)
//   A SZÜLŐN ehhez:       CSAK amit felülírsz → public virtual (itt: Beszur, Hozzafuz, Modosit – a Kiolvas NEM)
//                         fej, n → protected CSAK ha a gyerek maga járja a láncot; FelteteltModosit-hoz a public
//                         Bejar elég (a gyerek örökli: simán Bejar(...)), protected nem kell
//   Gyerek:               public class X<T> : LancoltLista<T>  – ugyanebben a fájlban és névtérben
//                         ctor: Func<T, bool> feltetel paramétert mezőben tárolja
//                         override Metodus(...): if (!feltetel(ertek)) throw new SajatKivetel(); base.Metodus(...);
//                         FelteteltModosit(uj): Bejar(x => { if (!uj(x)) throw ...; });  feltetel = uj;
//   Saját kivétel:        public class SajatKivetel : Exception { }  – a névtérben, NEM az osztályon belül
//
// 1. TÍPUS – bővítés (pl. Tartalmazza, Megfordit, ElsoIndex, TorolIndexen, Szur(Func<T,bool>))
//   Az eredmény-lista is a saját osztály legyen (new LancoltLista<T>()); egyezés: EqualityComparer<T>.Default.Equals
//   Láncon belüli módosításnál: elozo.kov = p.kov (kifűzés), fej-et külön kezeld (elozo == null), n-et frissítsd.
//
// CSAPDÁK
//   - 'override' kell, nem 'new' (a teszt szülő típusú változón keresztül is hívja)
//   - itt a Hozzafuz NEM a Beszur-t hívja (a TombListában igen) → Beszur, Hozzafuz, Modosit: mindhárom külön override
//   - a lambdából dobott kivétel is kijön a Bejar-ból → FelteteltModosit-hoz ez elég
//   - a LancoltLista.Bejar az ÉRTÉKET adja át (x), nem a láncelemet → uj(x), NEM x.tart
//   - metódusban a szülő hívása: base.Beszur(index, ertek);   a ': base(...)' CSAK konstruktornál létezik
//   - a LancoltLista() ctor-a paraméter nélküli → a gyerek ctor-ánál a ': base()' elhagyható
