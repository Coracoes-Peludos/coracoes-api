using CoracoesPeludos.Classes.Address;
using CoracoesPeludos.Classes.File;
using CoracoesPeludos.Classes.Phone;

namespace CoracoesPeludos.Classes.Ong.Dtos;

public class OngDto
{
    public required OngClass Ong { get; set; }
    public List<PhoneClass> Phones = new List<PhoneClass>();
    public List<FileClass> Files = new List<FileClass>();
    public List<AddressClass> Addresses = new List<AddressClass>();
}
