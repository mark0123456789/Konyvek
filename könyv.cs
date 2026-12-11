
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Konyvek
{
    public class könyv
    {
        [JsonPropertyName("cim")]
        public string cim { get; set; }

        [JsonPropertyName("szerzok")]
        public List<string> szerzok { get; set; }

        [JsonPropertyName("oldalszam")]
        public int oldalszam { get; set; }

        [JsonPropertyName("kategoriak")]
        public List<string> kategoriak { get; set; }

        [JsonPropertyName("kiado")]
        public kiado kiado { get; set; }

        [JsonPropertyName("ar")]
        public int ar { get; set; }

        [JsonPropertyName("elkeszult")]
        public bool elkeszult { get; set; }

       
        public könyv()
        {
            cim = "";
            szerzok = new List<string>();
            kategoriak = new List<string>();
            kiado = new kiado();
        }

        
        public könyv(string cim, List<string> szerzok,
            int oldalszam, List<string> kategoriak,
            kiado kiado, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.kiado = kiado;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }

        public override string ToString()
        {
            return cim;
        }
    }

    public class kiado
    {
        [JsonPropertyName("nev")]
        public string nev { get; set; }

        [JsonPropertyName("kiadas_ev")]
        public int kiadas_ev { get; set; }

        [JsonPropertyName("orszag")]
        public string orszag { get; set; }

        public kiado()
        {
            nev = "";
            orszag = "";
        }

        public kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }

        public override string ToString()
        {
            return nev + " , " + kiadas_ev + " , " + orszag;
        }
    }
}
