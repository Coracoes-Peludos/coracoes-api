namespace CoracoesPeludos.Classes.Animal.Commands;

public class ApproveAnimalAdoptionCommand
{
    public Guid AnimalId { get; set; }
    public Guid AdopterId { get; set; }
}
