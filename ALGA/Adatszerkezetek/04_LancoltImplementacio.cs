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

    // ===================== ZH1 / 2. feladat - MEGOLDAS (kommentben) =====================
    // Hasznalathoz: vedd ki a kommentbol, ES az alap kodban (LancoltLista) ird at:
    //     LancElem<T>? fej;  int n;   ->  internal LancElem<T>? fej;  internal int n;
    //         (internal: ugyanabban a projektben mas osztaly is latja -> cel.fej, forras1.fej)
    //     + uj sor a mezok ala:        public event Action? ValtozasTortent;
    //     + a Hozzafuz, a Beszur es a Torol metodus utolso sora:
    //                                  ValtozasTortent?.Invoke();
    // =====================================================================================
    //
    // public class CelMegvaltozott : Exception { }
    //
    // // NEM leszarmazottja a LancoltListanak, csak hasznal harmat (has-a)
    // public class LancoltListaOsszefesulo<T>
    // {
    //     LancoltLista<T> forras1;
    //     LancoltLista<T> forras2;
    //     LancoltLista<T> cel;
    //
    //     bool sajatValtozas = false;     // true, amig az Osszefesules dolgozik
    //
    //     public LancoltListaOsszefesulo(LancoltLista<T> forras1, LancoltLista<T> forras2, LancoltLista<T> cel)
    //     {
    //         this.forras1 = forras1;     // 1/i. privat mezokbe
    //         this.forras2 = forras2;
    //         this.cel = cel;
    //
    //         Osszefesules();             // 4/i. azonnal lefut
    //
    //         forras1.ValtozasTortent += Osszefesules;    // 4/ii. feliratkozas (zarojel NELKUL!)
    //         forras2.ValtozasTortent += Osszefesules;
    //         cel.ValtozasTortent += CelValtozott;        // 4/iii.
    //     }
    //
    //     void CelValtozott()
    //     {
    //         if (!sajatValtozas)         // csak akkor hiba, ha NEM mi valtoztattuk
    //         {
    //             throw new CelMegvaltozott();
    //         }
    //     }
    //
    //     public void Osszefesules()
    //     {
    //         sajatValtozas = true;
    //
    //         cel.fej = null;             // 2/i. a cel kiuritese (ehhez internal fej es n kell)
    //         cel.n = 0;
    //
    //         LancElem<T>? p1 = forras1.fej;
    //         LancElem<T>? p2 = forras2.fej;
    //
    //         // 2/ii. felvaltva 1-1 elem; elejere szuras: fej = new LancElem<T>(ertek, fej) -> O(1)
    //         while (p1 != null || p2 != null)
    //         {
    //             if (p1 != null)
    //             {
    //                 cel.Beszur(0, p1.tart);
    //                 p1 = p1.kov;
    //             }
    //             if (p2 != null)
    //             {
    //                 cel.Beszur(0, p2.tart);
    //                 p2 = p2.kov;
    //             }
    //         }
    //
    //         sajatValtozas = false;
    //     }
    // }

    // ===================== ZH2 / 1. feladat - MEGOLDAS (kommentben) =====================
    // Hasznalathoz: vedd ki a kommentbol, ES az alap kodban (LancoltLista) ird at:
    //     public void Hozzafuz(T ertek)            ->  public virtual void Hozzafuz(T ertek)
    //     public void Beszur(int index, T ertek)   ->  public virtual void Beszur(int index, T ertek)
    // =====================================================================================
    //
    // public class EgyediLancoltLista<T> : LancoltLista<T>
    // {
    //     bool csakegyediek;
    //
    //     public EgyediLancoltLista(bool csakegyediek)
    //     {
    //         this.csakegyediek = csakegyediek;
    //     }
    //
    //     public bool Csakegyediek
    //     {
    //         get { return csakegyediek; }
    //         set
    //         {
    //             csakegyediek = value;
    //             if (csakegyediek)
    //             {
    //                 // a duplikatumok eltavolitasa:
    //                 // 1) egyedi masolat (a Hozzafuz override kiszuri a duplikatumot)
    //                 EgyediLancoltLista<T> egyediek = new EgyediLancoltLista<T>(true);
    //                 this.Bejar(x => egyediek.Hozzafuz(x));
    //                 // 2) mindent torlunk a sajat listabol
    //                 egyediek.Bejar(x => this.Torol(x));
    //                 // 3) visszarakjuk az egyedi elemeket
    //                 egyediek.Bejar(x => this.Hozzafuz(x));
    //             }
    //         }
    //     }
    //
    //     // minden kulonbozo ertekhez: hanyszor szerepel
    //     public Szotar<T, int> ErtekMegszamolas()
    //     {
    //         // a Szotar interface egyetlen implementacioja a HasitoSzotarTulcsordulasiTerulettel
    //         Szotar<T, int> szotar = new HasitoSzotarTulcsordulasiTerulettel<T, int>(Math.Max(Elemszam, 1));
    //         this.Bejar(x =>
    //         {
    //             int db = 0;
    //             this.Bejar(y =>
    //             {
    //                 if (x.Equals(y))
    //                 {
    //                     db++;
    //                 }
    //             });
    //             szotar.Beir(x, db);
    //         });
    //         return szotar;
    //     }
    //
    //     private bool Tartalmaz(T ertek)
    //     {
    //         bool talalt = false;
    //         this.Bejar(x =>
    //         {
    //             if (ertek.Equals(x))
    //             {
    //                 talalt = true;
    //             }
    //         });
    //         return talalt;
    //     }
    //
    //     public override void Hozzafuz(T ertek)
    //     {
    //         if (csakegyediek && Tartalmaz(ertek))   // egyedi modban a mar meglevot nem vesszuk fel
    //         {
    //             return;
    //         }
    //         base.Hozzafuz(ertek);
    //     }
    //
    //     public override void Beszur(int index, T ertek)
    //     {
    //         if (csakegyediek && Tartalmaz(ertek))
    //         {
    //             return;
    //         }
    //         base.Beszur(index, ertek);
    //     }
    // }
}
