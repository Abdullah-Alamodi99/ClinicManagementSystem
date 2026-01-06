using ClinicManagement.DataAccess.Repository.IRepository;
using ClinicManagement.Models;
using ClinicManagement.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class ContactService : IContactService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ContactService> _logger;
        public ContactService(IUnitOfWork unitOfWork, ILogger<ContactService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateContactAsync(Contact contact)
        {
            contact.SubmittedDate = DateTime.Now;
            await _unitOfWork.Contacts.AddAsync(contact);
            if (await _unitOfWork.SaveAsync())
            {
                _logger.LogInformation("Contact form submission successfully");
                return (true, null);
            }
            _logger.LogWarning("Contact form submission failed");
            return (false, "Error_Contact_Message");
        }

        public Task<IEnumerable<Contact>> GetAllContactsAsync()
        {
            return _unitOfWork.Contacts.GetAllAsync();
        }
    }
}
