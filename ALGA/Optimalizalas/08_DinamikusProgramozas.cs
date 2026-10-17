namespace OE.ALGA.Optimalizalas
{
    // 8. heti labor feladat - Tesztek: 08_DinamikusProgramozasTesztek.cs

    public class DinamikusHatizsakPakolas
    {
        HatizsakProblema problema;

        public int LepesSzam { get; private set; }

        public DinamikusHatizsakPakolas(HatizsakProblema problema)
        {
            this.problema = problema;
        }

        private float[,] TablazatFeltoltes()
        {
            int n = problema.n;
            int Wmax = problema.Wmax;
            float[,] F = new float[n + 1, Wmax + 1];
            LepesSzam = 0;

            for (int t = 0; t <= n; t++)
                F[t, 0] = 0;
            for (int h = 0; h <= Wmax; h++)
                F[0, h] = 0;

            for (int t = 1; t <= n; t++)
            {
                for (int h = 1; h <= Wmax; h++)
                {
                    LepesSzam++;
                    int wt = problema.w[t - 1];
                    if (h < wt)
                    {
                        F[t, h] = F[t - 1, h];
                    }
                    else
                    {
                        float bennevan = F[t - 1, h - wt] + problema.p[t - 1];
                        F[t, h] = F[t - 1, h] > bennevan ? F[t - 1, h] : bennevan;
                    }
                }
            }
            return F;
        }

        public float OptimalisErtek()
        {
            float[,] F = TablazatFeltoltes();
            return F[problema.n, problema.Wmax];
        }

        public bool[] OptimalisMegoldas()
        {
            float[,] F = TablazatFeltoltes();
            bool[] pakolas = new bool[problema.n];
            int t = problema.n;
            int h = problema.Wmax;
            while (t > 0 && h > 0)
            {
                if (F[t, h] != F[t - 1, h])
                {
                    pakolas[t - 1] = true;
                    h -= problema.w[t - 1];
                }
                t--;
            }
            return pakolas;
        }
    }
}
