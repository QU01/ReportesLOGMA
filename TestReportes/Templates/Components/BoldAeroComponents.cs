using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TestReportes.Templates.Styles;

namespace TestReportes.Templates.Components
{
    public static class BoldAeroComponents
    {
        private static readonly string LogoPath = Path.Combine(
            AppContext.BaseDirectory, "..", "..", "..", "Static", "LOGMA_vector.svg");

        // ── Page Header ──────────────────────────────────────────────────
        public static void ComposePageHeader(IContainer container, string title, string docNumber = "")
        {
            container.Column(col =>
            {
                // Logo row on white background
                col.Item().PaddingHorizontal(20).PaddingTop(4).PaddingBottom(4).Row(logoRow =>
                {
                    if (File.Exists(LogoPath))
                    {
                        logoRow.ConstantItem(100).AlignMiddle()
                            .Svg(File.ReadAllText(LogoPath));
                    }
                    logoRow.RelativeItem(); // spacer
                    logoRow.ConstantItem(180).AlignRight().AlignBottom().Column(dateCol =>
                    {
                        dateCol.Item().Text("WAREHOUSE MANAGEMENT SYSTEM")
                            .FontSize(6).FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.15f);
                        dateCol.Item().PaddingTop(1).Text(DateTime.Now.ToString("dddd, MMMM dd, yyyy"))
                            .FontSize(7.5f).FontColor(BoldAeroTheme.TextSecondary);
                    });
                });

                // Accent strip
                col.Item().Height(3).Background(BoldAeroTheme.Accent);

                // Dark navy title bar
                col.Item()
                    .Background(BoldAeroTheme.Primary)
                    .PaddingHorizontal(20).PaddingVertical(8)
                    .Row(row =>
                    {
                        row.RelativeItem().AlignMiddle().Column(inner =>
                        {
                            inner.Item().Row(titleRow =>
                            {
                                titleRow.AutoItem()
                                    .Background(BoldAeroTheme.Accent)
                                    .PaddingHorizontal(10).PaddingVertical(3)
                                    .Text(title.ToUpper())
                                    .FontSize(12).Bold().FontColor(Colors.White).LetterSpacing(0.1f);
                            });
                        });

                        if (!string.IsNullOrEmpty(docNumber))
                        {
                            row.ConstantItem(200).AlignRight().AlignMiddle()
                                .Text(docNumber)
                                .FontSize(9).FontColor(Color.FromHex("#CBD5E1"));
                        }
                    });
            });
        }

        // ── Page Footer ──────────────────────────────────────────────────
        public static void ComposePageFooter(IContainer container, string companyName = "LOGMA")
        {
            container.Column(col =>
            {
                col.Item().Height(2).Background(BoldAeroTheme.Accent);
                col.Item().PaddingTop(4).Row(row =>
                {
                    row.RelativeItem().Text(text =>
                    {
                        text.Span($"{DateTime.Now.Year} {companyName}").FontSize(6.5f).FontColor(BoldAeroTheme.TextMuted);
                        text.Span("  |  CONFIDENTIAL").FontSize(6).FontColor(Color.FromHex("#CBD5E1")).LetterSpacing(0.1f);
                    });

                    row.ConstantItem(80).AlignRight().Text(text =>
                    {
                        text.CurrentPageNumber().FontSize(7.5f).Bold().FontColor(BoldAeroTheme.Accent);
                        text.Span(" / ").FontSize(7.5f).FontColor(BoldAeroTheme.TextMuted);
                        text.TotalPages().FontSize(7.5f).FontColor(BoldAeroTheme.TextSecondary);
                    });
                });
            });
        }

        // ── Section Title (full-width bar with accent) ───────────────────
        public static void SectionTitle(IContainer container, string title, Color? accentColor = null)
        {
            var color = accentColor ?? BoldAeroTheme.Primary;
            container
                .PaddingTop(6).PaddingBottom(2)
                .Column(col =>
                {
                    col.Item()
                        .Background(color)
                        .PaddingHorizontal(8).PaddingVertical(4)
                        .Text(title.ToUpper())
                        .FontSize(8).Bold().FontColor(Colors.White).LetterSpacing(0.08f);
                });
        }

        // ── Info Grid Card ───────────────────────────────────────────────
        public static void InfoCard(IContainer container, IEnumerable<(string Label, string Value)> fields, int columns = 4)
        {
            container
                .Background(BoldAeroTheme.Surface)
                .Border(1).BorderColor(BoldAeroTheme.Border)
                .Table(table =>
                {
                    table.ColumnsDefinition(cols =>
                    {
                        for (int i = 0; i < columns; i++)
                            cols.RelativeColumn();
                    });

                    foreach (var field in fields)
                    {
                        table.Cell()
                            .BorderBottom(1).BorderColor(Color.FromHex("#F1F5F9"))
                            .Padding(5)
                            .Column(col =>
                            {
                                col.Item().Text(field.Label.ToUpper())
                                    .FontSize(5.5f).FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.08f);
                                col.Item().PaddingTop(1).Text(field.Value)
                                    .FontSize(8f).Bold().FontColor(BoldAeroTheme.TextPrimary);
                            });
                    }
                });
        }

        // ── Stat Card Row ────────────────────────────────────────────────
        public static void StatRow(IContainer container, IEnumerable<(string Label, string Value, Color Color)> stats)
        {
            container.Row(row =>
            {
                bool first = true;
                foreach (var stat in stats)
                {
                    if (!first) row.ConstantItem(6);
                    first = false;

                    row.RelativeItem()
                        .Border(1).BorderColor(BoldAeroTheme.Border)
                        .Background(BoldAeroTheme.Surface)
                        .Column(col =>
                        {
                            col.Item().Height(2).Background(stat.Color);
                            col.Item().Padding(6).Column(inner =>
                            {
                                inner.Item().Text(stat.Label.ToUpper())
                                    .FontSize(5.5f).FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.05f);
                                inner.Item().PaddingTop(2).Text(stat.Value)
                                    .FontSize(13).Bold().FontColor(stat.Color);
                            });
                        });
                }
            });
        }

        // ── Status Badge (pill-style) ────────────────────────────────────
        public static void StatusBadge(IContainer container, string status)
        {
            container
                .Background(BoldAeroTheme.StatusBackground(status))
                .PaddingHorizontal(8).PaddingVertical(3)
                .Text(status.ToUpper())
                .FontSize(6.5f).Bold()
                .FontColor(BoldAeroTheme.StatusColor(status))
                .LetterSpacing(0.05f);
        }

        // ── Notes Box ────────────────────────────────────────────────────
        public static void NotesBox(IContainer container, string notes)
        {
            if (string.IsNullOrWhiteSpace(notes)) return;

            container
                .PaddingTop(4)
                .Row(row =>
                {
                    row.ConstantItem(3).Background(BoldAeroTheme.Accent).ExtendVertical();
                    row.RelativeItem()
                        .Background(Color.FromHex("#FFF5F7"))
                        .Padding(8)
                        .Column(col =>
                        {
                            col.Item().Text("NOTES").FontSize(6.5f).Bold()
                                .FontColor(BoldAeroTheme.Accent).LetterSpacing(0.08f);
                            col.Item().PaddingTop(2).Text(notes)
                                .FontSize(7.5f).FontColor(BoldAeroTheme.TextSecondary).LineHeight(1.3f);
                        });
                });
        }

        // ── Signature Block ──────────────────────────────────────────────
        public static void SignatureBlock(IContainer container, string name, string role,
            string? secondName = null, string? secondRole = null)
        {
            container
                .PaddingTop(15)
                .Row(row =>
                {
                    row.RelativeItem()
                        .Border(1).BorderColor(BoldAeroTheme.Border)
                        .Padding(8)
                        .Column(col =>
                        {
                            col.Item().Text("AUTHORIZED BY").FontSize(5.5f).FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.1f);
                            col.Item().PaddingTop(20).Text(""); // signature area
                            col.Item().BorderTop(1).BorderColor(BoldAeroTheme.Primary)
                                .PaddingTop(3).Text(name).FontSize(8.5f).Bold().FontColor(BoldAeroTheme.TextPrimary);
                            col.Item().Text(role).FontSize(7f).FontColor(BoldAeroTheme.TextSecondary);
                        });

                    if (!string.IsNullOrEmpty(secondName))
                    {
                        row.ConstantItem(12);
                        row.RelativeItem()
                            .Border(1).BorderColor(BoldAeroTheme.Border)
                            .Padding(8)
                            .Column(col =>
                            {
                                col.Item().Text("RECEIVED BY").FontSize(5.5f).FontColor(BoldAeroTheme.TextMuted).LetterSpacing(0.1f);
                                col.Item().PaddingTop(20).Text("");
                                col.Item().BorderTop(1).BorderColor(BoldAeroTheme.Primary)
                                    .PaddingTop(3).Text(secondName).FontSize(8.5f).Bold().FontColor(BoldAeroTheme.TextPrimary);
                                col.Item().Text(secondRole ?? "").FontSize(7f).FontColor(BoldAeroTheme.TextSecondary);
                            });
                    }
                });
        }

        // ── Data Table ───────────────────────────────────────────────────
        public static void DataTable(IContainer container, string[] headers, List<List<string>> rows,
            Color? headerColor = null)
        {
            var hdrColor = headerColor ?? BoldAeroTheme.TableHeader;

            container.Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    foreach (var _ in headers)
                        cols.RelativeColumn();
                });

                // Header
                foreach (var header in headers)
                {
                    table.Cell()
                        .Background(hdrColor)
                        .PaddingVertical(5).PaddingHorizontal(4)
                        .Text(header.ToUpper())
                        .FontSize(5.5f).Bold()
                        .FontColor(Colors.White)
                        .LetterSpacing(0.06f);
                }

                // Rows
                for (int r = 0; r < rows.Count; r++)
                {
                    var bgColor = r % 2 == 0 ? BoldAeroTheme.TableRowEven : BoldAeroTheme.TableRowOdd;
                    foreach (var cell in rows[r])
                    {
                        table.Cell()
                            .Background(bgColor)
                            .BorderBottom(1).BorderColor(Color.FromHex("#F1F5F9"))
                            .PaddingVertical(4).PaddingHorizontal(4)
                            .Text(cell)
                            .FontSize(6.5f).FontColor(BoldAeroTheme.TextPrimary);
                    }
                }
            });
        }
    }
}
