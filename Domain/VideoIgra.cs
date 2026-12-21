using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VideoIgra
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;
        public int GodinaIzdavanja { get; set; }
        public decimal Cena { get; set; }
        public Izdavac Izdavac { get; set; } = null!;
        public int IzdavacId { get; set; }
        public List<VideoIgraZanr> VideoIgraZanrovi { get; set; } = [];
        public List<Zanr> Zanrovi { get; set; } = [];
        public byte[]? Embedding { get; set; }
    }
}
