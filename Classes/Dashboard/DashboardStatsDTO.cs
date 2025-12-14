namespace CoracoesPeludos.Classes.Dashboard;

public class AdminDashboardStats
{
    public OrganizationStats Organizations { get; set; } = new();
    public UserStats Users { get; set; } = new();
    public AnimalStats Animals { get; set; } = new();
    public AdoptionStats Adoptions { get; set; } = new();
    public LostFoundStats LostFound { get; set; } = new();
}

public class OrganizationStats
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
}

public class UserStats
{
    public int Total { get; set; }
    public int Admins { get; set; }
    public int Active { get; set; }
}

public class AnimalStats
{
    public int Total { get; set; }
    public int Available { get; set; }
    public int Adopted { get; set; }
}

public class AdoptionStats
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Approved { get; set; }
    public int Rejected { get; set; }
}

public class LostFoundStats
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Resolved { get; set; }
}
