using AutoMapper;
using SocialNetwork.Application.Dtos.Entities;
using SocialNetwork.Application.Model.ViewModel;
using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Persistance.Models;

namespace SocialNetwork.Application.Mapping
{
    public class AllDboMapping : Profile
    {
        public AllDboMapping()
        {
            CreateMap<Amigos, AmigosDto>()
                .ReverseMap();

            CreateMap<Comentarios, ComentariosModels>()
                .ReverseMap();
            CreateMap<ComentariosModels,  ComentariosDto>()
                .ReverseMap();
            CreateMap<Comentarios, ComentariosDto>()
                .ReverseMap();

            CreateMap<Publicaciones, PublicacionesDto>()
                .ReverseMap();

            CreateMap<PublicacionesModel, PublicacionesViewModel>()
                .ReverseMap();
        }
    }
}
