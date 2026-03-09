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
    public class InventoryReportModernSlate : IDocument
    {
        private readonly List<InventoryItemModel> _items;
        private readonly int _materialTypeFilter; // 0 = all

        public InventoryReportModernSlate(List<InventoryItemModel> items, int materialTypeFilter = 0)
        {
            _items = items;
            _materialTypeFilter = materialTypeFilter;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.MarginHorizontal(25);
                page.MarginVertical(20);
                page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                page.Header().Element(c => ModernSlateComponents.ComposePageHeader(c,
                    "Inventory Report",
                    $"{(_materialTypeFilter == 0 ? "All Material Types" : _materialTypeFilter.ToLabel())}  •  {_items.Count} items"));

                page.Content().Element(ComposeContent);
                page.Footer().Element(c => ModernSlateComponents.ComposePageFooter(c));
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(col =>
            {
                col.Spacing(2);

                // ── Quick stats ───────────────────────────────────────────
                var totalValue = _items.Sum(x => x.UnitPrice * x.Quantity);
                var totalQty = _items.Sum(x => x.Quantity);
                var expiredCount = _items.Count(x => x.MaterialStatus?.ToLower() == "expired");

                col.Item().Row(row =>
                {
                    row.RelativeItem().Element(c => ModernSlateComponents.StatBox(c, "TOTAL ITEMS", _items.Count.ToString(), ModernSlateTheme.Accent));
                    row.ConstantItem(8);
                    row.RelativeItem().Element(c => ModernSlateComponents.StatBox(c, "TOTAL QUANTITY", totalQty.ToString("N0"), ModernSlateTheme.PrimaryLight));
                    row.ConstantItem(8);
                    row.RelativeItem().Element(c => ModernSlateComponents.StatBox(c, "TOTAL VALUE", $"${totalValue:N2}", ModernSlateTheme.Success));
                    row.ConstantItem(8);
                    row.RelativeItem().Element(c => ModernSlateComponents.StatBox(c, "EXPIRED / ALERT", expiredCount.ToString(), expiredCount > 0 ? ModernSlateTheme.Danger : ModernSlateTheme.TextMuted));
                });

                // ── Table ─────────────────────────────────────────────────
                var title = _materialTypeFilter == 0 ? "All Products" : $"{_materialTypeFilter.ToLabel()} Products";
                col.Item().Element(c => ModernSlateComponents.SectionTitle(c, title));

                var (headers, rows) = BuildTable();
                col.Item().Element(c => ModernSlateComponents.DataTable(c, headers, rows));
            });
        }

        private (string[] Headers, List<List<string>> Rows) BuildTable()
        {
            var headers = new List<string> { "Part Number", "Serial Number", "Product" };

            if (_materialTypeFilter == 0) headers.Add("Material Type");
            headers.AddRange(new[] { "Qty", "Zone", "Location", "Unit Price", "Add. Costs" });
            if (_materialTypeFilter is 0 or 2) headers.Add("Expire Date");
            if (_materialTypeFilter is 0 or 3) { headers.Add("Cal. Days"); headers.Add("Cal. Date"); }
            if (_materialTypeFilter is 0 or 2 or 3) { headers.Add("Status"); headers.Add("Rem. Days"); }
            if (_materialTypeFilter is 0 or 3) headers.Add("Next Cal.");

            var rows = _items.Select(p =>
            {
                var row = new List<string> { p.PartNumber, p.SerialNumber, p.ProductName };
                if (_materialTypeFilter == 0) row.Add(p.MaterialName);
                row.AddRange(new[] { p.Quantity.ToString("N0"), p.Zone, p.Location, $"${p.UnitPrice:N2}", $"${p.AdditionalCosts:N2}" });
                if (_materialTypeFilter is 0 or 2) row.Add(p.ExpireDate?.ToString("dd/MM/yyyy") ?? "—");
                if (_materialTypeFilter is 0 or 3) { row.Add(p.CalibrationInterval.ToString()); row.Add(p.CalibrationDate?.ToString("dd/MM/yyyy") ?? "—"); }
                if (_materialTypeFilter is 0 or 2 or 3) { row.Add(p.MaterialStatus); row.Add(p.RemainderDays.ToString()); }
                if (_materialTypeFilter is 0 or 3) row.Add(p.NextCalibration?.ToString("dd/MM/yyyy") ?? "—");
                return row;
            }).ToList();

            return (headers.ToArray(), rows);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  INVENTORY  –  PROPOSAL B  (Bold Aero)
    // ═══════════════════════════════════════════════════════════════════════

    public class InventoryReportBoldAero : IDocument
    {
        private readonly List<InventoryItemModel> _items;
        private readonly int _materialTypeFilter;

        public InventoryReportBoldAero(List<InventoryItemModel> items, int materialTypeFilter = 0)
        {
            _items = items;
            _materialTypeFilter = materialTypeFilter;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.MarginHorizontal(25);
                page.MarginVertical(20);
                page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c,
                    "Inventory",
                    $"{_items.Count} items  •  {(_materialTypeFilter == 0 ? "All Types" : _materialTypeFilter.ToLabel())}"));

                page.Content().Element(ComposeContent);
                page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(col =>
            {
                col.Spacing(2);

                // ── Stats ─────────────────────────────────────────────────
                var totalValue = _items.Sum(x => x.UnitPrice * x.Quantity);
                var totalQty = _items.Sum(x => x.Quantity);
                var expiredCount = _items.Count(x => x.MaterialStatus?.ToLower() == "expired");

                col.Item().Element(c => BoldAeroComponents.StatRow(c, new[]
                {
                ("Items", _items.Count.ToString(), BoldAeroTheme.Accent),
                ("Total Qty", totalQty.ToString("N0"), Color.FromHex("#2563EB")),
                ("Total Value", $"${totalValue:N2}", BoldAeroTheme.Success),
                ("Expired", expiredCount.ToString(), expiredCount > 0 ? BoldAeroTheme.Danger : BoldAeroTheme.TextMuted),
            }));

                // ── Product Table ─────────────────────────────────────────
                var filterLabel = _materialTypeFilter == 0 ? "All Products" : $"{_materialTypeFilter.ToLabel()} Products";
                col.Item().Element(c => BoldAeroComponents.SectionTitle(c, filterLabel));

                var (headers, rows) = BuildTable();
                col.Item().Element(c => BoldAeroComponents.DataTable(c, headers, rows));
            });
        }

        private (string[] Headers, List<List<string>> Rows) BuildTable()
        {
            var headers = new List<string> { "Part Number", "Serial Number", "Product" };
            if (_materialTypeFilter == 0) headers.Add("Type");
            headers.AddRange(new[] { "Qty", "Zone", "Location", "Unit Price", "Add. Costs" });
            if (_materialTypeFilter is 0 or 2) headers.Add("Expire Date");
            if (_materialTypeFilter is 0 or 3) { headers.Add("Cal. Days"); headers.Add("Cal. Date"); }
            if (_materialTypeFilter is 0 or 2 or 3) { headers.Add("Status"); headers.Add("Rem. Days"); }
            if (_materialTypeFilter is 0 or 3) headers.Add("Next Cal.");

            var rows = _items.Select(p =>
            {
                var row = new List<string> { p.PartNumber, p.SerialNumber, p.ProductName };
                if (_materialTypeFilter == 0) row.Add(p.MaterialName);
                row.AddRange(new[] { p.Quantity.ToString("N0"), p.Zone, p.Location, $"${p.UnitPrice:N2}", $"${p.AdditionalCosts:N2}" });
                if (_materialTypeFilter is 0 or 2) row.Add(p.ExpireDate?.ToString("dd/MM/yyyy") ?? "—");
                if (_materialTypeFilter is 0 or 3) { row.Add(p.CalibrationInterval.ToString()); row.Add(p.CalibrationDate?.ToString("dd/MM/yyyy") ?? "—"); }
                if (_materialTypeFilter is 0 or 2 or 3) { row.Add(p.MaterialStatus); row.Add(p.RemainderDays.ToString()); }
                if (_materialTypeFilter is 0 or 3) row.Add(p.NextCalibration?.ToString("dd/MM/yyyy") ?? "—");
                return row;
            }).ToList();

            return (headers.ToArray(), rows);
        }
    }

}
