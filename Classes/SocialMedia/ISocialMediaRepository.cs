using CoracoesPeludos.Classes.Ong.Commands;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.SocialMedia;

public interface ISocialMediaRepository
{
    Task<SocialMediaClass> CreateAsync(SocialMediaClass socialMediaClass);
    Task<SocialMediaClass?> UpdateAsync(Guid? id, SocialMediaClass obj);
    Task<SocialMediaClass?> GetByIdAsync(Guid id);
    Task<SocialMediaClass?> CreateWithEntityAsync(Guid? entityId, SocialMediaClass obj);
    Task<SocialMediaClass?> DeleteLogicalAsync(Guid id, string updatedBy = "");
    Task CreateOrUpdateByCommand(List<SocialCommand> cmdSocials, Guid entityId, EntityTypeEnum entityType);
}
