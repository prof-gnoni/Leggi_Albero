using System;
using System.Collections.Generic;
using System.IO;

namespace Leggi_Albero
{
    class Program
    {
        static void Main()
        {
            string path = "albero.txt";

            try
            {
                Nodo<StatoZaino> radice = CaricaAlberoDaFile(path);
                Console.WriteLine("Albero caricato con successo!");

                // Riutilizziamo il metodo di stampa creato in precedenza
                StampaAlbero(radice, "", "ROOT: ");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Errore nel caricamento: " + ex.Message);
            }
        }

        static Nodo<StatoZaino> CaricaAlberoDaFile(string percorso)
        {
            // Dizionario temporaneo per collegare gli ID ai nodi creati
            Dictionary<int, Nodo<StatoZaino>> nodiCreati = new Dictionary<int, Nodo<StatoZaino>>();

            // Lista temporanea per memorizzare le relazioni (PadreID -> FiglioSin, FiglioDes)
            List<string[]> righe = new List<string[]>();

            // 1. Lettura del file e creazione dei nodi "nudi"
            string[] linee = File.ReadAllLines(percorso);
            foreach (var linea in linee)
            {
                string[] parti = linea.Split('|');
                int id = int.Parse(parti[0]);
                int val = int.Parse(parti[1]);
                int peso = int.Parse(parti[2]);

                // Creiamo lo stato (senza lista oggetti per semplicità in questa sfida)
                StatoZaino stato = new StatoZaino(id, peso, val, new List<int>());
                nodiCreati.Add(id, new Nodo<StatoZaino>(stato));
                righe.Add(parti);
            }

            // 2. Ricostruzione dei legami (Linker)
            foreach (var parti in righe)
            {
                int idPadre = int.Parse(parti[0]);
                int idSin = int.Parse(parti[3]);
                int idDes = int.Parse(parti[4]);

                if (idSin != -1) nodiCreati[idPadre].Sinistro = nodiCreati[idSin];
                if (idDes != -1) nodiCreati[idPadre].Destro = nodiCreati[idDes];
            }

            // Assumiamo che il primo nodo nel file sia sempre la radice
            return nodiCreati[0];
        }

        // Metodo di stampa (lo stesso della lezione precedente)
        static void StampaAlbero(Nodo<StatoZaino> n, string ind, string pref)
        {
            if (n == null) return;
            Console.WriteLine($"{ind}{pref}[V:{n.Dati.ValoreAccumulato} P:{n.Dati.PesoAccumulato}]");
            StampaAlbero(n.Sinistro, ind + "  ", "SI -> ");
            StampaAlbero(n.Destro, ind + "  ", "NO -> ");
        }
    }
}