using ClinicManagement.Models;
using ClinicManagement.Models.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

public class PrescriptionPdfDocument : IDocument
{
    private readonly PrescriptionPdfDto _prescriptionDto;
    private static class Palette
    {
        public static readonly string Primary = "#1a5f7a";      // Professional teal blue
        public static readonly string Secondary = "#2d8cad";    // Lighter teal for accents
        public static readonly string DarkText = "#2c3e50";     // Dark blue-gray for text
        public static readonly string LightText = "#5d6d7e";    // Medium gray for secondary text
        public static readonly string Border = "#d6dbdf";       // Soft gray for borders
        public static readonly string Background = "#f8f9fa";   // Light background
        public static readonly string Success = "#27ae60";      // Green for important elements
        public static readonly string Warning = "#e67e22";      // Orange for alerts
    }

    private const string ArabicFont = "Cairo";

    public PrescriptionPdfDocument(PrescriptionPdfDto prescriptionDto)
    {
        _prescriptionDto = prescriptionDto;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    [Obsolete]
    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(30);
            page.DefaultTextStyle(x => x
                .FontFamily(ArabicFont)
                .FontSize(10)
                .FontColor(Palette.DarkText)
                .LineHeight(1.4f)
                .DirectionFromRightToLeft());
            page.PageColor(Colors.White);

            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeBody);
        });
    }

    [Obsolete]
    void ComposeHeader(IContainer container)
    {
        container.Column(col =>
        {
            // Clinic info section
            col.Item().Background(Palette.Primary).Padding(15).Row(row =>
            {
                row.RelativeColumn().AlignRight().Column(headerCol =>
                {
                    headerCol.Item().Text("عيادتي الحديثة")
                        .FontSize(16)
                        .Bold()
                        .FontColor(Colors.White);

                    headerCol.Item().Text("الرعاية الصحية المتكاملة")
                        .AlignRight()
                        .FontSize(11)
                        .FontColor(Colors.White);
                });
            });

            // Simple Row for prescription info - Left: Date info, Right: Prescription title
            col.Item().PaddingVertical(15).Column(colSection =>
            {
                // Row with date info and prescription title
                colSection.Item().Row(row =>
                {
                    // Left side - Date info
                    row.ConstantColumn(150).AlignLeft().Column(leftCol =>
                    {
                        leftCol.Item().Padding(8).Column(dateCol =>
                        {
                            dateCol.Item().Text($"التاريخ: {_prescriptionDto.StartDate:yyyy/MM/dd}")
                                .FontSize(9)
                                .AlignRight();

                            dateCol.Item().Text($"الوقت: {GetTimeString(_prescriptionDto.StartDate)}")
                                .FontSize(9)
                                .AlignRight();
                        });
                    });

                    // Right side - Prescription title
                    row.RelativeColumn().AlignRight().Column(rightCol =>
                    {
                        rightCol.Item().Text("وصفة طبية")
                            .FontSize(18)
                            .Bold()
                            .FontColor(Palette.Primary)
                            .AlignRight();

                        rightCol.Item().Text($"رقم الوصفة: {_prescriptionDto.PrescriptionId}")
                            .FontSize(11)
                            .FontColor(Palette.LightText)
                            .AlignRight();
                    });
                });

                // Underline below the row
                colSection.Item().PaddingTop(8).LineHorizontal(1).LineColor(Palette.Primary);
            });

        });
    }

    // BODY CONTENT
    void ComposeBody(IContainer container)
    {
        container.PaddingTop(10).Column(col =>
        {
            col.Spacing(20);

            // Patient Information Section
            ComposePatientSection(col);

            // Medications Section
            ComposeMedicationsSection(col);

            // Instructions Section
            ComposeInstructionsSection(col);

            // Doctor Signature
            ComposeSignatureSection(col);
        });
    }

    void ComposePatientSection(ColumnDescriptor col)
    {
        col.Item().Element(SectionContainer("معلومات المريض", patientCol =>
        {
            //patientCol.Spacing(8);

            patientCol.Item().Element(InfoField("الاسم الكامل",
                _prescriptionDto.PatientName ?? "غير محدد"));

            patientCol.Item().Element(InfoField("العمر",
                CalculateAge(_prescriptionDto.PatientDateOfBirth).ToString() ?? "غير محدد"));

            patientCol.Item().Element(InfoField("رقم السجل",
                _prescriptionDto.MedicalRecordId.ToString() ?? "غير محدد"));

            patientCol.Item().Element(InfoField("التشخيص",
                _prescriptionDto.Diagnosis ?? "غير محدد"));
        }));
    }

    void ComposeMedicationsSection(ColumnDescriptor col)
    {
        col.Item().Element(SectionContainer("الأدوية الموصوفة", medCol =>
        {
            medCol.Item().Table(table =>
            {
                // Define columns in RTL order (right to left)
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(2); // تاريخ البداية
                    columns.RelativeColumn(2); // تاريخ الانتهاء
                    columns.RelativeColumn(2); // التكرار
                    columns.RelativeColumn(2); // الجرعة
                    columns.RelativeColumn(3); // اسم الدواء (leftmost)
                });

                // Table Header - RTL order
                table.Header(header =>
                {
                    header.Cell().Element(TableHeaderCell("تاريخ الانتهاء"));
                    header.Cell().Element(TableHeaderCell("تاريخ البداية"));
                    header.Cell().Element(TableHeaderCell("التكرار"));
                    header.Cell().Element(TableHeaderCell("الجرعة"));
                    header.Cell().Element(TableHeaderCell("اسم الدواء"));
                });

                table.Cell().Element(TableCell(
                    _prescriptionDto.EndDate != default
                         ? _prescriptionDto.EndDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)
                         : "-"));
                table.Cell().Element(TableCell(
                    _prescriptionDto.StartDate != default
                     ? _prescriptionDto.StartDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture)
                     : "-"));

                table.Cell().Element(TableCell(_prescriptionDto.Frequency ?? "-"));
                table.Cell().Element(TableCell(_prescriptionDto.Dosage ?? "-"));
                table.Cell().Element(TableCell(_prescriptionDto.MedicationName ?? "-"));
            });
        }));
    }

    void ComposeInstructionsSection(ColumnDescriptor col)
    {
        col.Item().Element(SectionContainer("التعليمات والإرشادات", instructionsCol =>
        {
            instructionsCol.Spacing(12);

            // Special Instructions
            instructionsCol.Item().Column(instructionCol =>
            {
                instructionCol.Item().Text("تعليمات خاصة")
                    .FontSize(11)
                    .SemiBold()
                    .FontColor(Palette.Primary)
                    .LineHeight(1.9f)
                    .AlignRight();

                instructionCol.Item().Background(Palette.Background)
                    .Border(1)
                    .BorderColor(Palette.Border)
                    .Padding(12)
                    .Text(string.IsNullOrWhiteSpace(_prescriptionDto.SpecialInstructions)
                        ? "لا توجد تعليمات خاصة"
                        : _prescriptionDto.SpecialInstructions)
                    .FontSize(10)
                    .LineHeight(1.6f)
                    .AlignRight();
            });

            // General Medical Advice
            instructionsCol.Item().Column(adviceCol =>
            {
                adviceCol.Item().Text("نصائح عامة")
                    .FontSize(11)
                    .SemiBold()
                    .FontColor(Palette.Primary)
                    .LineHeight(1.9f)
                    .AlignRight();

                adviceCol.Item().PaddingHorizontal(5).Column(generalAdvice =>
                {
                    generalAdvice.Item().Text("الالتزام بالجرعات والمدة المحددة •").AlignRight();
                    generalAdvice.Item().Text("مراجعة الطبيب في حال ظهور أعراض غير معتادة •").AlignRight();
                    generalAdvice.Item().Text("حفظ الدواء في مكان بارد وجاف •").AlignRight();
                    generalAdvice.Item().Text("تجنب تناول الأدوية مع المشروبات الغازية •").AlignRight();
                });
            });
        }));
    }

    void ComposeSignatureSection(ColumnDescriptor col)
    {
        col.Item().PaddingTop(30).Row(row =>
        {
            // Empty space on the left
            row.RelativeColumn();

            // Signature on the right side
            row.ConstantColumn(200).Column(signatureCol =>
            {
                signatureCol.Item().PaddingBottom(5).Text("الطبيب")
                    .FontSize(9)
                    .FontColor(Palette.LightText)
                    .AlignRight();

                signatureCol.Item().Text($"د. {_prescriptionDto.DoctorName ?? "غير محدد"}")
                    .FontSize(12)
                    .Bold()
                    .FontColor(Palette.Primary)
                    .AlignRight();
            });
        });
    }


    // HELPER METHODS
    private Action<IContainer> SectionContainer(string title, Action<ColumnDescriptor> content)
    {
        return container =>
        {
            container.Column(sectionCol =>
            {
                // Section Title
                sectionCol.Item().PaddingBottom(8).Row(titleRow =>
                {
                    titleRow.RelativeColumn().Text(title)
                        .FontSize(13)
                        .Bold()
                        .FontColor(Palette.Primary)
                        .AlignRight();
                });

                // Section Content
                sectionCol.Item().Background(Colors.White)
                    .Border(1)
                    .BorderColor(Palette.Border)
                    .Padding(15)
                    .Column(content);
            });
        };
    }

    private Action<IContainer> InfoField(string label, string value)
    {
        return container =>
        {
            container.Row(row =>
            {
                // VALUE on the LEFT side (starts first in RTL)
                row.RelativeColumn().PaddingLeft(10).Text(value)
                    .FontSize(10)
                    .FontColor(Palette.LightText)
                    .AlignRight(); // Text alignment remains right for Arabic

                // LABEL on the RIGHT side (comes after value in RTL)
                row.ConstantColumn(80).Text(label)
                    .FontSize(10)
                    .SemiBold()
                    .FontColor(Palette.DarkText)
                    .AlignRight();
            });
        };
    }


    private Action<IContainer> TableHeaderCell(string text) => container =>
    {
        container.Background(Palette.Primary)
                 .PaddingVertical(12)
                 .PaddingHorizontal(8)
                 .Text(text)
                 .FontColor(Colors.White)
                 .FontSize(11)
                 .SemiBold()
                 .AlignRight();
    };

    private Action<IContainer> TableCell(string text) => container =>
    {
        container.BorderBottom(1)
                 .BorderColor(Palette.Border)
                 .PaddingVertical(10)
                 .PaddingHorizontal(8)
                 .Text(text)
                 .FontColor(Palette.DarkText)
                 .FontSize(10)
                 .LineHeight(1.3f)
                 .AlignRight();
    };

    private int? CalculateAge(DateTime? birthDate)
    {
        if (!birthDate.HasValue) return null;

        var today = DateTime.Today;
        var age = today.Year - birthDate.Value.Year;
        if (birthDate.Value.Date > today.AddYears(-age)) age--;
        return age;
    }
    private string GetTimeString(DateTime dateTime)
    {
        var time = dateTime.ToString("hh:mm");
        var ampm = dateTime.ToString("tt", CultureInfo.InvariantCulture);
        // Convert AM/PM → Arabic
        ampm = ampm == "AM" ? "ص" : "م";
        return $"{time} {ampm}";
    }
}