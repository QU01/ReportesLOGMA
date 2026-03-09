using System;
using System.Collections.Generic;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TestReportes.Models;
using TestReportes.Templates.Components;
using TestReportes.Templates.Styles;

namespace TestReportes.Templates
{
    public class QuotationReportBoldAero : IDocument
    {
        private readonly QuotationReportModel _quotation;
        private readonly bool _isExternal;
        private readonly bool _showDetails;

        public QuotationReportBoldAero(QuotationReportModel quotation, bool isExternal = true, bool showDetails = true)
        {
            _quotation = quotation;
            _isExternal = isExternal;
            _showDetails = showDetails;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.MarginHorizontal(20);
                page.MarginVertical(15);
                page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c,
                    _isExternal ? "Quotation" : "Internal Quotation",
                    $"WO: {_quotation.WorkOrder}"));

                page.Content().Element(ComposeContent);

                page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingTop(6).Column(col =>
            {
                // Company info (small text at top)
                if (!string.IsNullOrEmpty(_quotation.CompanyLegalName))
                {
                    col.Item().PaddingBottom(4).Column(compCol =>
                    {
                        compCol.Item().Text(_quotation.CompanyLegalName)
                            .FontSize(8).Bold().FontColor(BoldAeroTheme.TextPrimary);
                        compCol.Item().Text(_quotation.CompanyAddress)
                            .FontSize(6.5f).FontColor(BoldAeroTheme.TextSecondary);
                    });
                }

                // ── General Quotation Info ──────────────────────────────
                col.Item().Element(c => BoldAeroComponents.SectionTitle(c,
                    _isExternal ? "Quotation" : "Internal Quotation"));

                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                    ("Quotation Number", _quotation.WorkOrder),
                    ("Date", _quotation.CreateDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                    ("Model", _quotation.Model),
                    ("Reg. Number", _quotation.RegNumber),
                    ("Serial Number", _quotation.SerialNumber),
                }, 5));

                // ── Client Info ─────────────────────────────────────────
                if (_isExternal)
                {
                    col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Client"));

                    col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                    {
                        ("Client Name", _quotation.ClientName),
                        ("Attention", _quotation.Attention),
                        ("Address", _quotation.Address),
                    }, 3));
                }

                // ── Task Details (grouped by type) ─────────────────────
                var grouped = _quotation.Tasks
                    .OrderBy(t => t.IdTypeOfTask)
                    .GroupBy(t => t.TypeOfTaskName);

                foreach (var group in grouped)
                {
                    string categoryTitle = group.Key switch
                    {
                        "MM" => "Maintenance Manual",
                        "AD" => "Airworthiness Directives",
                        "SB" => "Service Bulletins",
                        _ => "Quotation Detail"
                    };

                    col.Item().Element(c => BoldAeroComponents.SectionTitle(c,
                        categoryTitle, BoldAeroTheme.Accent));

                    // Task summary table
                    var taskHeaders = new[] { "Task Code", "Title", "Requirement", "ATA Code", "Cost" };
                    var taskRows = group.Select(t =>
                    {
                        decimal cost = _isExternal
                            ? t.LaborsPrice + t.ServicesPrice + t.MaterialsPrice
                            : t.LaborsCost + t.ServicesCost + t.MaterialsCost;

                        return new List<string>
                        {
                            t.TaskCode,
                            t.Title,
                            t.RequirementName,
                            t.ATACode,
                            cost.ToString("N2")
                        };
                    }).ToList();

                    col.Item().Element(c => BoldAeroComponents.DataTable(c, taskHeaders, taskRows, BoldAeroTheme.Primary));

                    // ── Sub-details (Labor, Service, Material) ──────────
                    if (_showDetails)
                    {
                        foreach (var task in group)
                        {
                            // Labor sub-table
                            if (task.Labors.Count > 0)
                            {
                                var laborHeaders = new[] { "#", "Labor Name", "Staff", "Qty", "Cost" };
                                var laborRows = task.Labors.Select((l, i) => new List<string>
                                {
                                    (i + 1).ToString(),
                                    l.LaborName,
                                    l.TypeOfStaffName,
                                    l.Quantity.ToString(),
                                    (_isExternal ? l.Price * l.Quantity : l.Cost * l.Quantity).ToString("N2")
                                }).ToList();

                                col.Item().PaddingLeft(15).PaddingTop(3).Column(sub =>
                                {
                                    sub.Item().PaddingBottom(1).Text($"Labor — {task.TaskCode}")
                                        .FontSize(6.5f).Bold().FontColor(BoldAeroTheme.Accent);
                                    sub.Item().Element(c => BoldAeroComponents.DataTable(c, laborHeaders, laborRows, BoldAeroTheme.PrimaryLight));
                                });
                            }

                            // Service sub-table
                            if (task.Services.Count > 0)
                            {
                                var serviceHeaders = new[] { "#", "Service Name", "Type of Service", "Vendor", "Cost" };
                                var serviceRows = task.Services.Select((s, i) => new List<string>
                                {
                                    (i + 1).ToString(),
                                    s.ServiceName,
                                    s.TypeOfServiceName,
                                    s.Vendor,
                                    (_isExternal ? s.Price : s.Cost).ToString("N2")
                                }).ToList();

                                col.Item().PaddingLeft(15).PaddingTop(3).Column(sub =>
                                {
                                    sub.Item().PaddingBottom(1).Text($"Service — {task.TaskCode}")
                                        .FontSize(6.5f).Bold().FontColor(BoldAeroTheme.Accent);
                                    sub.Item().Element(c => BoldAeroComponents.DataTable(c, serviceHeaders, serviceRows, BoldAeroTheme.PrimaryLight));
                                });
                            }

                            // Material sub-table
                            if (task.Materials.Count > 0)
                            {
                                var matHeaders = new[] { "#", "Product", "Serial No.", "Part No.", "Qty", "Cost" };
                                var matRows = task.Materials.Select((m, i) => new List<string>
                                {
                                    (i + 1).ToString(),
                                    m.ProductName,
                                    m.SerialNumber,
                                    m.PartNumber,
                                    m.Quantity.ToString(),
                                    (_isExternal ? m.UnitPrice * m.Quantity : m.UnitCost * m.Quantity).ToString("N2")
                                }).ToList();

                                col.Item().PaddingLeft(15).PaddingTop(3).Column(sub =>
                                {
                                    sub.Item().PaddingBottom(1).Text($"Material — {task.TaskCode}")
                                        .FontSize(6.5f).Bold().FontColor(BoldAeroTheme.Accent);
                                    sub.Item().Element(c => BoldAeroComponents.DataTable(c, matHeaders, matRows, BoldAeroTheme.PrimaryLight));
                                });
                            }
                        }
                    }
                }

                // ── Totals & Final Info ─────────────────────────────────
                col.Item().PaddingTop(10).Row(row =>
                {
                    // Left: authorization info
                    row.RelativeItem(7).Element(c => ComposeFinalInfo(c));

                    row.ConstantItem(20); // spacer

                    // Right: totals
                    row.RelativeItem(3).Element(c => ComposeTotals(c));
                });
            });
        }

        private void ComposeFinalInfo(IContainer container)
        {
            container
                .Border(1).BorderColor(BoldAeroTheme.Border)
                .Padding(8)
                .Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        cols.RelativeColumn();
                        cols.RelativeColumn();
                    });

                    var fields = new[]
                    {
                        ("Created By", _quotation.UserName),
                        ("Department", _quotation.Department),
                        ("Maintenance Manager", _quotation.MaintenanceManagement),
                        ("Responsible Executive", _quotation.ResponsibleExecutive),
                        ("Authorization Date", _quotation.CreateDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                        ("Client Authorization", _quotation.ClientName),
                    };

                    foreach (var (label, value) in fields)
                    {
                        table.Cell().PaddingVertical(3).Column(col =>
                        {
                            col.Item().Text(label.ToUpper())
                                .FontSize(5.5f).FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.08f);
                            col.Item().PaddingTop(1).Text(value)
                                .FontSize(7.5f).FontColor(BoldAeroTheme.TextPrimary);
                        });
                    }
                });
        }

        private void ComposeTotals(IContainer container)
        {
            decimal subtotal = _quotation.Tasks.Sum(t =>
                _isExternal
                    ? t.LaborsPrice + t.ServicesPrice + t.MaterialsPrice
                    : t.LaborsCost + t.ServicesCost + t.MaterialsCost);

            decimal taxAmount = subtotal * (_quotation.Tax / 100);
            decimal airportTaxAmount = subtotal * (_quotation.AirportTax / 100);
            decimal total = subtotal + taxAmount + airportTaxAmount;

            container
                .Border(1).BorderColor(BoldAeroTheme.Border)
                .Column(col =>
                {
                    // Subtotal
                    TotalRow(col, "SUBTOTAL", subtotal.ToString("N2"), false);
                    TotalRow(col, $"TAX ({_quotation.Tax:N2}%)", taxAmount.ToString("N2"), false);
                    TotalRow(col, $"AIRPORT TAX ({_quotation.AirportTax:N2}%)", airportTaxAmount.ToString("N2"), false);

                    // Total (highlighted)
                    col.Item()
                        .Background(BoldAeroTheme.Primary)
                        .PaddingHorizontal(8).PaddingVertical(6)
                        .Row(row =>
                        {
                            row.RelativeItem().Text("TOTAL")
                                .FontSize(8).Bold().FontColor(Colors.White);
                            row.ConstantItem(80).AlignRight().Text($"${total:N2}")
                                .FontSize(9).Bold().FontColor(Colors.White);
                        });
                });
        }

        private static void TotalRow(ColumnDescriptor col, string label, string value, bool highlight)
        {
            col.Item()
                .BorderBottom(1).BorderColor(Color.FromHex("#F1F5F9"))
                .PaddingHorizontal(8).PaddingVertical(4)
                .Row(row =>
                {
                    row.RelativeItem().Text(label)
                        .FontSize(7).FontColor(BoldAeroTheme.TextSecondary);
                    row.ConstantItem(80).AlignRight().Text($"${value}")
                        .FontSize(7.5f).Bold().FontColor(BoldAeroTheme.TextPrimary);
                });
        }
    }
}
