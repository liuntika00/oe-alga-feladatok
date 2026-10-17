using System;

namespace OE.ALGA.Optimalizalas
{
    // 9. heti labor feladat - Tesztek: 09VisszalepesesKeresesTesztek.cs

    public class VisszalepesesOptimalizacio<T>
    {
        protected int n;
        protected int[] M;
        protected T[,] R;
        protected Func<int, T, bool> ft;
        protected Func<int, T, T[], bool> fk;
        protected Func<T[], float> josag;

        public int LepesSzam { get; protected set; }

        public VisszalepesesOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag)
        {
            this.n = n;
            this.M = M;
            this.R = R;
            this.ft = ft;
            this.fk = fk;
            this.josag = josag;
        }

        protected virtual void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                LepesSzam++;
                if (ft(szint, R[szint, i]) && fk(szint, R[szint, i], E))
                {
                    E[szint] = R[szint, i];
                    if (szint == n - 1)
                    {
                        if (!van || josag(E) > josag(O))
                            Array.Copy(E, O, n);
                        van = true;
                    }
                    else
                    {
                        Backtrack(szint + 1, E, ref van, O);
                    }
                }
                i++;
            }
        }

        public T[] OptimalisMegoldas()
        {
            LepesSzam = 0;
            T[] E = new T[n];
            T[] O = new T[n];
            bool van = false;
            Backtrack(0, E, ref van, O);
            return O;
        }
    }

    public class VisszalepesesHatizsakPakolas
    {
        protected HatizsakProblema problema;

        public int LepesSzam { get; protected set; }

        public VisszalepesesHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        protected void ReszmegoldasokLetrehozasa(out int[] M, out bool[,] R)
        {
            M = new int[problema.n];
            R = new bool[problema.n, 2];
            for (int i = 0; i < problema.n; i++)
            {
                M[i] = 2;
                R[i, 0] = true;
                R[i, 1] = false;
            }
        }

        protected bool Ft(int szint, bool r)
        {
            return true;
        }

        protected bool Fk(int szint, bool r, bool[] E)
        {
            int suly = 0;
            for (int i = 0; i < szint; i++)
            {
                if (E[i])
                    suly += problema.w[i];
            }
            if (r)
                suly += problema.w[szint];
            return suly <= problema.Wmax;
        }

        public virtual bool[] OptimalisMegoldas()
        {
            ReszmegoldasokLetrehozasa(out int[] M, out bool[,] R);
            VisszalepesesOptimalizacio<bool> opt = new VisszalepesesOptimalizacio<bool>(problema.n, M, R, Ft, Fk, problema.OsszErtek);
            bool[] megoldas = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;
            return megoldas;
        }

        public float OptimalisErtek()
        {
            return problema.OsszErtek(OptimalisMegoldas());
        }
    }

    public class SzetvalasztasEsKorlatozasOptimalizacio<T> : VisszalepesesOptimalizacio<T>
    {
        protected Func<int, T[], float> fb;

        public SzetvalasztasEsKorlatozasOptimalizacio(int n, int[] M, T[,] R, Func<int, T, bool> ft, Func<int, T, T[], bool> fk, Func<T[], float> josag, Func<int, T[], float> fb)
            : base(n, M, R, ft, fk, josag)
        {
            this.fb = fb;
        }

        protected override void Backtrack(int szint, T[] E, ref bool van, T[] O)
        {
            int i = 0;
            while (i < M[szint])
            {
                LepesSzam++;
                if (ft(szint, R[szint, i]) && fk(szint, R[szint, i], E))
                {
                    E[szint] = R[szint, i];
                    if (szint == n - 1)
                    {
                        if (!van || josag(E) > josag(O))
                            Array.Copy(E, O, n);
                        van = true;
                    }
                    else if (josag(E) + fb(szint, E) > josag(O))
                    {
                        Backtrack(szint + 1, E, ref van, O);
                    }
                }
                i++;
            }
        }
    }

    public class SzetvalasztasEsKorlatozasHatizsakPakolas : VisszalepesesHatizsakPakolas
    {
        public SzetvalasztasEsKorlatozasHatizsakPakolas(HatizsakProblema problema) : base(problema)
        {
        }

        protected float Fb(int szint, bool[] E)
        {
            float becsles = 0;
            int suly = problema.OsszSuly(E);
            for (int i = szint; i < problema.n; i++)
            {
                if (suly + problema.w[i] <= problema.Wmax)
                    becsles += problema.p[i];
            }
            return becsles;
        }

        public override bool[] OptimalisMegoldas()
        {
            ReszmegoldasokLetrehozasa(out int[] M, out bool[,] R);
            SzetvalasztasEsKorlatozasOptimalizacio<bool> opt = new SzetvalasztasEsKorlatozasOptimalizacio<bool>(problema.n, M, R, Ft, Fk, problema.OsszErtek, Fb);
            bool[] megoldas = opt.OptimalisMegoldas();
            LepesSzam = opt.LepesSzam;
            return megoldas;
        }
    }
}
