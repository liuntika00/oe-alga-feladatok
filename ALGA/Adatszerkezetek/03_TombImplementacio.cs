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
}

// ════════════════════════════════════════════════════════════════════════════════════════
// ZH-TIPPEK – Tömbös lista / verem / sor
// ════════════════════════════════════════════════════════════════════════════════════════
//
//   TombLista: E (tömb) + n (elemszám); n == E.Length → Bovit(). Bejárás: for (i = 0; i < n; i++) – NEM E.Length-ig!
//   Leszármazott (pl. EgyediTombLista – ZH #2): E, n → protected (ha a gyerek bejárja a tömböt);
//     CSAK amit felülírsz → virtual (Beszur / Modosit / ...);
//     gyerekben override: ellenőrzés → throw vagy base.Metodus(...).  Modosit-nál a SAJÁT indexét hagyd ki (continue).
//   Hozzafuz itt Beszur(n, ertek)-et hív → ha a Beszur-t override-olod, a Hozzafuz-on át is lefut az ellenőrzés.
//   TombSor körkörös: index = (index + 1) % E.Length;  TombVerem: E[n-1] a teteje.
//   Tele → NincsHelyKivetel, üres → NincsElemKivetel, rossz index → HibasIndexKivetel (mind az ADT.cs-ben van).
