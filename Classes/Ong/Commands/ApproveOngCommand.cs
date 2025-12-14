namespace CoracoesPeludos.Classes.Ong.Commands;

public class ApproveOngCommand
{
  public Guid OngId { get; set; }
  public bool IsApproved { get; set; }
  public string? RejectionReason { get; set; }
  public string? Observation { get; set; }
}
