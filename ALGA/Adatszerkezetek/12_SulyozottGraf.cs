using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 12. heti labor feladat - Tesztek: 12_SulyozottGrafTesztek.cs

    public class SulyozottEgeszGrafEl : EgeszGrafEl, SulyozottGrafEl<int>
    {
        public float Suly { get; }

        public SulyozottEgeszGrafEl(int honnan, int hova, float suly) : base(honnan, hova)
        {
            Suly = suly;
        }
    }

    public class CsucsmatrixSulyozottEgeszGraf : SulyozottGraf<int, SulyozottEgeszGrafEl>
    {
        int n;
        float[,] M;

        public CsucsmatrixSulyozottEgeszGraf(int n)
        {
            this.n = n;
            M = new float[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    M[i, j] = float.NaN;
        }

        public int CsucsokSzama
        {
            get { return n; }
        }

        public int ElekSzama
        {
            get
            {
                int db = 0;
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        if (!float.IsNaN(M[i, j]))
                            db++;
                return db;
            }
        }

        public Halmaz<int> Csucsok
        {
            get
            {
                FaHalmaz<int> csucsok = new FaHalmaz<int>();
                for (int i = 0; i < n; i++)
                    csucsok.Beszur(i);
                return csucsok;
            }
        }

        public Halmaz<SulyozottEgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<SulyozottEgeszGrafEl> elek = new FaHalmaz<SulyozottEgeszGrafEl>();
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        if (!float.IsNaN(M[i, j]))
                            elek.Beszur(new SulyozottEgeszGrafEl(i, j, M[i, j]));
                return elek;
            }
        }

        public void UjEl(int honnan, int hova, float suly)
        {
            M[honnan, hova] = suly;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return !float.IsNaN(M[honnan, hova]);
        }

        public float Suly(int honnan, int hova)
        {
            if (float.IsNaN(M[honnan, hova]))
                throw new NincsElKivetel();
            return M[honnan, hova];
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();
            for (int j = 0; j < n; j++)
                if (!float.IsNaN(M[csucs, j]))
                    szomszedok.Beszur(j);
            return szomszedok;
        }
    }

    public static class Utkereses
    {
        public static Szotar<V, float> Dijkstra<V, E>(SulyozottGraf<V, E> g, V start)
        {
            Szotar<V, float> L = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => L.Kiolvas(x) < L.Kiolvas(y));

            g.Csucsok.Bejar(x => L.Beir(x, float.PositiveInfinity));
            L.Beir(start, 0);
            g.Csucsok.Bejar(x => S.Sorba(x));

            while (!S.Ures)
            {
                V u = S.Sorbol();
                g.Szomszedai(u).Bejar(x =>
                {
                    float ujHossz = L.Kiolvas(u) + g.Suly(u, x);
                    if (ujHossz < L.Kiolvas(x))
                    {
                        L.Beir(x, ujHossz);
                        S.Frissit(x);
                    }
                });
            }
            return L;
        }
    }

    public static class FeszitofaKereses
    {
        public static Szotar<V, V> Prim<V, E>(SulyozottGraf<V, E> g, V start) where V : IComparable
        {
            Szotar<V, float> K = new HasitoSzotarTulcsordulasiTerulettel<V, float>(g.CsucsokSzama);
            Szotar<V, V> P = new HasitoSzotarTulcsordulasiTerulettel<V, V>(g.CsucsokSzama);
            PrioritasosSor<V> S = new KupacPrioritasosSor<V>(g.CsucsokSzama, (x, y) => K.Kiolvas(x) < K.Kiolvas(y));
            Halmaz<V> sorban = new FaHalmaz<V>();

            g.Csucsok.Bejar(x => K.Beir(x, float.PositiveInfinity));
            K.Beir(start, 0);
            g.Csucsok.Bejar(x =>
            {
                S.Sorba(x);
                sorban.Beszur(x);
            });

            while (!S.Ures)
            {
                V u = S.Sorbol();
                sorban.Torol(u);
                g.Szomszedai(u).Bejar(x =>
                {
                    if (sorban.Eleme(x) && g.Suly(u, x) < K.Kiolvas(x))
                    {
                        K.Beir(x, g.Suly(u, x));
                        P.Beir(x, u);
                        S.Frissit(x);
                    }
                });
            }
            return P;
        }

        public static Halmaz<E> Kruskal<V, E>(SulyozottGraf<V, E> g) where E : SulyozottGrafEl<V>, IComparable
        {
            // minden csúcs kezdetben a saját komponensében van
            Szotar<V, int> komponens = new HasitoSzotarTulcsordulasiTerulettel<V, int>(g.CsucsokSzama);
            int sorszam = 0;
            g.Csucsok.Bejar(x =>
            {
                komponens.Beir(x, sorszam);
                sorszam++;
            });

            PrioritasosSor<E> S = new KupacPrioritasosSor<E>(g.ElekSzama, (a, b) => a.Suly < b.Suly);
            g.Elek.Bejar(e => S.Sorba(e));

            Halmaz<E> A = new FaHalmaz<E>();
            while (!S.Ures)
            {
                E el = S.Sorbol();
                int honnanKomp = komponens.Kiolvas(el.Honnan);
                int hovaKomp = komponens.Kiolvas(el.Hova);
                if (honnanKomp != hovaKomp)
                {
                    A.Beszur(el);
                    g.Csucsok.Bejar(x =>
                    {
                        if (komponens.Kiolvas(x) == hovaKomp)
                            komponens.Beir(x, honnanKomp);
                    });
                }
            }
            return A;
        }
    }
}
