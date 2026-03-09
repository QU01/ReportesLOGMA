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
    public class EntryReportBoldAero : IDocument
    {
        private readonly List<EntryReportModel> _entries;

        public EntryReportBoldAero(List<EntryReportModel> entries) => _entries = entries;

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

                    page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c,
                        "Entry Voucher", entry.EntryNumber));

                    page.Content().Element(c => ComposeContent(c, entry));

                    page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
                });
            }
        }

        private void ComposeContent(IContainer container, EntryReportModel entry)
        {
            container.PaddingVertical(10).Column(col =>
            {
                col.Spacing(2);

                // ── Summary stats ─────────────────────────────────────────
                col.Item().Element(c => BoldAeroComponents.StatRow(c, new[]
                {
                ("Total Pieces", entry.TotalPieces.ToString("N0"), BoldAeroTheme.Accent),
                ("Unit Price", $"${entry.TotalUnitPrice:N2}", Color.FromHex("#2563EB")),
                ("Total Price", $"${entry.TotalPrice:N2}", BoldAeroTheme.Success),
                ("Handling", $"${entry.HandlingCost:N2}", BoldAeroTheme.Warning),
            }));

                // ── Entry General Data ────────────────────────────────────
                col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Entry Data"));
                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                ("Entry Number", entry.EntryNumber),
                ("Date", entry.EntryDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                ("Created By", entry.UserName),
                ("Status", entry.Status),
                ("Invoice", entry.Invoice),
                ("Route", entry.Route),
                ("Remission", entry.Remission),
                ("Importation", $"${entry.Importation:N2}"),
            }, 4));

                // ── Aircraft ──────────────────────────────────────────────
                col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Aircraft", BoldAeroTheme.PrimaryLight));
                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                ("Model", entry.AircraftBrandModel),
                ("Registration", entry.AircraftRegNumber),
                ("Serial", entry.AircraftSerial),
            }, 3));

                // ── Notes ─────────────────────────────────────────────────
                col.Item().Element(c => BoldAeroComponents.NotesBox(c, entry.Notes));

                // ── Details per material type ─────────────────────────────
                if (entry.DataWarehouse?.Any() == true)
                {
                    var grouped = entry.DataWarehouse
                        .GroupBy(d => d.IdWarehouseMaterialType)
                        .OrderBy(g => g.Key);

                    foreach (var group in grouped)
                    {
                        var accent = BoldAeroTheme.MaterialAccent(group.Key);
                        col.Item().Element(c => BoldAeroComponents.SectionTitle(c,
                            $"{group.Key.ToLabel()} — {group.Count()} items", accent));

                        var (headers, rows) = BuildDetailTable(group.ToList(), group.Key);
                        col.Item().Element(c => BoldAeroComponents.DataTable(c, headers, rows, accent));
                    }
                }

                // ── Signature ─────────────────────────────────────────────
                if (!string.IsNullOrEmpty(entry.UserName) && !string.IsNullOrEmpty(entry.Role))
                {
                    col.Item().Element(c => BoldAeroComponents.SignatureBlock(c, entry.UserName, entry.Role));
                }
            });
        }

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
