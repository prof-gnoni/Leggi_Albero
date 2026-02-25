using System.Collections.Generic;

namespace Leggi_Albero
{
    public class StatoZaino
    {
        public int IndiceOggetto;
        public int PesoAccumulato;
        public int ValoreAccumulato;
        public List<int> OggettiPresi;

        public StatoZaino(int indice, int peso, int valore, List<int> presi)
        {
            IndiceOggetto = indice;
            PesoAccumulato = peso;
            ValoreAccumulato = valore;
            // Creiamo sempre una copia della lista per il backtracking
            OggettiPresi = new List<int>(presi);
        }
    }
}