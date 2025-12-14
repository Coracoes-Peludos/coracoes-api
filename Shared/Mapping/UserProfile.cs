// Shared/Mapping/UserProfile.cs

using AutoMapper;

using CoracoesPeludos.Classes.Ong;
using CoracoesPeludos.Classes.Ong.Dtos;
using CoracoesPeludos.Classes.Phone;
using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Classes.User.DTO;

namespace CoracoesPeludos.Shared.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        // Mapeamento de UserClass para UserListDto
        CreateMap<UserClass, UserListDto>()
            .ForMember(dest => dest.Permissions,
                opt => opt.MapFrom(src => src.Permissions.Select(p => p.Permission.ToString()).ToList()))
            .ForMember(dest => dest.OngName,
                opt => opt.MapFrom(src => src.Ong != null ? src.Ong.Name : null))
            .ForMember(dest => dest.PhoneNumber,
                opt => opt.MapFrom(src => src.Phone != null ? src.Phone.Number : null))
            .ForMember(dest => dest.IsWhatsapp,
                opt => opt.MapFrom(src => src.Phone != null ? src.Phone.IsWhatsapp : (bool?)null))
            .ForMember(dest => dest.IsActive,
                opt => opt.MapFrom(src => src.isActive))
            .ForMember(dest => dest.CreatedAt, // Mapeamento explícito para CreatedAt
                opt => opt.MapFrom(src => src.Created))
            .ForMember(dest => dest.UpdatedAt, // Mapeamento explícito para UpdatedAt
                opt => opt.MapFrom(src => src.Updated))
            .ForMember(dest => dest.ProfilePictureUrl,
                opt => opt.MapFrom(src => src.Ong.ProfilePicture != null ? src.Ong.ProfilePicture.Url : null));

        // Mapeamento de UserClass para UserDetailDto
        CreateMap<UserClass, UserDetailDto>()
            .IncludeBase<UserClass, UserListDto>()
            .ForMember(dest => dest.HasPassword,
                opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Password)))
            .ForMember(dest => dest.FirstAccessCode,
                opt => opt.MapFrom(src => src.FirstAccessCode))
            .ForMember(dest => dest.LastLoginAt,
                opt => opt.Ignore()) // Preencher conforme sua lógica de login
            .ForMember(dest => dest.LoginCount,
                opt => opt.Ignore());

        // Mapeamento de CreateUserDto para UserClass
        CreateMap<CreateUserDto, UserClass>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(_ => Guid.NewGuid()))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Password,
                opt => opt.MapFrom(src =>
                    !string.IsNullOrEmpty(src.Password) ? BCrypt.Net.BCrypt.HashPassword(src.Password) : null))
            .ForMember(dest => dest.isActive,
                opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.OngId,
                opt => opt.MapFrom(src => src.OngId))
            .ForMember(dest => dest.FirstAccessCode,
                opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.Password) ? GenerateFirstAccessCode() : null))
            .ForMember(dest => dest.Permissions,
                opt => opt.Ignore()) // Será tratado manualmente no serviço
            .ForMember(dest => dest.Phone,
                opt => opt.Ignore()); // Será tratado manualmente no serviço

        // Mapeamento de UpdateUserDto para UserClass
        CreateMap<UpdateUserDto, UserClass>()
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.isActive,
                opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.OngId,
                opt => opt.MapFrom(src => src.OngId))
            .ForMember(dest => dest.Permissions,
                opt => opt.Ignore()) // Será tratado manualmente no serviço
            .ForMember(dest => dest.Phone,
                opt => opt.Ignore()) // Será tratado manualmente no serviço
            .ForMember(dest => dest.Updated,
                opt => opt.MapFrom(_ => DateTime.UtcNow));

        // Mapeamento de UserPermission para PermissionDto
        CreateMap<UserPermission, PermissionDto>()
            .ForMember(dest => dest.Permission,
                opt => opt.MapFrom(src => src.Permission.ToString()));

        // Mapeamento de PhoneClass para PhoneDto (se necessário)
        CreateMap<PhoneClass, PhoneDto>()
            .ForMember(dest => dest.Number,
                opt => opt.MapFrom(src => src.Number))
            .ForMember(dest => dest.IsWhatsapp,
                opt => opt.MapFrom(src => src.IsWhatsapp))
            .ForMember(dest => dest.Label,
                opt => opt.MapFrom(src => src.Label));

        // Mapeamento de OngClass para OngMinimalDto (para informações básicas de ONG)
        CreateMap<OngClass, OngMinimalDto>()
            .ForMember(dest => dest.Id,
                opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name,
                opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.ProfilePictureUrl,
                opt => opt.MapFrom(src => src.ProfilePicture != null ? src.ProfilePicture.Url : null));
    }

    // Método auxiliar para gerar código de primeiro acesso
    private string GenerateFirstAccessCode()
    {
        return Guid.NewGuid().ToString("N")[..8].ToUpper();
    }
}
