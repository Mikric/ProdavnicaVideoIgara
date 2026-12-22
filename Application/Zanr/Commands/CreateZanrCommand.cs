using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Zanrovi.Commands;

public class CreateZanrCommand : IRequest<int>
{
    public string Naziv { get; set; } = "";
}

public class CreateZanrValidator : AbstractValidator<CreateZanrCommand>
{
    public CreateZanrValidator()
    {
        RuleFor(x => x.Naziv).NotEmpty().MaximumLength(100);
    }
}

public class CreateZanrCommandHandler : IRequestHandler<CreateZanrCommand, int>
{
    private readonly VideoIgreContext _context;
    private readonly IValidator<CreateZanrCommand> _validator;

    public CreateZanrCommandHandler(VideoIgreContext context, IValidator<CreateZanrCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<int> Handle(CreateZanrCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var naziv = request.Naziv.Trim();

        var duplikat = await _context.Zanrovi
            .AnyAsync(z => z.Naziv == naziv, cancellationToken);

        if (duplikat)
            throw new ZanrVecPostojiException(naziv);

        var zanr = new Zanr { Naziv = naziv };

        _context.Zanrovi.Add(zanr);
        await _context.SaveChangesAsync(cancellationToken);

        return zanr.Id;
    }
}