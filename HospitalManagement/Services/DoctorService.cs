using HospitalManagement.Models.DTOs;
using HospitalManagement.Models.Enums;
using HospitalManagement.Repositories;

namespace HospitalManagement.Services
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetActiveAsync();
        Task<IEnumerable<DoctorGroupDto>> GetActiveGroupedAsync();
    }

    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;

        public DoctorService(IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task<IEnumerable<DoctorDto>> GetActiveAsync()
        {
            var doctors = await _doctorRepository.GetByStatusAsync((int)DoctorStatus.Active);
            return doctors.Select(d => new DoctorDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Specialization = d.Specialization
            });
        }

        /// <summary>
        /// Active doctors grouped by specialization. Groups keep the order in which
        /// their first doctor was added (doctors come ordered by Id); doctors without
        /// a specialization go last under "Other".
        /// </summary>
        public async Task<IEnumerable<DoctorGroupDto>> GetActiveGroupedAsync()
        {
            const string otherGroup = "Other";
            var doctors = await GetActiveAsync();

            return doctors
                .GroupBy(d => string.IsNullOrWhiteSpace(d.Specialization) ? otherGroup : d.Specialization.Trim(),
                         StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key.Equals(otherGroup, StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                .Select(g => new DoctorGroupDto
                {
                    Specialization = g.Key,
                    Doctors = g.ToList()
                })
                .ToList();
        }
    }
}
