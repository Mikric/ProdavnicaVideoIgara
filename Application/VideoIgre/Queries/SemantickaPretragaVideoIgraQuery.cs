using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using System.Numerics.Tensors;

namespace Application.VideoIgre.Queries;

public record VideoIgraSlicnaDto(int Id, string Naziv, string Opis, float Slicnost);

public class SemantickaPretragaVideoIgraQuery : IRequest<List<VideoIgraSlicnaDto>>
{
    public string Q { get; set; } = "";
}

public class SemantickaPretragaVideoIgraQueryHandler
    : IRequestHandler<SemantickaPretragaVideoIgraQuery, List<VideoIgraSlicnaDto>>
{
    private readonly VideoIgreContext _context;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _generator;

    public SemantickaPretragaVideoIgraQueryHandler(VideoIgreContext context,
        IEmbeddingGenerator<string, Embedding<float>> generator)
    {
        _context = context;
        _generator = generator;
    }

    public async Task<List<VideoIgraSlicnaDto>> Handle(
        SemantickaPretragaVideoIgraQuery request, CancellationToken ct)
    {
        var upit = await _generator.GenerateVectorAsync(
            $"search_query: {request.Q}", cancellationToken: ct);

        var igre = await _context.VideoIgre
            .AsNoTracking()
            .Where(v => v.Embedding != null)
            .Select(v => new { v.Id, v.Naziv, v.Opis, v.Embedding })
            .ToListAsync(ct);

        return igre
            .Select(v => new VideoIgraSlicnaDto(
                v.Id, v.Naziv, v.Opis,
                TensorPrimitives.CosineSimilarity(
                    upit.Span, EmbeddingHelper.ToFloats(v.Embedding!))))
            .OrderByDescending(v => v.Slicnost)
            .Take(5)
            .ToList();
    }
}