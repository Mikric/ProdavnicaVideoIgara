using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.VideoIgre.Queries
{
    public class GetVideoIgraByIdQuery: IRequest<VideoIgraDetailsDto?>
    {
        public int Id { get; set; }
    }

    public class GetVideoIgraByIdQueryHandler : IRequestHandler<GetVideoIgraByIdQuery, VideoIgraDetailsDto?>
    {

        private readonly VideoIgreContext context;

        public GetVideoIgraByIdQueryHandler(VideoIgreContext context)
        {
            this.context = context;
        }

        public async Task<VideoIgraDetailsDto?> Handle(GetVideoIgraByIdQuery request, CancellationToken cancellationToken)
        {
            var vi = await context.VideoIgre
                .Where(x => x.Id == request.Id)
                .Select(x => new VideoIgraDetailsDto(x.Id, x.Naziv, x.Opis, x.Izdavac.Naziv, x.GodinaIzdavanja, x.Cena, x.VideoIgraZanrovi
                        .Select(vz => new VideoIgraZanrDto(vz.Zanr.Naziv, vz.Primarni))
                        .ToList()))
                .SingleOrDefaultAsync(cancellationToken);
            return vi;

        }
    }
}
