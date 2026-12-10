namespace RepterApp
{
    public class Jarat
    {
        public string JaratSzam { get; set; }
        public string Legitarsasag { get; set; }
        public string Celallomas { get; set; }

        public int TavolsagKm { get; set; }
        public int UtasokSzama { get; set; }
        public int JegyArEur { get; set; }

        public bool Pontos { get; set; }

        public Jarat(string _jaratSzam, string _legitarsasag, string _celallomas, int _tavolsagKm, int _utasokSzama,  int _jegyArEur, bool _pontos)
        {
            JaratSzam = _jaratSzam;
            Legitarsasag = _legitarsasag;
            Celallomas = _celallomas;
            TavolsagKm = _tavolsagKm;
            UtasokSzama = _utasokSzama;
            JegyArEur = _jegyArEur;
            Pontos = _pontos;
        }

        public override string ToString()
        {
            return $"{JaratSzam} - {Legitarsasag} -> {Celallomas} ({TavolsagKm} km) | Utasok: {UtasokSzama} fő | Ár: {JegyArEur} EUR";
        }
    }
}
