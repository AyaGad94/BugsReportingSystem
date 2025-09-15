using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using BRS.BLL.DTOs.Project;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace BRS.BLL.Services.Reports
{
    public class PdfProjectReportService
    {
        public byte[] GenerateProjectsTablePdf(List<ProjectDto> projects)
        {
            using (var ms = new MemoryStream())
            {
                var writer = new PdfWriter(ms);
                var pdf = new PdfDocument(writer);
                var document = new Document(pdf);

                document.Add(new Paragraph("Projects Report")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(18));

                if (projects == null || !projects.Any())
                {
                    document.Add(new Paragraph("No data available."));
                    document.Close();
                    return ms.ToArray();
                }

                // Get public readable properties of ProjectDto
                var props = typeof(ProjectDto)
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .Where(p => p.CanRead)
                            .ToArray();

                var table = new Table(props.Length, true);

                // Header row: use property names
                foreach (var p in props)
                    table.AddHeaderCell(p.Name);

                // Rows
                foreach (var project in projects)
                {
                    foreach (var p in props)
                    {
                        var rawValue = p.GetValue(project);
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
                            // If it’s a complex object, try to show its Name or Title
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
}
