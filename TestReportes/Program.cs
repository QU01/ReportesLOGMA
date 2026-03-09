
using QuestPDF.Infrastructure;
using TestReportes.DataSources;
using TestReportes.Templates;
using QuestPDF.Fluent;

QuestPDF.Settings.License = LicenseType.Community;

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║   Warehouse Report Prototype — QuestPDF                  ║");
Console.WriteLine("║   Generating design proposals...                         ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
Console.ResetColor();
Console.WriteLine();

// Ensure output directory exists
var outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
Directory.CreateDirectory(outputDir);

// ── Generate fake data ───────────────────────────────────────────────
var entries = FakeDataSource.GetEntryReports(2);
var inventory = FakeDataSource.GetInventoryItems(15);
var releases = FakeDataSource.GetReleaseReports(2);
var quotation = FakeDataSource.GetQuotationReport();
var woAperture = FakeDataSource.GetWorkOrderReport(status: 2);     // Open
var woClosure = FakeDataSource.GetWorkOrderReport(status: 3);      // Closed
var sticker = FakeDataSource.GetStickerReport();

// ── Report definitions ───────────────────────────────────────────────
var reports = new (string FileName, IDocument Document, string Description)[]
{
    // Entry Reports
    ("01_Entry_ProposalA_ModernSlate.pdf",
        new EntryReportModernSlate(entries),
        "Entry Voucher — Proposal A «Modern Slate»"),

    ("02_Entry_ProposalB_BoldAero.pdf",
        new EntryReportBoldAero(entries),
        "Entry Voucher — Proposal B «Bold Aero»"),

    // Inventory Reports — All types
    ("03_Inventory_All_ProposalA_ModernSlate.pdf",
        new InventoryReportModernSlate(inventory, 0),
        "Inventory (All Types) — Proposal A «Modern Slate»"),

    ("04_Inventory_All_ProposalB_BoldAero.pdf",
        new InventoryReportBoldAero(inventory, 0),
        "Inventory (All Types) — Proposal B «Bold Aero»"),

    // Inventory Reports — Parts only
    ("05_Inventory_Parts_ProposalA_ModernSlate.pdf",
        new InventoryReportModernSlate(inventory.Where(x => x.IdWarehouseMaterialType == 1).ToList(), 1),
        "Inventory (Parts) — Proposal A «Modern Slate»"),

    ("06_Inventory_Parts_ProposalB_BoldAero.pdf",
        new InventoryReportBoldAero(inventory.Where(x => x.IdWarehouseMaterialType == 1).ToList(), 1),
        "Inventory (Parts) — Proposal B «Bold Aero»"),

    // Release Reports
    ("07_Release_ProposalA_ModernSlate.pdf",
        new ReleaseReportModernSlate(releases),
        "Release Voucher — Proposal A «Modern Slate»"),

    ("08_Release_ProposalB_BoldAero.pdf",
        new ReleaseReportBoldAero(releases),
        "Release Voucher — Proposal B «Bold Aero»"),

    // Quotation Reports
    ("09_Quotation_External_BoldAero.pdf",
        new QuotationReportBoldAero(quotation, isExternal: true, showDetails: true),
        "Quotation (External, with details) — «Bold Aero»"),

    ("10_Quotation_Internal_BoldAero.pdf",
        new QuotationReportBoldAero(quotation, isExternal: false, showDetails: false),
        "Quotation (Internal, summary) — «Bold Aero»"),

    // Work Order Reports
    ("11_WorkOrder_Aperture_BoldAero.pdf",
        new WorkOrderReportBoldAero(woAperture),
        "Work Order Aperture — «Bold Aero»"),

    ("12_WorkOrder_Closure_BoldAero.pdf",
        new WorkOrderReportBoldAero(woClosure),
        "Work Order Closure — «Bold Aero»"),

    ("13_WorkOrder_Status_BoldAero.pdf",
        new WorkOrderReportBoldAero.WorkOrderStatusReportBoldAero(woClosure),
        "Work Order Status — «Bold Aero»"),

    ("14_WorkOrder_Taskboard_BoldAero.pdf",
        new WorkOrderReportBoldAero.WorkOrderTaskboardReportBoldAero(woAperture),
        "Work Order Taskboard — «Bold Aero»"),

    // Sticker Report
    ("15_Sticker_BoldAero.pdf",
        new StickerReportBoldAero(sticker),
        "Sticker Report — «Bold Aero»"),
};

// ── Generate all reports ─────────────────────────────────────────────
int success = 0;
foreach (var (fileName, document, description) in reports)
{
    try
    {
        var path = Path.Combine(outputDir, fileName);
        document.GeneratePdf(path);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("  ✓ ");
        Console.ResetColor();
        Console.WriteLine($"{description}");
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine($"    → {path}");
        Console.ResetColor();
        success++;
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("  ✗ ");
        Console.ResetColor();
        Console.WriteLine($"{description}");
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"    Error: {ex.Message}");
        Console.ResetColor();
    }
}

Console.WriteLine();
Console.ForegroundColor = success == reports.Length ? ConsoleColor.Green : ConsoleColor.Yellow;
Console.WriteLine($"═══ Generated {success}/{reports.Length} reports in: {outputDir}");
Console.ResetColor();
Console.WriteLine();
