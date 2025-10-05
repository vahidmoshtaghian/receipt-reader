#nullable disable
namespace Core.Domain.Setting;

public class RabbitMqConfig
{
    public string Host { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public int Port { get; set; }
}