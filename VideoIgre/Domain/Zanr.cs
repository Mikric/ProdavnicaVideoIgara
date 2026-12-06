using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Zanr
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public List<VideoIgraZanr> VideoIgraZanrovi { get; set; } = [];
    }
}
