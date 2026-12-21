using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Application.VideoIgre.Commands;

public record ZanrZaIgruDto(int ZanrId, bool Primarni);

public class CreateVideoIgraCommand : IRequest<int>
{
    public string Naziv { get; set; } = "";
    public string Opis { get; set; } = "";
    public int GodinaIzdavanja { get; set; }
    public decimal Cena { get; set; }
    public int IzdavacId { get; set; }
    public List<ZanrZaIgruDto> Zanrovi { get; set; } = [];
}

public class CreateVideoIgraValidator : AbstractValidator<CreateVideoIgraCommand>
{
    public CreateVideoIgraValidator()
    {
        RuleFor(x => x.Naziv).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Opis).NotEmpty();
        RuleFor(x => x.GodinaIzdavanja).InclusiveBetween(1950, DateTime.Now.Year);
        RuleFor(x => x.Cena).GreaterThan(0);
        RuleFor(x => x.IzdavacId).GreaterThan(0);

        RuleFor(x => x.Zanrovi).NotEmpty();
        RuleFor(x => x.Zanrovi)
            .Must(z => z.Count(g => g.Primarni) == 1)
            .WithMessage("Tacno jedan zanr mora biti primarni.");
        RuleFor(x => x.Zanrovi)
            .Must(z => z.Select(g => g.ZanrId).Distinct().Count() == z.Count)
            .WithMessage("Isti zanr ne sme biti naveden vise puta.");
    }
}

public class CreateVideoIgraCommandHandler : IRequestHandler<CreateVideoIgraCommand, int>
{
    private readonly VideoIgreContext _context;
    private readonly IValidator<CreateVideoIgraCommand> _validator;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _generator;

    public CreateVideoIgraCommandHandler(VideoIgreContext context, IValidator<CreateVideoIgraCommand> validator, IEmbeddingGenerator<string, Embedding<float>> generator)
    {
        _context = context;
        _validator = validator;
        _generator = generator;
    }

    public async Task<int> Handle(CreateVideoIgraCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var duplikat = await _context.VideoIgre.AnyAsync(
            v => v.Naziv == request.Naziv && v.GodinaIzdavanja == request.GodinaIzdavanja, cancellationToken
            );

        if (duplikat)
            throw new VideoIgraVecPostojiException(request.Naziv, request.GodinaIzdavanja);

        var izdavacPostoji = await _context.Izdavaci
            .AnyAsync(i => i.Id == request.IzdavacId, cancellationToken);

        if (!izdavacPostoji)
            throw new ReferencaNePostojiException($"Izdavac sa id {request.IzdavacId} ne postoji.");

        var zanrIds = request.Zanrovi.Select(z => z.ZanrId).ToList();
        var brojPostojecih = await _context.Zanrovi
            .CountAsync(z => zanrIds.Contains(z.Id), cancellationToken);
        if (brojPostojecih != zanrIds.Count)
            throw new ReferencaNePostojiException("Jedan ili vise zanrova ne postoji.");

        var vektor = await _generator.GenerateVectorAsync(
            $"search_document: {request.Naziv}. {request.Opis}", cancellationToken: cancellationToken);

        var igra = new VideoIgra
        {
            Naziv = request.Naziv,
            Opis = request.Opis,
            GodinaIzdavanja = request.GodinaIzdavanja,
            Cena = request.Cena,
            IzdavacId = request.IzdavacId,
            VideoIgraZanrovi = request.Zanrovi
                .Select(z => new VideoIgraZanr { ZanrId = z.ZanrId, Primarni = z.Primarni })
                .ToList(),
            Embedding = EmbeddingHelper.ToBytes(vektor)
        };

        _context.VideoIgre.Add(igra);
        await _context.SaveChangesAsync(cancellationToken);

        return igra.Id;
    }
}

