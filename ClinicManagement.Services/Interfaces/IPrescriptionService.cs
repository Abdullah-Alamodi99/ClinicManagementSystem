using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IPrescriptionService
    {
        Task<IEnumerable<PrescriptionDto>> GetAllPrescriptionsAsync();
        Task<Prescription> GetPrescriptionByIdAsync(int prescriptionId, bool asNoTracking = true, string? includePrperties = null, bool ignoreQueryFilters = false);
        Task<IEnumerable<PrescriptionDto>> GetDoctorPrescriptionsByIdAsync(int doctorId);
        Task<IEnumerable<PrescriptionDto>> GetPatientPrescriptionsByPatientIdAsync(int patientId);
        Task<(bool Success, string? ErrorMessage)> CreatePrescriptionAsync(Prescription prescription, string createdByUserId);
        Task<(bool Success, string? ErrorMessage)> UpdatePrescriptionAsync(Prescription prescription, string updatedByUserId, string actionName = "update");
        Task<(bool Success, string? ErrorMessage)> SoftDeletePrescriptionAsync(Prescription prescription, string performedByUserId, string reason);
        Task<PrescriptionCardDto> GetPrescriptionCardInfoByIdAsync(int prescriptionId, bool ignoreQueryFilters = false);
        Task<PrescriptionPdfDto> GetPrescriptionPdfInfoByIdAsync(int prescriptionId, bool ignoreQueryFilters = false);
        Task<IEnumerable<PrescriptionDto>> GetDoctorPatientPrescriptionsAsync(int doctorId, int patientId);

        Task<(bool Success, string? ErrorMessage)> CancelPrescriptionAsync(Prescription prescription, string performedByUserId, string reason);
        Task<int> CountAsync();

    }
}
