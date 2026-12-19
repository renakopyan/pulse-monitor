using System.ComponentModel.DataAnnotations;
using PulseMonitor.Api.Validation;
namespace PulseMonitor.Api.Contracts.Requests;

public abstract class MonitorRequest
{
    [Required(ErrorMessage = "Название обязательно")]
    public required string Name { get; set; }
    
    [Required(ErrorMessage = "URL обязателен")]
    [HttpUrl(ErrorMessage = "Укажите корректный HTTP или HTTPS URL")]
    public required string Url { get; set; }
    
    [Range(10, 3600, ErrorMessage = "Интервал от 10 до 3600 секунд")]
    public abstract int IntervalSeconds  { get; set; }
}