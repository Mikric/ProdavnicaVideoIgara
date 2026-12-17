using System;
using System.Collections.Generic;
using System.Text;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.VideoIgre.Queries
{
    public class SearchVideoIgraQuery : IRequest<List<VideoIgraListItemDto>>
    {
        public string? Naziv {  get; set; }
        public string? Zanr { get; set; }
    }

    public class SearchVideoIgraQueryHandler : IRequestHandler<SearchVideoIgraQuery, List<VideoIgraListItemDto>>
    {
        private readonly VideoIgreContext _context;

        public SearchVideoIgraQueryHandler(VideoIgreContext context)
        {
            _context = context;
        }

        public async Task<List<VideoIgraListItemDto>> Handle(SearchVideoIgraQuery request, CancellationToken cancellationToken)
        {
            var query = _context.VideoIgre.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Naziv))
                query = query.Where(v => v.Naziv.Contains(request.Naziv));

            if (!string.IsNullOrWhiteSpace(request.Zanr))
                query = query.Where(v => v.Zanrovi.Any(z => z.Naziv.Contains(request.Zanr)));

            return await query
                .OrderBy(v => v.Naziv)
                .Select(v => new VideoIgraListItemDto(
                    v.Id,
                    v.Naziv,
                    v.Izdavac.Naziv,
                    v.GodinaIzdavanja,
                    v.Cena,
                    v.VideoIgraZanrovi
                        .Where(vz => vz.Primarni)
                        .Select(vz => vz.Zanr.Naziv)
                        .FirstOrDefault()))
                .ToListAsync(cancellationToken);
        }
    }
}
