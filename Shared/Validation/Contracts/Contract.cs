using Shared.Notifications;

namespace CoracoesPeludos.Shared.Validation.Contracts
{
  public abstract class Contract : Notifiable
  {
    protected Contract()
    {
      ValidationContract = new ValidationContract();
    }

    public ValidationContract ValidationContract { get; set; }
  }
}
