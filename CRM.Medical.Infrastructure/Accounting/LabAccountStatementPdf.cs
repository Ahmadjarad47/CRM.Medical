using System.Globalization;
using System.Text;
using CRM.Medical.Application.Features.Accounting.DTOs;

namespace CRM.Medical.Infrastructure.Accounting;

/// <summary>Writes the statement as a one-page, text-only PDF (ASCII characters only).</summary>
internal static class LabAccountStatementPdf
{
    public static byte[] Render(LabAccountStatementDto statement) =>
        SimplePdf.Create(BuildStatementPdfLines(statement));

    private static IReadOnlyList<string> BuildStatementPdfLines(LabAccountStatementDto statement)
    {
        var lines = new List<string>
        {
            "Lab Account Statement",
            $"Lab: {statement.LabName}",
            $"Period: {statement.PeriodFrom:yyyy-MM-dd} to {statement.PeriodTo:yyyy-MM-dd}",
            $"Outstanding balance until end date: {statement.LabOutstandingBalance:0.00}",
            string.Empty,
            "Totals",
            $"Tests amount: {statement.Totals.TotalTestsAmount:0.00}",
            $"Payments: {statement.Totals.TotalPayments:0.00}",
            $"Remaining: {statement.Totals.RemainingAmount:0.00}",
            string.Empty,
            "Rows"
        };

        foreach (var row in statement.Rows.Take(80))
        {
            lines.Add($"{row.RequestDate:yyyy-MM-dd} | {row.PatientName} | {row.TestNameEn} | {row.TestPrice:0.00} | paid {row.PaymentsApplied:0.00}");
        }

        if (statement.Rows.Count > 80)
            lines.Add($"... {statement.Rows.Count - 80} more rows omitted from this compact PDF.");

        return lines;
    }

    private static class SimplePdf
    {
        public static byte[] Create(IReadOnlyList<string> lines)
        {
            var content = new StringBuilder();
            content.AppendLine("BT");
            content.AppendLine("/F1 10 Tf");
            content.AppendLine("50 790 Td");
            foreach (var line in lines)
            {
                content.Append('(').Append(Escape(line)).AppendLine(") Tj");
                content.AppendLine("0 -14 Td");
            }
            content.AppendLine("ET");

            var stream = Encoding.ASCII.GetBytes(content.ToString());
            var objects = new List<string>
            {
                "<< /Type /Catalog /Pages 2 0 R >>",
                "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
                "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>",
                $"<< /Length {stream.Length} >>\nstream\n{content}endstream"
            };

            var pdf = new StringBuilder();
            pdf.AppendLine("%PDF-1.4");
            var offsets = new List<int> { 0 };
            foreach (var obj in objects.Select((value, index) => new { value, number = index + 1 }))
            {
                offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
                pdf.AppendLine($"{obj.number} 0 obj");
                pdf.AppendLine(obj.value);
                pdf.AppendLine("endobj");
            }

            var xref = Encoding.ASCII.GetByteCount(pdf.ToString());
            pdf.AppendLine("xref");
            pdf.AppendLine($"0 {objects.Count + 1}");
            pdf.AppendLine("0000000000 65535 f ");
            foreach (var offset in offsets.Skip(1))
                pdf.AppendLine($"{offset:0000000000} 00000 n ");
            pdf.AppendLine("trailer");
            pdf.AppendLine($"<< /Size {objects.Count + 1} /Root 1 0 R >>");
            pdf.AppendLine("startxref");
            pdf.AppendLine(xref.ToString(CultureInfo.InvariantCulture));
            pdf.AppendLine("%%EOF");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }

        private static string Escape(string value) =>
            value.Replace("\\", "\\\\", StringComparison.Ordinal)
                .Replace("(", "\\(", StringComparison.Ordinal)
                .Replace(")", "\\)", StringComparison.Ordinal);
    }
}
