namespace Leggi_Albero
{
    // Struttura generica per un albero binario
    public class Nodo<T>
    {
        public T Dati;
        public Nodo<T> Sinistro;
        public Nodo<T> Destro;

        public Nodo(T dati)
        {
            Dati = dati;
            Sinistro = null;
            Destro = null;
        }
    }
}