using System.Collections.Generic;
using System.Threading.Tasks;
using ClinicAppointmentSystem.Models;
using ClinicAppointmentSystem.ViewModels;

namespace ClinicAppointmentSystem.Services
{
    public interface IPatientService
    {
        Task<IEnumerable<Patient>> GetAllPatientsAsync();
        Task<Patient> GetPatientByIdAsync(int id);
        Task<Patient> CreatePatientAsync(PatientCreateViewModel model);
        Task UpdatePatientAsync(int id, PatientUpdateViewModel model);
        Task DeletePatientAsync(int id);
        Task<bool> PatientExistsAsync(int id);
    }
}