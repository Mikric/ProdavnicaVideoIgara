using System;
using System.Collections.Generic;
using System.Text;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.VideoIgre.Queries;

public record VideoIgraPretragaDto(int Id, string Naziv, string Opis);

public class PretragaVideoIgraQuery : IRequest<List<VideoIgraPretragaDto>>
{
    public string Q { get; set; } = "";
}

public class PretragaVideoIgraQueryHandler
    : IRequestHandler<PretragaVideoIgraQuery, List<VideoIgraPretragaDto>>
{
    private readonly VideoIgreContext _context;

    public PretragaVideoIgraQueryHandler(VideoIgreContext context)
    {
        _context = context;
    }

    public async Task<List<VideoIgraPretragaDto>> Handle(
        PretragaVideoIgraQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Q))
            return [];

        return await _context.VideoIgre
            .AsNoTracking()
            .Where(v => v.Naziv.Contains(request.Q) || v.Opis.Contains(request.Q))
            .OrderBy(v => v.Naziv)
            .Select(v => new VideoIgraPretragaDto(v.Id, v.Naziv, v.Opis))
            .ToListAsync(cancellationToken);
    }
}
