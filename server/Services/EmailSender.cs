using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using server.Models;

namespace server.Services;

public interface IEmailSender
{
  Task SendOrderConfirmationAsync(Order order);
}

public class EmailSender : IEmailSender
{
  private readonly SmtpSettings _settings;
  private readonly ILogger<EmailSender> _logger;

  public EmailSender(IOptions<SmtpSettings> options, ILogger<EmailSender> logger)
  {
    _settings = options.Value;
    _logger = logger;
  }

  public async Task SendOrderConfirmationAsync(Order order)
  {
    if (string.IsNullOrWhiteSpace(_settings.Host))
    {
      _logger.LogWarning("SMTP host is not configured. Order confirmation email will not be sent.");
      return;
    }

    var mailMessage = new MailMessage
    {
      From = new MailAddress(_settings.From),
      Subject = $"Your order {order.OrderNumber}",
      Body = BuildMessageBody(order),
      IsBodyHtml = false,
    };

    mailMessage.To.Add(order.Email);

    if (!string.IsNullOrWhiteSpace(_settings.AdminEmail))
    {
      mailMessage.CC.Add(_settings.AdminEmail);
    }

    using var smtpClient = new SmtpClient(_settings.Host, _settings.Port)
    {
      EnableSsl = _settings.EnableSsl,
    };

    if (!string.IsNullOrWhiteSpace(_settings.Username) && !string.IsNullOrWhiteSpace(_settings.Password))
    {
      smtpClient.Credentials = new NetworkCredential(_settings.Username, _settings.Password);
      smtpClient.UseDefaultCredentials = false;
    }

    try
    {
      await smtpClient.SendMailAsync(mailMessage);
      _logger.LogInformation("Order confirmation email sent to {Email} for order {OrderNumber}.", order.Email, order.OrderNumber);
    }
    catch (Exception exception)
    {
      _logger.LogWarning(exception, "Unable to send order confirmation email for order {OrderNumber}.", order.OrderNumber);
    }
  }

  private static string BuildMessageBody(Order order)
  {
    var lines = new List<string>
        {
            $"Order Number: {order.OrderNumber}",
            $"Customer: {order.CustomerName}",
            $"Email: {order.Email}",
            $"Shipping Address: {order.ShippingAddress}",
            $"Status: {order.Status}",
            $"Created At: {order.CreatedAt:u}",
            string.Empty,
            "Items:",
        };

    foreach (var item in order.Items)
    {
      lines.Add($"- {item.Product.Name} x{item.Quantity} @ {item.UnitPrice:C} = {item.Quantity * item.UnitPrice:C}");
    }

    lines.Add(string.Empty);
    lines.Add($"Order Total: {order.TotalAmount:C}");
    return string.Join(Environment.NewLine, lines);
  }
}
