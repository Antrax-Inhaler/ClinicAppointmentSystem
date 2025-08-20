using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClinicAppointmentSystem.Models;
using ClinicAppointmentSystem.Repositories;
using ClinicAppointmentSystem.ViewModels;

namespace ClinicAppointmentSystem.Services
{
    public class PatientService : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientService(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _patientRepository.GetAllAsync();
        }

        public async Task<Patient> GetPatientByIdAsync(int id)
        {
            return await _patientRepository.GetByIdAsync(id);
        }

        public async Task<Patient> CreatePatientAsync(PatientCreateViewModel model)
        {
            if (await _patientRepository.EmailExistsAsync(model.Email))
            {
                throw new ArgumentException("A patient with this email already exists.");
            }

            var patient = new Patient
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Address = model.Address
            };

            await _patientRepository.AddAsync(patient);
            return patient;
        }

        public async Task UpdatePatientAsync(int id, PatientUpdateViewModel model)
        {
            var patient = await _patientRepository.GetByIdAsync(id);
            if (patient == null)
            {
                throw new KeyNotFoundException($"Patient with ID {id} not found.");
            }

            patient.FirstName = model.FirstName;
            patient.LastName = model.LastName;
            patient.Phone = model.Phone;
            patient.DateOfBirth = model.DateOfBirth;
            patient.Address = model.Address;
            patient.UpdatedDate = DateTime.UtcNow;

            await _patientRepository.UpdateAsync(patient);
        }

        public async Task DeletePatientAsync(int id)
        {
            await _patientRepository.DeleteAsync(id);
        }

        public async Task<bool> PatientExistsAsync(int id)
        {
            return await _patientRepository.ExistsAsync(id);
        }
    }
}