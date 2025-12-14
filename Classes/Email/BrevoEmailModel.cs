namespace CoracoesPeludos.Classes.Email;

public class BrevoEmailModel
{
    public Sender sender { get; set; }
    public List<To> to { get; set; }
    public string subject { get; set; }
    public string htmlContent { get; set; }
}

public class Sender
{
    public string email { get; set; }
    public string name { get; set; }
}

public class To
{
    public string email { get; set; }
}
