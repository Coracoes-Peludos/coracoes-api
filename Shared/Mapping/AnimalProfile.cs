using AutoMapper;

using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Adopter;
using CoracoesPeludos.Classes.Adopter.Dtos;
using CoracoesPeludos.Classes.Animal;
using CoracoesPeludos.Classes.Animal.Dtos;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Dtos;

using AddressDto = CoracoesPeludos.Classes.Ong.Dtos.AddressDto;

namespace CoracoesPeludos.Shared.Mapping;

public class AnimalProfile : Profile
{
    public AnimalProfile()
    {
        CreateMap<AnimalClass, AnimalListDto>()
            .ForMember(dest => dest.OngName,
                opt => opt.MapFrom(src => src.OngClass != null ? src.OngClass.Name : null))
            .ForMember(dest => dest.Ong,
                opt => opt.MapFrom(src => src.OngClass))
            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => src.Address))
            .ForMember(dest => dest.Photos,
                opt => opt.MapFrom(src => src.Files));

        CreateMap<FileClass, FileDto>();

        CreateMap<AddressClass, AddressDto>();

        CreateMap<AdopterClass, AdopterDto>();

        CreateMap<OngClass, OngMinimalListDto>()
            .ForMember(dest => dest.Addresses,
                opt => opt.MapFrom(src => src.Addresses))
            .ForMember(dest => dest.SocialMedias,
                opt => opt.MapFrom(src => src.Socials))
            .ForMember(dest => dest.ProfilePicture,
                opt => opt.MapFrom(src => src.ProfilePicture))
            .ForMember(dest => dest.Phones,
                opt => opt.MapFrom(src => src.Phones));
    }
}
