namespace server.Models;

public class SmtpSettings
{
  public string From { get; set; } = string.Empty;
  public string AdminEmail { get; set; } = string.Empty;
  public string Host { get; set; } = string.Empty;
  public int Port { get; set; } = 25;
  public bool EnableSsl { get; set; }
  public string? Username { get; set; }
  public string? Password { get; set; }
}
