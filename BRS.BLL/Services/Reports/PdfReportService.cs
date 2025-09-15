using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using BRS.BLL.DTOs.Bugs;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

public class PdfReportService
{
    public byte[] GenerateBugsTablePdf(List<BugDto> bugs)
    {
        using (var ms = new MemoryStream())
        {
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);

            document.Add(new Paragraph("Bugs Report")
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(18));

            if (bugs == null || !bugs.Any())
            {
                document.Add(new Paragraph("No data available."));
                document.Close();
                return ms.ToArray();
            }

            // Get public readable properties of BugDto
            var props = typeof(BugDto)
                        .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                        .Where(p => p.CanRead)
                        .ToArray();

            var table = new Table(props.Length, true);

            // Header row: use property names (you can customize these)
            foreach (var p in props)
                table.AddHeaderCell(p.Name);

            // Rows
            foreach (var bug in bugs)
            {
                foreach (var p in props)
                {
                    var rawValue = p.GetValue(bug);
                    string text;

                    if (rawValue == null)
                    {
                        text = string.Empty;
                    }
                    else if (rawValue is DateTime dt)
                    {
                        text = dt.ToString("yyyy-MM-dd");
                    }
                    else
                    {
                        // If it's a complex object, try to show its Name or Title property
                        var rt = rawValue.GetType();
                        var nameProp = rt.GetProperty("Name") ?? rt.GetProperty("Title");
                        if (nameProp != null)
                            text = nameProp.GetValue(rawValue)?.ToString() ?? rawValue.ToString();
                        else
                            text = rawValue.ToString();
                    }

                    table.AddCell(text);
                }
            }

            document.Add(table);
            document.Close();

            return ms.ToArray();
        }
    }
}
