using ClinicalBookingSystem.DTOs;
using ClinicalBookingSystem.Models;

namespace ClinicalBookingSystem.Services
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAvailableTimeSlotAsync();
        Task<ServiceResponse> CreateAppointmentAsync(Appointment appointments);
        Task<ServiceResponse> CheckAvailabilityAsync(Appointment appointments);
        Task<ServiceResponse> UpdateAppointmentAsync(Appointment appointments);
        Task<ServiceResponse> CancelAppointmentAsync(Appointment appointments);

       
    }
}
