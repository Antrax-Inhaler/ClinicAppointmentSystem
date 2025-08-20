using System.Collections.Generic;
using System.Threading.Tasks;
using ClinicAppointmentSystem.Models;

namespace ClinicAppointmentSystem.Repositories
{
    public interface IPatientRepository : IRepository<Patient>
    {
        Task<IEnumerable<Patient>> GetPatientsWithAppointmentsAsync();
        Task<Patient> GetPatientWithAppointmentsAsync(int id);
        Task<bool> EmailExistsAsync(string email);
    }
}