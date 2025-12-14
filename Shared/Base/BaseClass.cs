namespace CoracoesPeludos.Shared.Base;

public abstract class BaseClass
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? CreateBy { get; set; }
    public string? UpdateBy { get; set; }
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime? Updated { get; set; }
    public bool Excluded { get; set; } = false;
}
