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

// ════════════════════════════════════════════════════════════════════════════════════════
// ZH-TIPPEK – Szótár (HasitoSzotarTulcsordulasiTerulettel)
// ════════════════════════════════════════════════════════════════════════════════════════
//
// FELÉPÍTÉS – egy kulcs–érték pár (SzotarElem doboz) két helyen lehet:
//   E                  tömb; minden kulcsnak EGY helye van: E[h(kulcs)]. A cella lehet null (üres).
//   U                  túlcsordulási terület (Lista) – ütközéskor ide kerül. Típusa Lista → nem foreach-elhető,
//                      bejárni: U.Bejar(x => ...). Darabszáma: U.Elemszam (= ütközések száma).
//   KulcsKeres(kulcs)  előbb E[h(kulcs)], ha ott nincs: végigjárja U-t. A DOBOZT adja vissza (referencia!), vagy null.
//
// 1. TÍPUS – a meglévő osztály bővítése (mint a minta ZH 1. feladata)
//   Új mező a dobozban    SzotarElem-be (pl. int olvasasDb = 0). Ahol a feladat mondja, ott növeld:
//                         Kiolvas → a megtalált dobozé; Beir felülírás → a meglévő dobozé (a 'meglevo' változó).
//   Lekérdezés kulcsra    KulcsKeres → null: HibasKulcsKivetel (vagy 0, ha a feladat azt kéri) → doboz.mezo
//   Elemszam              { get; private set; }  Beir: ++ CSAK új kulcsnál (a felülírás 'return'-nel kilép előtte)
//                         Torol: -- MINDKÉT sikeres ágban (E-ből és U-ból törlés); sikertelen törlésnél nem változik
//   TartalmazKulcsot      return KulcsKeres(kulcs) != null;      (soha nem dob kivételt)
//   Frissit(k, Func<T,T>) KulcsKeres → null: throw → doboz.tart = fv(doboz.tart);
//   "Mindent bejárni"     Kulcsok, Ertekek, KulcsokErtekkel, Bejar(Action<K,T>), LegnagyobbErteku, Max/Min keresés:
//                         (1) for/foreach az E-n, null-t kihagyva   (2) U.Bejar(x => ...)   (3) return
//                         Eredmény-lista: Lista<K> l = new LancoltLista<K>();   (interfészt nem lehet new-zni)
//   Beir ne írjon felül   a felülíró ágban 'meglevo.tart = ertek;' helyett throw (saját kivétel, ha a feladat kéri)
//   Max/Min keresés       (ZH #5: LegtobbszorOlvasott)  SzotarElem<K, T>? max = null;
//                         E:      if (e != null && (max == null || e.mezo > max.mezo)) max = e;
//                         U.Bejar: ugyanez x-szel (x != null nem kell);  végén: max == null → NincsElemKivetel,
//                         különben return max.tart  (az ÉRTÉK kell, nem a doboz)
//
// 2. TÍPUS – leszármazott (mint a minta ZH 2. feladata: FeltetelesLancoltLista)
//   pl. FeltetelesSzotar  ctor: (int meret, Func<T, bool> feltetel) : base(meret) – a függvényt mezőben tárolja
//                         override Beir: if (!feltetel(ertek)) throw new ...; base.Beir(kulcs, ertek);
//                         FelteteltModosit(uj): E + U bejárása, ha valamelyik érték nem felel meg → throw,
//                         különben feltetel = uj;  (előbb ellenőrizz, csak a végén cserélj!)
//   pl. KorlatosSzotar    max elemszám; Beir új kulcsnál, ha tele → NincsHelyKivetel (felülírás mehet)
//   A SZÜLŐN ehhez:       CSAK amit a gyerek tényleg használ → protected (FelteteltModosit-hoz: E, U; a h és a
//                         KulcsKeres maradhat private);  CSAK amit felülírsz → public virtual (itt: Beir)
//                         Fordítási hiba jelzi: "'E' is inaccessible due to its protection level" → az elé protected
//                         gyerekben 'override' (NEM 'new' – különben szülő típusú változón át kimarad az ellenőrzés)
//   Saját kivétel:        public class Valami : Exception { }   – a névtérben, NEM az osztályon belül
//
// CSAPDÁK
//   - E cellája null lehet → előbb 'elem != null &&', csak utána elem.tart / elem.kulcs
//   - null vizsgálat mindig '!= null &&' (ÉS), sosem '!= null ||' (VAGY → mindig igaz lenne)
//   - 'max == null ||' a MAX-ról szól (még nincs legjobb) – ellenőrzésnél (FelteteltModosit) nincs max, nem kell
//   - a 'max?.mezo' NEM pótolja a 'max == null ||'-t: null-lal összehasonlítás mindig false → max sosem töltődik
//   - függvénymező: feltetel(ertek) a hívás – 'if (feltetel)' nem fordul;  ellenőrzés az ÚJ feltétellel (uj(x))
//   - előbb ellenőrizz mindent (E + U), a 'feltetel = uj;' a LEGVÉGÉRE – így kivételnél a régi marad
//   - az új osztály ne kerüljön MÁSIK osztály { }-jébe – a behúzás nem számít, csak a zárójelek. (Belső osztályként
//     a privát mezőket is látja, ezért ott nem derül ki, hogy protected kellene.)
//   - K / T összehasonlítás: EqualityComparer<T>.Default.Equals(a, b)  ('==' generikusra nem fordul)
//   - a KulcsKeres dobozába írj, NE az E[h(kulcs)]-ba (ütközésnél ott egy MÁSIK kulcs ül)
//   - 'if (...) { ... } throw ...;' → a throw MINDIG lefut; a hibás esetet tedd előre
//   - C# beépített gyűjtemény (List, Dictionary, HashSet) TILOS – a saját LancoltLista / TombLista kell
