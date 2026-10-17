using System;
using System.Collections;
using System.Collections.Generic;

namespace OE.ALGA.Paradigmak
{
    // 2. heti labor feladat - Tesztek: 02_FunkcionálisParadigmaTesztek.cs

    public class FeltetelesFeladatTarolo<T> : FeladatTarolo<T> where T : IVegrehajthato
    {
        public Func<T, bool>? BejaroFeltetel { get; set; }

        public FeltetelesFeladatTarolo(int meret) : base(meret)
        {
        }

        public void FeltetelesVegrehajtas(Func<T, bool> feltetel)
        {
            for (int i = 0; i < n; i++)
            {
                if (feltetel(tarolo[i]))
                    tarolo[i].Vegrehajtas();
            }
        }

        public override IEnumerator<T> GetEnumerator()
        {
            if (BejaroFeltetel == null)
                return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, x => true);
            return new FeltetelesFeladatTaroloBejaro<T>(tarolo, n, BejaroFeltetel);
        }
    }

    public class FeltetelesFeladatTaroloBejaro<T> : IEnumerator<T>
    {
        T[] tarolo;
        int n;
        int aktualisIndex;
        Func<T, bool> bejaroFeltetel;

        public FeltetelesFeladatTaroloBejaro(T[] tarolo, int n, Func<T, bool> bejaroFeltetel)
        {
            this.tarolo = tarolo;
            this.n = n;
            this.bejaroFeltetel = bejaroFeltetel;
            aktualisIndex = -1;
        }

        public T Current
        {
            get { return tarolo[aktualisIndex]; }
        }

        object IEnumerator.Current
        {
            get { return Current!; }
        }

        public bool MoveNext()
        {
            do
            {
                aktualisIndex++;
            } while (aktualisIndex < n && !bejaroFeltetel(tarolo[aktualisIndex]));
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
