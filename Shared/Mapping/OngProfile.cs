using AutoMapper;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Animal.Dtos;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Branches;
using CoracoesPeludos.Classes.Ong.Coordenador;
using CoracoesPeludos.Classes.Ong.Dtos;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.SocialMedia;

namespace CoracoesPeludos.Shared.Mapping;

public class OngProfile : Profile
{
    public OngProfile()
    {
        // Mapeamento principal da entidade para DTO
        CreateMap<OngClass, OngListDto>()
            // Propriedades básicas
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Observation, opt => opt.MapFrom(src => src.Observation))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
            .ForMember(dest => dest.InactiveReason, opt => opt.MapFrom(src => src.InactiveReason))
            .ForMember(dest => dest.CompletedCad, opt => opt.MapFrom(src => src.CompletedCad))
            .ForMember(dest => dest.HasBranches, opt => opt.MapFrom(src => src.HasBranches))
            .ForMember(dest => dest.StepProgress, opt => opt.MapFrom(src => src.StepProgress))

            // Propriedades de relacionamento
            .ForMember(dest => dest.CoordenadorName,
                opt => opt.MapFrom(src => src.Coordenador != null ? src.Coordenador.Name : null))
            .ForMember(dest => dest.Coordenador,
                opt => opt.MapFrom(src => src.Coordenador))
            .ForMember(dest => dest.Addresses,
                opt => opt.MapFrom(src => src.Addresses))
            .ForMember(dest => dest.SocialMedias,
                opt => opt.MapFrom(src => src.Socials))
            .ForMember(dest => dest.Phones,
                opt => opt.MapFrom(src => src.Phones))
            .ForMember(dest => dest.ProfilePicture,
                opt => opt.MapFrom(src => src.ProfilePicture))
            // .ForMember(dest => dest.Animals,
            //     opt => opt.MapFrom(src => src.Animals))
            // .ForMember(dest => dest.Files,
            //     opt => opt.MapFrom(src => src.Files))
            .ForMember(dest => dest.Branches,
                opt => opt.MapFrom(src => src.Branches));

        // Mapeamentos aninhados
        CreateMap<CoordenadorClass, CoordenadorDto>();
        CreateMap<FileClass, FileDto>();
        CreateMap<PhoneClass, PhoneDto>();
        CreateMap<AddressClass, AddressDto>()
            .ForMember(dest => dest.Number,
                opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Number) ? null : src.Number))
            .ForMember(dest => dest.Complement,
                opt => opt.MapFrom(src => string.IsNullOrEmpty(src.Complement) ? null : src.Complement));
        CreateMap<SocialMediaClass, SocialMediaDto>();
        CreateMap<OngBranchesClass, BranchesDto>();

        // Adicione também o mapeamento para AnimalClass se necessário
        // CreateMap<AnimalClass, AnimalDto>(); // Descomente se tiver um AnimalDto
    }
}
