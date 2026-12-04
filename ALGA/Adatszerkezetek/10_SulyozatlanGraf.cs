using System;

namespace OE.ALGA.Adatszerkezetek
{
    // 10. heti labor feladat - Tesztek: 10_SulyozatlanGrafTesztek.cs

    public class EgeszGrafEl : GrafEl<int>, IComparable
    {
        public int Honnan { get; }
        public int Hova { get; }

        public EgeszGrafEl(int honnan, int hova)
        {
            Honnan = honnan;
            Hova = hova;
        }

        public int CompareTo(object? obj)
        {
            if (obj is not EgeszGrafEl masik)
                throw new NemOsszehasonlithatoKivetel();
            if (Honnan != masik.Honnan)
                return Honnan.CompareTo(masik.Honnan);
            return Hova.CompareTo(masik.Hova);
        }
    }

    public class CsucsmatrixSulyozatlanEgeszGraf : SulyozatlanGraf<int, EgeszGrafEl>
    {
        int n;
        bool[,] M;

        public CsucsmatrixSulyozatlanEgeszGraf(int n)
        {
            this.n = n;
            M = new bool[n, n];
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
                        if (M[i, j])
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

        public Halmaz<EgeszGrafEl> Elek
        {
            get
            {
                FaHalmaz<EgeszGrafEl> elek = new FaHalmaz<EgeszGrafEl>();
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        if (M[i, j])
                            elek.Beszur(new EgeszGrafEl(i, j));
                return elek;
            }
        }

        public void UjEl(int honnan, int hova)
        {
            M[honnan, hova] = true;
        }

        public bool VezetEl(int honnan, int hova)
        {
            return M[honnan, hova];
        }

        public Halmaz<int> Szomszedai(int csucs)
        {
            FaHalmaz<int> szomszedok = new FaHalmaz<int>();
            for (int j = 0; j < n; j++)
                if (M[csucs, j])
                    szomszedok.Beszur(j);
            return szomszedok;
        }
    }

    public static class GrafBejarasok
    {
        public static Halmaz<V> SzelessegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet) where V : IComparable
        {
            Sor<V> S = new LancoltSor<V>();
            Halmaz<V> F = new FaHalmaz<V>();
            S.Sorba(start);
            F.Beszur(start);
            while (!S.Ures)
            {
                V k = S.Sorbol();
                muvelet(k);
                g.Szomszedai(k).Bejar(x =>
                {
                    if (!F.Eleme(x))
                    {
                        S.Sorba(x);
                        F.Beszur(x);
                    }
                });
            }
            return F;
        }

        public static Halmaz<V> MelysegiBejaras<V, E>(Graf<V, E> g, V start, Action<V> muvelet) where V : IComparable
        {
            Halmaz<V> F = new FaHalmaz<V>();
            MelysegiBejarasRekurzio(g, start, F, muvelet);
            return F;
        }

        public static void MelysegiBejarasRekurzio<V, E>(Graf<V, E> g, V k, Halmaz<V> F, Action<V> muvelet)
        {
            F.Beszur(k);
            muvelet(k);
            g.Szomszedai(k).Bejar(x =>
            {
                if (!F.Eleme(x))
                    MelysegiBejarasRekurzio(g, x, F, muvelet);
            });
        }
    }
}

// ════════════════════════════════════════════════════════════════════════════════════════
// ZH-TIPPEK – Súlyozatlan gráf és bejárások
// ════════════════════════════════════════════════════════════════════════════════════════
//
// GRÁF (CsucsmatrixSulyozatlanEgeszGraf) – minden az M[honnan, hova] mátrixon
//   KiFok(c)      M c. SORÁBAN hány true      BeFok(c)   M c. OSZLOPÁBAN hány true
//   ElTorol(a,b)  ha !M[a,b] → NincsElKivetel, különben M[a,b] = false
//   Irányított!   UjEl(a, b) csak a → b; irányítatlanhoz mindkét irány kellene.
//
// BEJÁRÁSOK – új metódus a GrafBejarasok-ba: public static ... Nev<V, E>(Graf<V, E> g, ...) where V : IComparable
//   Számolás / gyűjtés (ElerhetoCsucsokSzama, ElerhetoCsucsok):
//                 NE írd újra – hívd meg lambdával:  int db = 0; SzelessegiBejaras(g, start, x => db++);
//   Elérhető-e (Elerheto(honnan, hova)):  a SzelessegiBejaras visszaadott halmazán: .Eleme(hova)
//   Csúcsonkénti adat (Tavolsag, Szulo/út): másold le a SzelessegiBejaras törzsét, és tegyél mellé egy szótárat:
//                 Szotar<V, int> tav = new HasitoSzotarTulcsordulasiTerulettel<V, int>(10);
//                 indulás: tav.Beir(honnan, 0);   új szomszéd x: tav.Beir(x, tav.Kiolvas(k) + 1);
//                 cél: Sorbol után  if (k.CompareTo(hova) == 0) return tav.Kiolvas(k);   a ciklus UTÁN: return -1;
//   Mélységi bejárás: ugyanez rekurzióval (MelysegiBejarasRekurzio) – sorrend más, az elért csúcsok halmaza ugyanaz.
//
// CSAPDÁK
//   - S (Sor) = kit kell még meglátogatni, F (Halmaz) = kit láttunk már → így nincs végtelen ciklus körben
//   - generikus V összehasonlítás: CompareTo(...) == 0  ('==' nem fordul)
//   - static class-ban minden metódus static
