using System;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 11. heti labor feladat - Tesztek: 11_KupacTesztek.cs

    public class Kupac<T>
    {
        protected T[] E;
        protected int n;
        protected Func<T, T, bool> nagyobbPrioritas;

        public Kupac(T[] E, int n, Func<T, T, bool> nagyobbPrioritas)
        {
            this.E = E;
            this.n = n;
            this.nagyobbPrioritas = nagyobbPrioritas;
            KupacotEpit();
        }

        // a tömb 0-tól indexelt, ezért a képletek eltolva szerepelnek
        public static int Bal(int i)
        {
            return 2 * i + 1;
        }

        public static int Jobb(int i)
        {
            return 2 * i + 2;
        }

        public static int Szulo(int i)
        {
            return (i - 1) / 2;
        }

        protected void Csere(int i, int j)
        {
            T seged = E[i];
            E[i] = E[j];
            E[j] = seged;
        }

        protected void Kupacol(int i)
        {
            int b = Bal(i);
            int j = Jobb(i);
            int max = i;
            if (b < n && nagyobbPrioritas(E[b], E[max]))
                max = b;
            if (j < n && nagyobbPrioritas(E[j], E[max]))
                max = j;
            if (max != i)
            {
                Csere(i, max);
                Kupacol(max);
            }
        }

        protected void KupacotEpit()
        {
            for (int i = n / 2 - 1; i >= 0; i--)
                Kupacol(i);
        }
    }

    public class KupacRendezes<T> : Kupac<T> where T : IComparable
    {
        public KupacRendezes(T[] A) : base(A, A.Length, (x, y) => x.CompareTo(y) > 0)
        {
        }

        public void Rendezes()
        {
            for (int i = n - 1; i > 0; i--)
            {
                Csere(0, i);
                n--;
                Kupacol(0);
            }
        }
    }

    public class KupacPrioritasosSor<T> : Kupac<T>, PrioritasosSor<T>
    {
        public KupacPrioritasosSor(int meret, Func<T, T, bool> nagyobbPrioritas) : base(new T[meret], 0, nagyobbPrioritas)
        {
        }

        public bool Ures
        {
            get { return n == 0; }
        }

        private void KulcsotFelvisz(int i)
        {
            while (i > 0 && nagyobbPrioritas(E[i], E[Szulo(i)]))
            {
                Csere(i, Szulo(i));
                i = Szulo(i);
            }
        }

        public void Sorba(T ertek)
        {
            if (n >= E.Length)
                throw new NincsHelyKivetel();
            E[n] = ertek;
            n++;
            KulcsotFelvisz(n - 1);
        }

        public T Sorbol()
        {
            if (n == 0)
                throw new NincsElemKivetel();
            T max = E[0];
            E[0] = E[n - 1];
            n--;
            Kupacol(0);
            return max;
        }

        public T Elso()
        {
            if (n == 0)
                throw new NincsElemKivetel();
            return E[0];
        }

        public void Frissit(T elem)
        {
            int i = 0;
            while (i < n && !EqualityComparer<T>.Default.Equals(E[i], elem))
                i++;
            if (i >= n)
                throw new NincsElemKivetel();
            KulcsotFelvisz(i);
            Kupacol(i);
        }
    }
}