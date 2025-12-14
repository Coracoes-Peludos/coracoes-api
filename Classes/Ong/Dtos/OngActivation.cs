using CoracoesPeludos.Classes.User;
using CoracoesPeludos.Classes.User.DTO;

namespace CoracoesPeludos.Classes.Ong.Dtos;

public class OngActivation
{
    public Guid ongId { get; set; }
    public string ongName { get; set; }
    public UserDTO UserDto { get; set; }
    public string Codigo { get; set; }
}
