using Microsoft.Extensions.DependencyInjection;
using SocialNetwork.Application.Contracts.Entities;
using SocialNetwork.Application.Mapping;
using SocialNetwork.Application.Response;
using SocialNetwork.Application.Services;
using SocialNetwork.Persistance.Interfaces;
using SocialNetwork.Persistance.Repositories;
using SocialNetwork.Persistance.Validate;

namespace SocialNetwork.IOC.Dependencies.Entities
{
    public static class EntitiesDependencies
    {
        public static void AllEntitiesDependecies(this IServiceCollection services)
        {
            //Repositories
            services.AddScoped<IAmigosRepository, AmigosRepository>();
            services.AddScoped<IPublicacionesRepository, PublicacionesRepository>();
            services.AddScoped<IComentariosRepository, ComentariosRepository>();
            
            //Services
            services.AddTransient<IAmigosService, AmigosService>();
            services.AddTransient<AuthenticationResponse>();
            services.AddTransient<IPublicacionesService, PublicacionesService>();
            services.AddTransient<IComentariosService, ComentariosService>();
            services.AddTransient<IUsuariosService, UsuariosService>();

            //AutoMapper
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            services.AddAutoMapper(typeof(AllDboMapping));
            services.AddAutoMapper(typeof(IdentityMapping));

            //Validations
            services.AddScoped<AmigosValidate>();
            services.AddScoped<PublicacionesValidate>();
            services.AddScoped<ComentariosValidate>();
        }
    }
}
