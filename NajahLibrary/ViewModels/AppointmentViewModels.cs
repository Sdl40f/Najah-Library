using System.ComponentModel.DataAnnotations;
using SmartAdmin.Domain.Entities;

namespace SmartAdmin.ViewModels;

public class BookAppointmentViewModel
{
    [Required(ErrorMessage = "يرجى اختيار الخدمة")]
    public int ServiceId { get; set; }

    [Required(ErrorMessage = "يرجى اختيار التاريخ")]
    [DataType(DataType.Date)]
    public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "يرجى اختيار الساعة")]
    public TimeSpan AppointmentTime { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public IEnumerable<Service> AvailableServices { get; set; } = [];
    public IEnumerable<TimeSpan> AvailableSlots { get; set; } = [];
}

public class AppointmentListViewModel
{
    public IEnumerable<Appointment> Appointments { get; set; } = [];
    public DateTime SelectedDate { get; set; } = DateTime.Today;
}
