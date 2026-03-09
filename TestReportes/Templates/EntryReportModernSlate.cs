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
    public class EntryReportModernSlate : IDocument
    {
        private readonly List<EntryReportModel> _entries;

        public EntryReportModernSlate(List<EntryReportModel> entries) => _entries = entries;

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.MarginHorizontal(20);
                    page.MarginVertical(15);
                    page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                    page.Header().Element(c => ModernSlateComponents.ComposePageHeader(c,
                        "Entry Voucher", $"Document {entry.EntryNumber}"));

                    page.Content().Element(c => ComposeContent(c, entry));

                    page.Footer().Element(c => ModernSlateComponents.ComposePageFooter(c));
                });
            }
        }

        private void ComposeContent(IContainer container, EntryReportModel entry)
        {
            container.PaddingVertical(10).Column(col =>
            {
                col.Spacing(2);

                // ── Summary stats row ─────────────────────────────────────
                col.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ModernSlateComponents.StatBox(c,
                        "TOTAL PIECES", entry.TotalPieces.ToString("N0"), ModernSlateTheme.Accent));
                    row.ConstantItem(8);
                    row.RelativeItem().Element(c => ModernSlateComponents.StatBox(c,
                        "TOTAL PRICE", $"${entry.TotalPrice:N2}", ModernSlateTheme.Success));
                    row.ConstantItem(8);
                    row.RelativeItem().Element(c => ModernSlateComponents.StatBox(c,
                        "HANDLING COST", $"${entry.HandlingCost:N2}", ModernSlateTheme.Warning));
                    row.ConstantItem(8);
                    row.RelativeItem().Element(c =>
                    {
                        c.Border(1).BorderColor(ModernSlateTheme.Border)
                            .Background(ModernSlateTheme.Surface)
                            .Padding(10)
                            .Column(inner =>
                            {
                                inner.Item().Text("STATUS")
                                    .FontSize(6.5f).FontColor(ModernSlateTheme.TextMuted).LetterSpacing(0.05f);
                                inner.Item().PaddingTop(5).Element(b => ModernSlateComponents.StatusBadge(b, entry.Status));
                            });
                    });
                });

                // ── Entry Info section ────────────────────────────────────
                col.Item().Element(c => ModernSlateComponents.SectionTitle(c, "Entry Information"));
                col.Item().Element(c => ModernSlateComponents.InfoCard(c, new[]
                {
                ("Entry Number", entry.EntryNumber),
                ("Entry Date", entry.EntryDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                ("Created By", entry.UserName),
                ("Invoice", entry.Invoice),
                ("Route", entry.Route),
                ("Remission", entry.Remission),
            }, 3));

                // ── Aircraft Info ─────────────────────────────────────────
                col.Item().Element(c => ModernSlateComponents.SectionTitle(c, "Aircraft Information", ModernSlateTheme.PrimaryLight));
                col.Item().Element(c => ModernSlateComponents.InfoCard(c, new[]
                {
                ("Aircraft Model", entry.AircraftBrandModel),
                ("Registration Number", entry.AircraftRegNumber),
                ("Serial Number", entry.AircraftSerial),
                ("Importation", $"${entry.Importation:N2}"),
                ("Unit Price Total", $"${entry.TotalUnitPrice:N2}"),
                ("Total Price", $"${entry.TotalPrice:N2}"),
            }, 3));

                // ── Notes ─────────────────────────────────────────────────
                col.Item().Element(c => ModernSlateComponents.NotesBox(c, entry.Notes));

                // ── Details by material type ──────────────────────────────
                if (entry.DataWarehouse?.Any() == true)
                {
                    var grouped = entry.DataWarehouse
                        .GroupBy(d => d.IdWarehouseMaterialType)
                        .OrderBy(g => g.Key);

                    foreach (var group in grouped)
                    {
                        var typeColor = ModernSlateTheme.MaterialAccent(group.Key);
                        col.Item().Element(c => ModernSlateComponents.SectionTitle(c,
                            $"{group.Key.ToLabel()} Details  ({group.Count()} items)", typeColor));

                        var (headers, rows) = BuildDetailTable(group.ToList(), group.Key);
                        col.Item().Element(c => ModernSlateComponents.DataTable(c, headers, rows, typeColor));
                    }
                }

                // ── Signature ─────────────────────────────────────────────
                if (!string.IsNullOrEmpty(entry.UserName) && !string.IsNullOrEmpty(entry.Role))
                {
                    col.Item().Element(c => ModernSlateComponents.SignatureBlock(c, entry.UserName, entry.Role));
                }
            });
        }

        // ── Build table data per material type ───────────────────────────
        private (string[] Headers, List<List<string>> Rows) BuildDetailTable(List<WarehouseDetailModel> items, int typeId)
        {
            var headers = new List<string>
        {
            "Part Number", "Serial Number", "Product", "Condition",
            "Qty", "Zone", "Location", "Unit Price", "Add. Costs"
        };

            if (typeId == 2) headers.Add("Expire Date");
            if (typeId == 3) { headers.Add("Cal. Days"); headers.Add("Cal. Date"); }
            headers.Add("Notes");

            var rows = items.Select(d =>
            {
                var row = new List<string>
            {
                d.PartNumber, d.SerialNumber, d.ProductName, d.Condition,
                d.EntryQuantity.ToString("N0"), d.Zone, d.Location,
                $"${d.UnitPrice:N2}", $"${d.AdditionalCosts:N2}"
            };
                if (typeId == 2) row.Add(d.ExpireDate?.ToString("dd/MM/yyyy") ?? "N/A");
                if (typeId == 3) { row.Add(d.CalibrationInterval.ToString()); row.Add(d.CalibrationDate?.ToString("dd/MM/yyyy") ?? "N/A"); }
                row.Add(d.Notes);
                return row;
            }).ToList();

            return (headers.ToArray(), rows);
        }
    }

}
