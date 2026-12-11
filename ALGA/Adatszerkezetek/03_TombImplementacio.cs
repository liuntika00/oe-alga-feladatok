using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 3. heti labor feladat - Tesztek: 03_TombImplementacioTesztek.cs

    public class TombVerem<T> : Verem<T>
    {
        T[] E;
        int n;

        public TombVerem(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        public bool Ures
        {
            get { return n == 0; }
        }

        public void Verembe(T ertek)
        {
            if (n >= E.Length)
                throw new NincsHelyKivetel();
            E[n] = ertek;
            n++;
        }

        public T Verembol()
        {
            if (n == 0)
                throw new NincsElemKivetel();
            n--;
            return E[n];
        }

        public T Felso()
        {
            if (n == 0)
                throw new NincsElemKivetel();
            return E[n - 1];
        }
    }

    public class TombSor<T> : Sor<T>
    {
        T[] E;
        int e;
        int u;
        int n;

        public TombSor(int meret)
        {
            E = new T[meret];
            e = 0;
            u = -1;
            n = 0;
        }

        public bool Ures
        {
            get { return n == 0; }
        }

        public void Sorba(T ertek)
        {
            if (n >= E.Length)
                throw new NincsHelyKivetel();
            u = (u + 1) % E.Length;
            E[u] = ertek;
            n++;
        }

        public T Sorbol()
        {
            if (n == 0)
                throw new NincsElemKivetel();
            T ertek = E[e];
            e = (e + 1) % E.Length;
            n--;
            return ertek;
        }

        public T Elso()
        {
            if (n == 0)
                throw new NincsElemKivetel();
            return E[e];
        }
    }

    public class TombLista<T> : Lista<T>, IEnumerable<T>
    {
        T[] E;
        int n;

        public TombLista() : this(4)
        {
        }

        public TombLista(int meret)
        {
            E = new T[meret];
            n = 0;
        }

        public int Elemszam
        {
            get { return n; }
        }

        private void Bovit()
        {
            int ujMeret = E.Length * 2;
            if (ujMeret == 0)
                ujMeret = 1;
            T[] uj = new T[ujMeret];
            for (int i = 0; i < n; i++)
                uj[i] = E[i];
            E = uj;
        }

        public T Kiolvas(int index)
        {
            if (index < 0 || index >= n)
                throw new HibasIndexKivetel();
            return E[index];
        }

        public void Modosit(int index, T ertek)
        {
            if (index < 0 || index >= n)
                throw new HibasIndexKivetel();
            E[index] = ertek;
        }

        public void Hozzafuz(T ertek)
        {
            Beszur(n, ertek);
        }

        public void Beszur(int index, T ertek)
        {
            if (index < 0 || index > n)
                throw new HibasIndexKivetel();
            if (n == E.Length)
                Bovit();
            for (int i = n; i > index; i--)
                E[i] = E[i - 1];
            E[index] = ertek;
            n++;
        }

        public void Torol(T ertek)
        {
            int db = 0;
            for (int i = 0; i < n; i++)
            {
                if (EqualityComparer<T>.Default.Equals(E[i], ertek))
                    db++;
                else
                    E[i - db] = E[i];
            }
            n -= db;
        }

        public void Bejar(Action<T> muvelet)
        {
            for (int i = 0; i < n; i++)
                muvelet(E[i]);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new TombListaBejaro<T>(E, n);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public class TombListaBejaro<T> : IEnumerator<T>
    {
        T[] E;
        int n;
        int aktualisIndex;

        public TombListaBejaro(T[] E, int n)
        {
            this.E = E;
            this.n = n;
            aktualisIndex = -1;
        }

        public T Current
        {
            get { return E[aktualisIndex]; }
        }

        object IEnumerator.Current
        {
            get { return Current!; }
        }

        public bool MoveNext()
        {
            aktualisIndex++;
            return aktualisIndex < n;
        }

        public void Reset()
        {
            aktualisIndex = -1;
        }

        public void Dispose()
        {
        }
    }

    // ===================== ZH3 / 2. feladat - MEGOLDAS (kommentben) =====================
    // Hasznalathoz: vedd ki a kommentbol, ES az alap kodban (TombSor) ird at:
    //     T[] E;  int e;  int n;       ->  protected T[] E;  protected int e;  protected int n;
    //     public void Sorba(T ertek)   ->  public virtual void Sorba(T ertek)
    // (a leszarmazott csak a protected mezoket latja, override csak virtual-ra irhato)
    // =====================================================================================
    //
    // // sajat kivetel, ami tartalmazza a be nem szurhato erteket
    // public class NemBeszurhato<T> : Exception
    // {
    //     public T ertek;
    //
    //     public NemBeszurhato(T ertek)
    //     {
    //         this.ertek = ertek;
    //     }
    // }
    //
    // // where T : IComparable kell, mert a probalt ertekeket FaHalmaz-ban taroljuk
    // public class EgyedireModositoSor<T> : TombSor<T> where T : IComparable
    // {
    //     // 1. pont: T -> T fuggveny (T parametert var, T-t ad vissza)
    //     Func<T, T> modositoFuggveny;
    //
    //     public EgyedireModositoSor(int meret, Func<T, T> modositoFuggveny) : base(meret)
    //     {
    //         this.modositoFuggveny = modositoFuggveny;
    //     }
    //
    //     // benne van-e mar a sorban? A tomb korkoros: az elso elem E[e]-n van,
    //     // a kovetkezok E[(e+1) % E.Length], E[(e+2) % E.Length], ... n darab
    //     bool SorbanVan(T ertek)
    //     {
    //         for (int i = 0; i < n; i++)
    //         {
    //             if (E[(e + i) % E.Length].CompareTo(ertek) == 0)
    //             {
    //                 return true;
    //             }
    //         }
    //         return false;
    //     }
    //
    //     public override void Sorba(T ertek)
    //     {
    //         Halmaz<T> probaltak = new FaHalmaz<T>();    // 3/iii. az eddig kapott ertekek
    //         T aktualis = ertek;
    //
    //         while (SorbanVan(aktualis))                 // 3/ii. amig a sorban van, probalkozunk
    //         {
    //             probaltak.Beszur(aktualis);
    //             aktualis = modositoFuggveny(aktualis);  // 3/i. uj ertek a fuggvennyel
    //
    //             if (probaltak.Eleme(aktualis))          // 3/iii. mar volt ilyen -> kor, felesleges tovabb
    //             {
    //                 throw new NemBeszurhato<T>(ertek);  // az eredetileg beszurni kivant erteket tartalmazza
    //             }
    //         }
    //
    //         base.Sorba(aktualis);                       // 2. pont / 3/i.: meg nincs a sorban -> felvesszuk
    //     }
    // }
}
