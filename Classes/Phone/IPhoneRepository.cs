using CoracoesPeludos.Classes.Phone.Commands;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Phone;

public interface IPhoneRepository
{
    Task<PhoneClass?> CreateAsync(PhoneClass obj);
    Task<PhoneClass?> GetByIdAsync(Guid id);
    Task<PhoneClass?> UpdateAsync(Guid? id, PhoneClass obj);
    Task<PhoneClass?> CreateWithEntityAsync(Guid? entityId, PhoneClass obj);
    Task<PhoneClass> DeleteLogicalAsync(Guid id, string updatedBy = "");
    Task CreateOrUpdateByCommand(List<PhoneCommand> cmdPhones, Guid entityId, EntityTypeEnum entityType);
}
