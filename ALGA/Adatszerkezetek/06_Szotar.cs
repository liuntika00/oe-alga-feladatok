using System;
using System.Collections.Generic;

namespace OE.ALGA.Adatszerkezetek
{
    // 6. heti labor feladat - Tesztek: 06_SzotarTesztek.cs

    public class SzotarElem<K, T>
    {
        public K kulcs;
        public T tart;

        public SzotarElem(K kulcs, T tart)
        {
            this.kulcs = kulcs;
            this.tart = tart;
        }
    }

    public class HasitoSzotarTulcsordulasiTerulettel<K, T> : Szotar<K, T>
    {
        SzotarElem<K, T>?[] E;
        Func<K, int> h;
        Lista<SzotarElem<K, T>> U;

        public HasitoSzotarTulcsordulasiTerulettel(int meret, Func<K, int> hasitoFuggveny)
        {
            E = new SzotarElem<K, T>?[meret];
            // a GetHashCode negatív is lehet, ezért a maradékot pozitívra igazítjuk
            h = x => ((hasitoFuggveny(x) % E.Length) + E.Length) % E.Length;
            U = new LancoltLista<SzotarElem<K, T>>();
        }

        public HasitoSzotarTulcsordulasiTerulettel(int meret) : this(meret, x => x!.GetHashCode())
        {
        }

        private static bool KulcsEgyezik(K a, K b)
        {
            return EqualityComparer<K>.Default.Equals(a, b);
        }

        private SzotarElem<K, T>? KulcsKeres(K kulcs)
        {
            SzotarElem<K, T>? elem = E[h(kulcs)];
            if (elem != null && KulcsEgyezik(elem.kulcs, kulcs))
                return elem;

            SzotarElem<K, T>? talalt = null;
            U.Bejar(x =>
            {
                if (talalt == null && KulcsEgyezik(x.kulcs, kulcs))
                    talalt = x;
            });
            return talalt;
        }

        public void Beir(K kulcs, T ertek)
        {
            SzotarElem<K, T>? meglevo = KulcsKeres(kulcs);
            if (meglevo != null)
            {
                meglevo.tart = ertek;
                return;
            }

            SzotarElem<K, T> uj = new SzotarElem<K, T>(kulcs, ertek);
            int hely = h(kulcs);
            if (E[hely] == null)
                E[hely] = uj;
            else
                U.Hozzafuz(uj);
        }

        public T Kiolvas(K kulcs)
        {
            SzotarElem<K, T>? elem = KulcsKeres(kulcs);
            if (elem == null)
                throw new HibasKulcsKivetel();
            return elem.tart;
        }

        public void Torol(K kulcs)
        {
            int hely = h(kulcs);
            SzotarElem<K, T>? elem = E[hely];
            if (elem != null && KulcsEgyezik(elem.kulcs, kulcs))
            {
                E[hely] = null;
                return;
            }

            SzotarElem<K, T>? talalt = KulcsKeres(kulcs);
            if (talalt == null)
                throw new HibasKulcsKivetel();
            U.Torol(talalt);
        }
    }
}
