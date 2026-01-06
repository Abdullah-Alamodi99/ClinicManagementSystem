using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Interfaces
{
    public interface IPdfExportService
    {
        Task<byte[]> ExportPdfAsync(IDocument document);
    }
}
