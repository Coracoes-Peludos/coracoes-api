using AutoMapper;

using CoracoesPeludos.Classes;
using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.Animal.Dtos;
using CoracoesPeludos.Classes.Dtos;
using CoracoesPeludos.Classes.File;

using AddressDto = CoracoesPeludos.Classes.Adopter.Dtos.AddressDto;

namespace CoracoesPeludos.Shared.Mapping;

public class LostFoundProfile : Profile
{
    public LostFoundProfile()
    {
        CreateMap<LostFoundAnimalClass, LostFoundAnimalListDto>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
            .ForMember(dest => dest.Photos, opt => opt.MapFrom(src => src.Photos));

        CreateMap<FileClass, FileDto>();
        CreateMap<AddressClass, AddressDto>();
    }
}
