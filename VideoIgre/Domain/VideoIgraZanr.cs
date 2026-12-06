using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class VideoIgraZanr
    {
        public int VideoIgraId { get; set; }
        public VideoIgra VideoIgra { get; set; } = null!;
        public int ZanrId { get; set; }
        public Zanr Zanr { get; set; } = null!;
        public bool Primarni { get; set; }
    }
}
