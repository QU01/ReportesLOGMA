using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using TestReportes.Models;
using TestReportes.Templates.Components;
using TestReportes.Templates.Styles;


namespace TestReportes.Templates
{
    public class ReleaseReportModernSlate : IDocument
    {
        private readonly List<ReleaseReportModel> _releases;

        public ReleaseReportModernSlate(List<ReleaseReportModel> releases) => _releases = releases;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            foreach (var release in _releases)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.MarginHorizontal(25);
                    page.MarginVertical(20);
                    page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                    page.Header().Element(c => ModernSlateComponents.ComposePageHeader(c,
                        "Release Voucher", $"Document {release.ReleaseNumber}"));

                    page.Content().Element(c => ComposeContent(c, release));
                    page.Footer().Element(c => ModernSlateComponents.ComposePageFooter(c));
                });
            }
        }

        private void ComposeContent(IContainer container, ReleaseReportModel release)
        {
            container.PaddingVertical(10).Column(col =>
            {
                col.Spacing(2);

                // ── Release Info ──────────────────────────────────────────
                col.Item().Element(c => ModernSlateComponents.SectionTitle(c, "Release Information"));
                col.Item().Element(c => ModernSlateComponents.InfoCard(c, new[]
                {
                ("Release Number", release.ReleaseNumber),
                ("Release Date", release.ReleaseDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                ("Created By", release.UserName),
                ("Status", release.Status),
                ("Work Order", release.WorkOrder),
                ("Folio", release.Folio),
            }, 3));

                // ── Employee & Aircraft ───────────────────────────────────
                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(left =>
                    {
                        left.Item().Element(c => ModernSlateComponents.SectionTitle(c, "Requested By", ModernSlateTheme.PrimaryLight));
                        left.Item().Element(c => ModernSlateComponents.InfoCard(c, new[]
                        {
                        ("Employee", $"{release.EmployeeName} {release.EmployeeLastName}"),
                        ("Charge", release.EmployeeCharge),
                        ("Components Condition", release.ComponentsCondition),
                    }, 3));
                    });

                    row.ConstantItem(10);

                    row.RelativeItem().Column(right =>
                    {
                        right.Item().Element(c => ModernSlateComponents.SectionTitle(c, "Aircraft", ModernSlateTheme.PrimaryLight));
                        right.Item().Element(c => ModernSlateComponents.InfoCard(c, new[]
                        {
                        ("Model", release.AircraftBrandModel),
                        ("Registration", release.AircraftRegNumber),
                        ("Serial", release.AircraftSerial),
                    }, 3));
                    });
                });

                // ── Notes ─────────────────────────────────────────────────
                col.Item().Element(c => ModernSlateComponents.NotesBox(c, release.Notes));

                // ── Details by material type ──────────────────────────────
                if (release.ReleaseDetails?.Any() == true)
                {
                    var grouped = release.ReleaseDetails
                        .GroupBy(d => d.IdWarehouseMaterialType)
                        .OrderBy(g => g.Key);

                    foreach (var group in grouped)
                    {
                        var typeColor = ModernSlateTheme.MaterialAccent(group.Key);
                        col.Item().Element(c => ModernSlateComponents.SectionTitle(c,
                            $"{group.Key.ToLabel()} — Released Items ({group.Count()})", typeColor));

                        var rows = group.Select(d => new List<string>
                    {
                        d.SerialNumber, d.PartNumber, d.Quantity.ToString("N0"), d.Code, d.Condition
                    }).ToList();
                        string[] headers = { "Serial Number", "Part Number", "Quantity", "Code", "Condition" };
                        col.Item().Element(c => ModernSlateComponents.DataTable(c, headers, rows, typeColor));
                    }
                }

                // ── Signatures ────────────────────────────────────────────
                if (!string.IsNullOrEmpty(release.UserName) && !string.IsNullOrEmpty(release.EmployeeName))
                {
                    col.Item().Element(c => ModernSlateComponents.SignatureBlock(c,
                        release.UserName, release.Role,
                        $"{release.EmployeeName} {release.EmployeeLastName}", release.EmployeeCharge));
                }
            });
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  RELEASE  –  PROPOSAL B  (Bold Aero)
    // ═══════════════════════════════════════════════════════════════════════

    public class ReleaseReportBoldAero : IDocument
    {
        private readonly List<ReleaseReportModel> _releases;

        public ReleaseReportBoldAero(List<ReleaseReportModel> releases) => _releases = releases;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            foreach (var release in _releases)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.MarginHorizontal(25);
                    page.MarginVertical(20);
                    page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                    page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c,
                        "Release Voucher", release.ReleaseNumber));

                    page.Content().Element(c => ComposeContent(c, release));
                    page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
                });
            }
        }

        private void ComposeContent(IContainer container, ReleaseReportModel release)
        {
            container.PaddingVertical(10).Column(col =>
            {
                col.Spacing(2);

                // ── Release Data ──────────────────────────────────────────
                col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Release Data"));
                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                ("Release Number", release.ReleaseNumber),
                ("Date", release.ReleaseDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                ("Created By", release.UserName),
                ("Status", release.Status),
                ("Requested By", $"{release.EmployeeName} {release.EmployeeLastName}"),
                ("Employee Charge", release.EmployeeCharge),
                ("Work Order", release.WorkOrder),
                ("Folio", release.Folio),
            }, 4));

                // ── Aircraft ──────────────────────────────────────────────
                col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Aircraft", BoldAeroTheme.PrimaryLight));
                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                ("Model", release.AircraftBrandModel),
                ("Registration", release.AircraftRegNumber),
                ("Serial", release.AircraftSerial),
                ("Components Condition", release.ComponentsCondition),
            }, 4));

                // ── Notes ─────────────────────────────────────────────────
                col.Item().Element(c => BoldAeroComponents.NotesBox(c, release.Notes));

                // ── Details ───────────────────────────────────────────────
                if (release.ReleaseDetails?.Any() == true)
                {
                    var grouped = release.ReleaseDetails
                        .GroupBy(d => d.IdWarehouseMaterialType)
                        .OrderBy(g => g.Key);

                    foreach (var group in grouped)
                    {
                        var accent = BoldAeroTheme.MaterialAccent(group.Key);
                        col.Item().Element(c => BoldAeroComponents.SectionTitle(c,
                            $"{group.Key.ToLabel()} — {group.Count()} released", accent));

                        var rows = group.Select(d => new List<string>
                    {
                        d.SerialNumber, d.PartNumber, d.Quantity.ToString("N0"), d.Code, d.Condition
                    }).ToList();
                        string[] headers = { "Serial Number", "Part Number", "Quantity", "Code", "Condition" };
                        col.Item().Element(c => BoldAeroComponents.DataTable(c, headers, rows, accent));
                    }
                }

                // ── Signatures ────────────────────────────────────────────
                if (!string.IsNullOrEmpty(release.UserName) && !string.IsNullOrEmpty(release.EmployeeName))
                {
                    col.Item().Element(c => BoldAeroComponents.SignatureBlock(c,
                        release.UserName, release.Role,
                        $"{release.EmployeeName} {release.EmployeeLastName}", release.EmployeeCharge));
                }
            });
        }
    }
}
