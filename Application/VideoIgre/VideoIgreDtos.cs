using System;
using System.Collections.Generic;
using System.Text;

namespace Application.VideoIgre
{
    public record VideoIgraListItemDto(int Id, string Naziv, string Izdavac, int GodinaIzdavanja, decimal Cena, string? PrimarniZanr);

    public record VideoIgraDetailsDto(int Id, string Naziv, string Opis, string Izdavac, int GodinaIzdavanja, decimal Cena, List<VideoIgraZanrDto> Zanrovi);
    public record VideoIgraZanrDto(string Naziv, bool Primarni);    
}
