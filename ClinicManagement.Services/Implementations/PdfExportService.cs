using ClinicManagement.Services.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Services.Implementations
{
    public class PdfExportService:IPdfExportService
    {
        public Task<byte[]> ExportPdfAsync(IDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            byte[] pdfBytes = document.GeneratePdf();

            return Task.FromResult(pdfBytes);
        }
    }
}
