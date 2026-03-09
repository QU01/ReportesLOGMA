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
    /// <summary>
    /// Work Order Report — BoldAero style.
    /// Generates: WO summary page, component times, programmed-work sections,
    /// and one task-card page per task master.
    /// </summary>
    public class WorkOrderReportBoldAero : IDocument
    {
        private readonly WorkOrderReportDTO _wo;

        public WorkOrderReportBoldAero(WorkOrderReportDTO wo)
        {
            _wo = wo;
        }

        public void Compose(IDocumentContainer container)
        {
            // ── Page 1+: Work Order summary ─────────────────────────────
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.MarginHorizontal(20);
                page.MarginVertical(15);
                page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                string title = _wo.IdWorkOrderStatus == 3
                    ? "Work Order Closure"
                    : "Work Order Aperture";

                page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c, title,
                    $"WO: {_wo.InternalNumber ?? _wo.WorkOrderNumber}"));

                page.Content().Element(ComposeWorkOrderContent);
                page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
            });

            // ── Task Card pages (one per task master) ───────────────────
            if (_wo.TasksMaster != null)
            {
                foreach (var task in _wo.TasksMaster)
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.MarginHorizontal(20);
                        page.MarginVertical(15);
                        page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                        page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c,
                            "Task Card", task.WorkOrderItemNumber));

                        page.Content().Element(c => ComposeTaskCardContent(c, task));
                        page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
                    });
                }
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  WORK ORDER SUMMARY PAGE
        // ════════════════════════════════════════════════════════════════
        private void ComposeWorkOrderContent(IContainer container)
        {
            container.PaddingTop(6).Column(col =>
            {
                // Company info
                if (!string.IsNullOrEmpty(_wo.CompanyLegalName))
                {
                    col.Item().PaddingBottom(4).Column(c =>
                    {
                        c.Item().Text(_wo.CompanyLegalName)
                            .FontSize(8).Bold().FontColor(BoldAeroTheme.TextPrimary);
                        c.Item().Text(_wo.CompanyAddress)
                            .FontSize(6.5f).FontColor(BoldAeroTheme.TextSecondary);
                        if (!string.IsNullOrEmpty(_wo.AuthorizedWorkShop))
                            c.Item().Text(_wo.AuthorizedWorkShop)
                                .FontSize(6.5f).FontColor(BoldAeroTheme.TextSecondary);
                    });
                }

                // Aircraft info bar
                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                    ("W.O", _wo.InternalNumber ?? _wo.WorkOrderNumber),
                    ("Reg. Number", _wo.RegNumber),
                    ("Model", _wo.Model),
                    ("S/N", _wo.SerialNumber),
                }, 4));

                // General order info
                col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Work Order Information"));
                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                    ("Quotation Ref", _wo.QuotationNumber),
                    ("Start Date", _wo.CreateDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                    ("Close Date", _wo.FinishDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                    ("Log Sheet", _wo.LogSheet),
                }, 4));

                // Component Times
                if (_wo.AircraftTimes.Count > 0)
                {
                    col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Component Times"));

                    var timesHeaders = new[] { "Component", "Serial Number", "Model", "Times" };
                    var timesRows = _wo.AircraftTimes.Select(t =>
                    {
                        string compName = GetComponentName(t.IdComponentType);
                        var parts = new List<string>();
                        if (t.TotalHours > 0) parts.Add($"TSN: {t.TotalHours:N0}h");
                        if (t.TotalLandings > 0) parts.Add($"CSN: {t.TotalLandings:N0}");
                        if (t.TimeSinceNew > 0) parts.Add(t.IdComponentType == 4 ? $"APU Hrs: {t.TimeSinceNew:N0}" : $"TSN: {t.TimeSinceNew:N0}");
                        if (t.TimeSinceOverhaul > 0) parts.Add($"TSO: {t.TimeSinceOverhaul:N0}");
                        if (t.CycleSinceNew > 0) parts.Add(t.IdComponentType == 4 ? $"APU Cyc: {t.CycleSinceNew:N0}" : $"CSN: {t.CycleSinceNew:N0}");
                        if (t.CycleSinceOverhaul > 0) parts.Add($"CSO: {t.CycleSinceOverhaul:N0}");
                        if (parts.Count == 0) parts.Add("—");

                        return new List<string> { compName, t.SerialNumber, t.Model, string.Join(" | ", parts) };
                    }).ToList();

                    col.Item().Element(c => BoldAeroComponents.DataTable(c, timesHeaders, timesRows, BoldAeroTheme.Primary));
                }

                // ── Programmed Work ─────────────────────────────────────
                if ((_wo.TasksMaster?.Count > 0) || (_wo.TasksBoard?.Count > 0))
                {
                    col.Item().PaddingTop(4).Element(c => BoldAeroComponents.SectionTitle(c, "Programmed Work"));
                }

                int sectionCount = 0;

                // Task Master sections (MM, AD, SB)
                if (_wo.TasksMaster?.Count > 0)
                {
                    var categories = _wo.TasksMaster
                        .Select(t => t.IdTypeOfTask).Distinct().OrderBy(x => x);

                    foreach (var typeId in categories)
                    {
                        sectionCount++;
                        var items = _wo.TasksMaster.Where(t => t.IdTypeOfTask == typeId).ToList();
                        string sectionName = typeId switch
                        {
                            1 => $"Section {sectionCount}: Scheduled Maintenance",
                            2 => $"Section {sectionCount}: Airworthiness Directives",
                            3 => $"Section {sectionCount}: Service Bulletins",
                            _ => $"Section {sectionCount}: Tasks"
                        };

                        col.Item().PaddingTop(2).Text(sectionName.ToUpper())
                            .FontSize(7).Bold().FontColor(BoldAeroTheme.Accent).LetterSpacing(0.05f);

                        string[] headers;
                        List<List<string>> rows;

                        if (_wo.IdWorkOrderStatus == 3) // Closure
                        {
                            headers = typeId == 1
                                ? new[] { "Item", "Code", "Actions", "Components", "P/N Off", "S/N Off", "P/N On", "S/N On" }
                                : new[] { "Item", "Code", "Actions", "Components" };

                            int count = 0;
                            rows = items.Select(t =>
                            {
                                count++;
                                var row = new List<string>
                                {
                                    $"{sectionCount}.{count}",
                                    t.TaskCode,
                                    t.CorrectiveActions,
                                    t.NecessaryPartMaterials
                                };
                                if (typeId == 1)
                                {
                                    row.AddRange(new[] { t.ComponentPnOff, t.ComponentSnOff, t.ComponentPnOn, t.ComponentSnOn });
                                }
                                return row;
                            }).ToList();
                        }
                        else // Aperture
                        {
                            headers = new[] { "Item", "Task Code", "Title" };
                            int count = 0;
                            rows = items.Select(t =>
                            {
                                count++;
                                t.WorkOrderItemNumber = $"{sectionCount}.{count}";
                                return new List<string> { $"{sectionCount}.{count}", t.TaskCode, t.Title };
                            }).ToList();
                        }

                        col.Item().Element(c => BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary));
                    }
                }

                // Task Board sections (Discrepancies, Crew, Esthetics)
                if (_wo.TasksBoard?.Count > 0)
                {
                    var boardCategories = _wo.TasksBoard
                        .Select(t => t.TypeOfTask).Distinct().OrderBy(x => x);

                    foreach (var typeId in boardCategories)
                    {
                        sectionCount++;
                        var items = _wo.TasksBoard.Where(t => t.TypeOfTask == typeId).ToList();
                        string sectionName = typeId switch
                        {
                            1 => $"Section {sectionCount}: Discrepancies",
                            2 => $"Section {sectionCount}: Report Crew",
                            3 => $"Section {sectionCount}: Esthetics",
                            _ => $"Section {sectionCount}: Tasks"
                        };

                        col.Item().PaddingTop(2).Text(sectionName.ToUpper())
                            .FontSize(7).Bold().FontColor(BoldAeroTheme.Accent).LetterSpacing(0.05f);

                        var headers = _wo.IdWorkOrderStatus == 3
                            ? new[] { "Item", "Title", "Actions", "Components", "Related" }
                            : new[] { "Item", "Title", "Actions" };

                        int count = 0;
                        var rows = items.Select(t =>
                        {
                            count++;
                            var row = new List<string>
                            {
                                $"{sectionCount}.{count}",
                                t.Title,
                                t.CorrectiveAction
                            };
                            if (_wo.IdWorkOrderStatus == 3)
                            {
                                row.AddRange(new[] { t.NecessaryPartMaterials, t.RelatedTask });
                            }
                            return row;
                        }).ToList();

                        col.Item().Element(c => BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary));
                    }
                }

                // Footer info
                col.Item().PaddingTop(10).Border(1).BorderColor(BoldAeroTheme.Border).Padding(8).Table(table =>
                {
                    table.ColumnsDefinition(cols => { cols.RelativeColumn(); cols.RelativeColumn(); });
                    foreach (var (label, value) in new[]
                    {
                        ("Created By", _wo.UserName),
                        ("Department", _wo.Department),
                        ("Maintenance Management", _wo.MaintenanceManagement),
                        ("Responsible Executive", _wo.ResponsibleExecutive),
                    })
                    {
                        table.Cell().PaddingVertical(2).Column(c =>
                        {
                            c.Item().Text(label.ToUpper())
                                .FontSize(5.5f).FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.08f);
                            c.Item().PaddingTop(1).Text(value)
                                .FontSize(7.5f).FontColor(BoldAeroTheme.TextPrimary);
                        });
                    }
                });
            });
        }

        // ════════════════════════════════════════════════════════════════
        //  TASK CARD PAGE
        // ════════════════════════════════════════════════════════════════
        private void ComposeTaskCardContent(IContainer container, WOTaskMasterDTO task)
        {
            container.PaddingTop(6).Column(col =>
            {
                // Workshop line
                if (!string.IsNullOrEmpty(task.Workshop) && task.Workshop != "-")
                {
                    col.Item().PaddingBottom(3)
                        .Background(BoldAeroTheme.AccentLight).PaddingHorizontal(8).PaddingVertical(3)
                        .Text($"Authorized Workshop: {task.Workshop}")
                        .FontSize(7).Bold().FontColor(BoldAeroTheme.Accent);
                }

                // Task general info
                col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                {
                    ("Model", _wo.Model),
                    ("Reg. Number", _wo.RegNumber),
                    ("S/N", _wo.SerialNumber),
                    ("Work Order", _wo.InternalNumber ?? _wo.WorkOrderNumber),
                    ("Task Code", task.TaskCode),
                    ("Requirement", task.RequirementName),
                    ("Major Component", task.ComponentTypeName),
                    ("WO Item", task.WorkOrderItemNumber),
                    ("Date", _wo.CreateDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                    ("Ref AMM", task.AMMRef),
                    ("Section", ""),
                    ("Client", ""),
                }, 4));

                // Intervals
                col.Item().PaddingTop(2).Element(c => BoldAeroComponents.SectionTitle(c, "Intervals"));

                var intervalPairs = new List<(string, string)> { ("Title", task.Title) };
                if (task.IntervalHours > 0) intervalPairs.Add(("Hrs", task.IntervalHours.ToString("N0")));
                if (task.IntervalCyc > 0) intervalPairs.Add(("Ldgs/Cyc", task.IntervalCyc.ToString("N0")));
                if (task.IntervalDays > 0) intervalPairs.Add((task.IntervalDaysFormat == "m" ? "Months" : "Days", task.IntervalDays.ToString("N0")));
                if (task.IntervalAPUHours > 0) intervalPairs.Add(("APU Hrs", task.IntervalAPUHours.ToString("N0")));
                if (task.IntervalAPUCyc > 0) intervalPairs.Add(("APU Cyc", task.IntervalAPUCyc.ToString("N0")));

                col.Item().Element(c => BoldAeroComponents.InfoCard(c, intervalPairs.ToArray(), intervalPairs.Count));

                // Description & Notes
                col.Item().PaddingTop(2).Element(c =>
                {
                    var headers = new[] { "Description", "Notes" };
                    var rows = new List<List<string>> { new() { task.Description, task.Notes } };
                    BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary);
                });

                // Corrective Action box
                col.Item().PaddingTop(2).Element(c => BoldAeroComponents.SectionTitle(c, "Corrective Action"));
                col.Item()
                    .Border(1).BorderColor(BoldAeroTheme.Border)
                    .MinHeight(50).Padding(6)
                    .Text(task.CorrectiveActions)
                    .FontSize(7).FontColor(BoldAeroTheme.TextPrimary);

                // Materials (if any)
                if (task.Materials.Count > 0)
                {
                    col.Item().PaddingTop(2).Element(c => BoldAeroComponents.SectionTitle(c, "Parts"));
                    var matHeaders = new[] { "Description", "P/N", "Qty", "S/N Removed", "S/N Installed", "Observations" };
                    var matRows = task.Materials.Select(m => new List<string>
                    {
                        m.ProductName, m.PartNumber, m.Quantity.ToString(), "", "", ""
                    }).ToList();
                    col.Item().Element(c => BoldAeroComponents.DataTable(c, matHeaders, matRows, BoldAeroTheme.Primary));
                }
                else
                {
                    // Empty parts table
                    col.Item().PaddingTop(2).Element(c => BoldAeroComponents.SectionTitle(c, "Parts"));
                    var matHeaders = new[] { "Description", "P/N Removed", "S/N Removed", "P/N Installed", "S/N Installed" };
                    var emptyRows = Enumerable.Range(0, 3).Select(_ => new List<string> { "", "", "", "", "" }).ToList();
                    col.Item().Element(c => BoldAeroComponents.DataTable(c, matHeaders, emptyRows, BoldAeroTheme.Primary));
                }

                // Component On/Off (if applicable)
                if (!string.IsNullOrEmpty(task.ComponentPnOff) || !string.IsNullOrEmpty(task.ComponentPnOn))
                {
                    var compHeaders = new[] { "Removed P/N", "Removed S/N", "Installed P/N", "Installed S/N" };
                    var compRows = new List<List<string>>
                    {
                        new() { task.ComponentPnOff, task.ComponentSnOff, task.ComponentPnOn, task.ComponentSnOn }
                    };
                    col.Item().PaddingTop(2).Element(c => BoldAeroComponents.DataTable(c, compHeaders, compRows, BoldAeroTheme.Primary));
                }

                // Signature boxes
                col.Item().PaddingTop(6).Element(c => ComposeSignatureBlock(c, "Supervisor/Technician", "Inspector"));
                col.Item().PaddingTop(4).Element(c => ComposeSignatureBlock(c, "Removed By", "Installed By"));
            });
        }

        // ════════════════════════════════════════════════════════════════
        //  WORK ORDER STATUS REPORT
        // ════════════════════════════════════════════════════════════════
        public class WorkOrderStatusReportBoldAero : IDocument
        {
            private readonly WorkOrderReportDTO _wo;
            public WorkOrderStatusReportBoldAero(WorkOrderReportDTO wo) { _wo = wo; }

            public void Compose(IDocumentContainer container)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.Letter);
                    page.MarginHorizontal(20);
                    page.MarginVertical(15);
                    page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                    page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c,
                        "Work Order Status",
                        $"WO: {_wo.InternalNumber ?? _wo.WorkOrderNumber}"));

                    page.Content().Element(ComposeStatusContent);
                    page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
                });
            }

            private void ComposeStatusContent(IContainer container)
            {
                container.PaddingTop(6).Column(col =>
                {
                    // Aircraft info
                    col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                    {
                        ("W.O", _wo.InternalNumber ?? _wo.WorkOrderNumber),
                        ("Reg. Number", _wo.RegNumber),
                        ("Model", _wo.Model),
                        ("S/N", _wo.SerialNumber),
                    }, 4));

                    col.Item().Element(c => BoldAeroComponents.SectionTitle(c, "Work Order Info"));
                    col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                    {
                        ("Quotation Ref", _wo.QuotationNumber),
                        ("Start Date", _wo.CreateDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                        ("Close Date", _wo.FinishDate?.ToString("dd/MM/yyyy") ?? "N/A"),
                        ("Log Sheet", _wo.LogSheet),
                    }, 4));

                    int sectionCount = 0;

                    // Task Master status
                    if (_wo.TasksMaster?.Count > 0)
                    {
                        col.Item().PaddingTop(4).Element(c => BoldAeroComponents.SectionTitle(c, "Programmed Work"));

                        var categories = _wo.TasksMaster.Select(t => t.IdTypeOfTask).Distinct().OrderBy(x => x);
                        foreach (var typeId in categories)
                        {
                            sectionCount++;
                            var items = _wo.TasksMaster.Where(t => t.IdTypeOfTask == typeId).ToList();
                            string label = typeId switch
                            {
                                1 => $"Section {sectionCount}: Scheduled Maintenance",
                                2 => $"Section {sectionCount}: Airworthiness Directives",
                                3 => $"Section {sectionCount}: Service Bulletins",
                                _ => $"Section {sectionCount}"
                            };

                            col.Item().PaddingTop(2).Text(label.ToUpper())
                                .FontSize(7).Bold().FontColor(BoldAeroTheme.Accent).LetterSpacing(0.05f);

                            var headers = new[] { "Item", "Task Code", "Actions", "Components", "Status" };
                            int cnt = 0;
                            var rows = items.Select(t =>
                            {
                                cnt++;
                                return new List<string>
                                {
                                    $"{sectionCount}.{cnt}", t.TaskCode, t.CorrectiveActions,
                                    t.NecessaryPartMaterials, t.StatusTaskName
                                };
                            }).ToList();

                            col.Item().Element(c => BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary));
                        }
                    }

                    // Task Board status
                    if (_wo.TasksBoard?.Count > 0 && _wo.IdWorkOrderStatus == 3)
                    {
                        var boardCats = _wo.TasksBoard.Select(t => t.TypeOfTask).Distinct().OrderBy(x => x);
                        foreach (var typeId in boardCats)
                        {
                            sectionCount++;
                            var items = _wo.TasksBoard.Where(t => t.TypeOfTask == typeId).ToList();
                            string label = typeId switch
                            {
                                1 => $"Section {sectionCount}: Discrepancies",
                                2 => $"Section {sectionCount}: Report Crew",
                                3 => $"Section {sectionCount}: Esthetics",
                                _ => $"Section {sectionCount}"
                            };

                            col.Item().PaddingTop(2).Text(label.ToUpper())
                                .FontSize(7).Bold().FontColor(BoldAeroTheme.Accent).LetterSpacing(0.05f);

                            var headers = new[] { "Item", "Title", "Actions", "Components", "Status" };
                            int cnt = 0;
                            var rows = items.Select(t =>
                            {
                                cnt++;
                                return new List<string>
                                {
                                    $"{sectionCount}.{cnt}", t.Title, t.CorrectiveAction,
                                    t.NecessaryPartMaterials, t.StatusTaskName
                                };
                            }).ToList();

                            col.Item().Element(c => BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary));
                        }
                    }

                    // Total Progress table
                    col.Item().PaddingTop(6).Element(c => BoldAeroComponents.SectionTitle(c, "Total Progress"));
                    col.Item().Element(c => ComposeProgressTable(c));
                });
            }

            private void ComposeProgressTable(IContainer container)
            {
                var allStatuses = new List<int>();
                if (_wo.TasksMaster != null) allStatuses.AddRange(_wo.TasksMaster.Select(t => t.StatusTask));
                if (_wo.TasksBoard != null) allStatuses.AddRange(_wo.TasksBoard.Select(t => t.StatusTask));

                int total = allStatuses.Count;
                if (total == 0) return;

                var statusMap = new (string Name, int Id, Color Color)[]
                {
                    ("Not Started", 1, BoldAeroTheme.TextMuted),
                    ("In Progress", 2, Color.FromHex("#3B82F6")),
                    ("Stopped", 3, Color.FromHex("#F59E0B")),
                    ("Cancelled", 4, BoldAeroTheme.Danger),
                    ("Finished", 5, Color.FromHex("#10B981")),
                };

                container.Border(1).BorderColor(BoldAeroTheme.Border).Column(col =>
                {
                    // Header
                    col.Item().Background(BoldAeroTheme.Primary).PaddingHorizontal(8).PaddingVertical(4).Row(row =>
                    {
                        row.RelativeItem(4).Text("STATUS").FontSize(6).Bold().FontColor(Colors.White);
                        row.RelativeItem(2).AlignCenter().Text("QTY").FontSize(6).Bold().FontColor(Colors.White);
                        row.RelativeItem(2).AlignRight().Text("%").FontSize(6).Bold().FontColor(Colors.White);
                    });

                    foreach (var (name, id, color) in statusMap)
                    {
                        int count = allStatuses.Count(s => s == id);
                        double pct = (double)count * 100.0 / total;
                        col.Item().BorderBottom(1).BorderColor(Color.FromHex("#F1F5F9"))
                            .PaddingHorizontal(8).PaddingVertical(3).Row(row =>
                            {
                                row.RelativeItem(4).Text(name).FontSize(7).FontColor(color);
                                row.RelativeItem(2).AlignCenter().Text(count.ToString()).FontSize(7).FontColor(BoldAeroTheme.TextPrimary);
                                row.RelativeItem(2).AlignRight().Text($"{pct:N1}%").FontSize(7).FontColor(BoldAeroTheme.TextSecondary);
                            });
                    }

                    // Total row
                    col.Item().Background(BoldAeroTheme.Primary).PaddingHorizontal(8).PaddingVertical(4).Row(row =>
                    {
                        row.RelativeItem(4).Text("TOTAL").FontSize(7).Bold().FontColor(Colors.White);
                        row.RelativeItem(2).AlignCenter().Text(total.ToString()).FontSize(7).Bold().FontColor(Colors.White);
                        row.RelativeItem(2).AlignRight().Text("100%").FontSize(7).Bold().FontColor(Colors.White);
                    });
                });
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  TASKBOARD REPORT
        // ════════════════════════════════════════════════════════════════
        public class WorkOrderTaskboardReportBoldAero : IDocument
        {
            private readonly WorkOrderReportDTO _wo;
            public WorkOrderTaskboardReportBoldAero(WorkOrderReportDTO wo) { _wo = wo; }

            public void Compose(IDocumentContainer container)
            {
                if (_wo.TasksBoard == null) return;

                int? prevType = null;
                int taskCount = 0;

                foreach (var task in _wo.TasksBoard)
                {
                    if (prevType != task.TypeOfTask) { taskCount = 0; prevType = task.TypeOfTask; }
                    taskCount++;

                    int localTaskCount = taskCount;
                    var localTask = task;

                    container.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.MarginHorizontal(20);
                        page.MarginVertical(15);
                        page.DefaultTextStyle(x => x.FontFamily("Helvetica"));

                        string title = localTask.TypeOfTask switch
                        {
                            1 => "Discrepancies",
                            2 => "Crew Reports",
                            3 => "Esthetics",
                            _ => "Task"
                        };

                        page.Header().Element(c => BoldAeroComponents.ComposePageHeader(c, title,
                            $"WO: {_wo.InternalNumber ?? _wo.WorkOrderNumber}"));

                        page.Content().Element(c => ComposeTaskboardPage(c, localTask, localTaskCount));
                        page.Footer().Element(c => BoldAeroComponents.ComposePageFooter(c));
                    });
                }
            }

            private void ComposeTaskboardPage(IContainer container, WOTaskBoardDTO task, int number)
            {
                container.PaddingTop(6).Column(col =>
                {
                    // Aircraft info
                    col.Item().Element(c => BoldAeroComponents.InfoCard(c, new[]
                    {
                        ("W.O", _wo.InternalNumber ?? _wo.WorkOrderNumber),
                        ("Reg. Number", _wo.RegNumber),
                        ("Model", _wo.Model),
                        ("S/N", _wo.SerialNumber),
                    }, 4));

                    string typeLabel = task.TypeOfTask switch { 1 => "Discrepancy", 2 => "Crew Report", 3 => "Esthetic", _ => "Task" };

                    // Task header info
                    col.Item().PaddingTop(3).Element(c => BoldAeroComponents.InfoCard(c, new[]
                    {
                        ($"{typeLabel} Number", $"{task.TypeOfTask}.{number}"),
                        ("Related Task", task.RelatedTask),
                        ("Date", DateTime.Today.ToString("dd/MM/yyyy")),
                    }, 3));

                    // Title, Description, Corrective Action
                    col.Item().PaddingTop(3).Element(c =>
                    {
                        var headers = new[] { "Title", "Description", "Corrective Action" };
                        var rows = new List<List<string>> { new() { task.Title, task.Description, task.CorrectiveAction } };
                        BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary);
                    });

                    // Area / Labor
                    col.Item().PaddingTop(3).Element(c =>
                    {
                        var headers = new[] { "Area", "Labor" };
                        var rows = new List<List<string>> { new() { task.Area, task.Labor } };
                        BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary);
                    });

                    // Parts / Removed
                    col.Item().PaddingTop(3).Element(c =>
                    {
                        var headers = new[] { "Necessary Parts/Materials", "Removed Components" };
                        var rows = new List<List<string>> { new() { task.NecessaryPartMaterials, task.RemovedComponents } };
                        BoldAeroComponents.DataTable(c, headers, rows, BoldAeroTheme.Primary);
                    });

                    // Signature blocks
                    col.Item().PaddingTop(6).Element(c => ComposeSignatureBlock(c, "Removed By", "Installed By"));
                    col.Item().PaddingTop(4).Element(c => ComposeSignatureBlock(c, "Technical", "Supervisor", "Inspector"));
                });
            }

            private static void ComposeSignatureBlock(IContainer container, params string[] labels)
            {
                container.Row(row =>
                {
                    foreach (var label in labels)
                    {
                        row.RelativeItem().Border(1).BorderColor(BoldAeroTheme.Border).Padding(4).Column(col =>
                        {
                            col.Item().Text(label.ToUpper()).FontSize(5.5f).Bold().FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.08f);
                            col.Item().PaddingTop(2).Text("Name:").FontSize(6).FontColor(BoldAeroTheme.TextSecondary);
                            col.Item().MinHeight(15);
                            col.Item().Text("License No:").FontSize(6).FontColor(BoldAeroTheme.TextSecondary);
                            col.Item().MinHeight(15);
                            col.Item().Text("Signature/Date:").FontSize(6).FontColor(BoldAeroTheme.TextSecondary);
                            col.Item().MinHeight(20);
                        });
                    }
                });
            }
        }

        // ─── Shared helpers ─────────────────────────────────────────────
        private static void ComposeSignatureBlock(IContainer container, string left, string right)
        {
            container.Row(row =>
            {
                foreach (var label in new[] { left, right })
                {
                    row.RelativeItem().Border(1).BorderColor(BoldAeroTheme.Border).Padding(4).Column(col =>
                    {
                        col.Item().Text(label.ToUpper()).FontSize(5.5f).Bold().FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.08f);
                        col.Item().PaddingTop(2).Text("Name:").FontSize(6).FontColor(BoldAeroTheme.TextSecondary);
                        col.Item().MinHeight(15);
                        col.Item().Text("License Number:").FontSize(6).FontColor(BoldAeroTheme.TextSecondary);
                        col.Item().MinHeight(15);
                        col.Item().Text("Signature/Date:").FontSize(6).FontColor(BoldAeroTheme.TextSecondary);
                        col.Item().MinHeight(20);
                    });
                }
            });
        }

        private static string GetComponentName(int id) => id switch
        {
            1 => "Aircraft", 2 => "Engine", 3 => "Propeller", 4 => "APU",
            5 => "Landing Gear", 6 => "Cargo Hook", 7 => "Rescue Hoist",
            8 => "Main Rotor Hub", 9 => "Tail Rotor Hub", _ => "N/A"
        };
    }
}
