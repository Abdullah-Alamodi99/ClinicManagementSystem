using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IMedicalRecordService
    {
        Task<IEnumerable<MedicalRecordDto>> GetAllMedicalRecordsAsync();
        Task<MedicalRecord> GetMedicalRecordByIdAsync(int id, bool asNoTracking = true, string? includeProperties = null, bool ignoreQueryFilters = false);
        Task<IEnumerable<MedicalRecordDto>> GetDoctorMedicalRecordsByDoctorIdAsync(int doctorId);
        Task<IEnumerable<MedicalRecordDto>> GetMedicalRecordsByDoctorAndPatientAsync(int doctorId, int patientId);
        Task<IEnumerable<MedicalRecordDto>> GetPatientMedcialRecordsByIdAsync(int patientId);
        Task<(bool Success, string? ErrorMessage)> CreateMedicalRecordAsync(MedicalRecord medicalRecord, string createdByUserId);
        Task<(bool Success, string? ErrorMessage)> UpdateMedicalRecordAsync(MedicalRecord medicalRecord, string UpdatedByUserId, string actionName = "update");
        Task<(bool Success, string? ErrorMessage)> SoftDeleteMedicalRecordAsync(MedicalRecord medicalRecord, string performedByUserId, string reason);
        Task<MedicalRecordCardDto> GetMedicalRecordCardInfoByIdAsync(int medicalRecordId, bool ignoreQueryFilters = false);
        Task<bool> IsMedicalRecordExistByIdAsync(int medicalRecordId);
        // nurse vital signs
        Task<VitalSignDto?> GetVitalSignByIdAsync(int medicalRecordId);
        Task<(bool Success, string? ErrorMessage)> UpdateVitalSignAsync(VitalSignDto vitalSignDto, string performedByUserId);
        Task<IEnumerable<VitalSignDto?>> GetVitalSignsByNurseIdAsync(int nurseId, int? take = null);
        Task<VitalSignDto?> GetVitalSignForNurseByIdAsync(int? medicalRecordId, int nurseId);
        Task<(bool Success, string? ErrorMessage)> CreateVitalSignByNurseAsync(VitalSignDto vitalSignDto, int nurseId, string performedByUserId);
        Task<(bool Success, string? ErrorMessage)> UpdateVitalSignByNurseAsync(VitalSignDto vitalSignDto, int nurseId,  string performedByUserId);
        Task<IEnumerable<VitalSignDto?>> GetPatientVitalSignsAsync(int nurseId, int patientId, int? take = null);
        bool HasVitalSignChanges(VitalSignDto oldVitalSign, VitalSignDto newVitalSign);
        Task<int> CountAsync();
    }
}
