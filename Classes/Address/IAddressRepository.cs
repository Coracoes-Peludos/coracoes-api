using CoracoesPeludos.Classes.Address.Commands;
using CoracoesPeludos.Enums;

namespace CoracoesPeludos.Classes.Address;

public interface IAddressRepository
{
    Task<AddressClass> CreateAsync(AddressClass obj);
    Task<AddressClass?> GetByIdAsync(Guid id);
    Task<AddressClass?> UpdateAsync(Guid? id, AddressClass obj);
    Task<AddressClass?> CreateWithEntityAsync(Guid? entityId, AddressClass obj);
    Task<AddressClass?> DeleteLogicalAsync(Guid id, string updatedBy = "");
    Task CreateOrUpdateByCommand(List<AddressCommand> cmdAddress, Guid entityId, EntityTypeEnum entityType);
    Task<AddressClass> CreateByCommand(AddressCommand cmd, Guid entityId, EntityTypeEnum entityType);
}
