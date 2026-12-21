using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

namespace Application.VideoIgre.Commands;

public class GenerisiEmbeddingeCommand : IRequest<int> { }

public class GenerisiEmbeddingeCommandHandler : IRequestHandler<GenerisiEmbeddingeCommand, int>
{
    private readonly VideoIgreContext _context;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _generator;

    public GenerisiEmbeddingeCommandHandler(VideoIgreContext context,
        IEmbeddingGenerator<string, Embedding<float>> generator)
    {
        _context = context;
        _generator = generator;
    }

    public async Task<int> Handle(GenerisiEmbeddingeCommand request, CancellationToken ct)
    {
        var igre = await _context.VideoIgre.Where(v => v.Embedding == null).ToListAsync(ct);

        foreach (var v in igre)
        {
            var vektor = await _generator.GenerateVectorAsync(
                $"search_document: {v.Naziv}. {v.Opis}", cancellationToken: ct);
            v.Embedding = EmbeddingHelper.ToBytes(vektor);
        }

        await _context.SaveChangesAsync(ct);
        return igre.Count;
    }
}