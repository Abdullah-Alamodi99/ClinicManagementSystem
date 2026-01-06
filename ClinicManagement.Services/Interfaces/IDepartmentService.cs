using ClinicManagement.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllDepartmentsAsync();
        Task<List<SelectListItem>> GetAllDepartmentSelectListAsync();
        //Task<Department> GetDepartmentByIdAsync(int departmentId);
        //Task<Department> CreateDepartmentAsync(Department createDepartmentDto);
        //Task<Department> UpdateDepartmentAsync(int departmentId, Department updateDepartmentDto);
        //Task<bool> DeleteDepartmentAsync(int departmentId);
    }
}
