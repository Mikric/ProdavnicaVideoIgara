using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Izdavac
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Drzava { get; set; } = string.Empty;
        public List<VideoIgra> VideoIgre { get; set; } = [];
    }
}
