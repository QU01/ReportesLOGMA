using System;
using System.Collections.Generic;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Text;

namespace TestReportes.Templates.Styles
{
    /// <summary>
    /// Proposal A — "Modern Slate"
    /// Clean, professional aeronautical palette: LOGMA Navy + Red accents.
    /// </summary>
    public static class ModernSlateTheme
    {
        // LOGMA brand palette
        public static readonly Color Primary = Color.FromHex("#01223C");      // LOGMA Navy (from logo)
        public static readonly Color PrimaryLight = Color.FromHex("#0A3A5E"); // Lighter navy
        public static readonly Color Accent = Color.FromHex("#F82F56");       // LOGMA Red (from logo)
        public static readonly Color AccentLight = Color.FromHex("#FDE8ED");  // Very light red
        public static readonly Color Success = Color.FromHex("#0E7A52");      // Muted green
        public static readonly Color Warning = Color.FromHex("#B45309");      // Dark amber
        public static readonly Color Danger = Color.FromHex("#F82F56");       // Red (same as accent)

        // Neutrals
        public static readonly Color TextPrimary = Color.FromHex("#0F172A");
        public static readonly Color TextSecondary = Color.FromHex("#475569");
        public static readonly Color TextMuted = Color.FromHex("#94A3B8");
        public static readonly Color Border = Color.FromHex("#CBD5E1");
        public static readonly Color Background = Color.FromHex("#F8FAFC");
        public static readonly Color Surface = Color.FromHex("#FFFFFF");

        // Table
        public static readonly Color TableHeader = Color.FromHex("#01223C");
        public static readonly Color TableHeaderText = Color.FromHex("#FFFFFF");
        public static readonly Color TableRowEven = Color.FromHex("#FFFFFF");
        public static readonly Color TableRowOdd = Color.FromHex("#F1F5F9");

        // Status badge colors
        public static Color StatusColor(string status) => status?.ToLower() switch
        {
            "completed" => Success,
            "active" => Success,
            "pending" => Warning,
            "in progress" => PrimaryLight,
            "expired" => Accent,
            _ => TextMuted
        };

        public static Color StatusBackground(string status) => status?.ToLower() switch
        {
            "completed" => Color.FromHex("#D1FAE5"),
            "active" => Color.FromHex("#D1FAE5"),
            "pending" => Color.FromHex("#FEF3C7"),
            "in progress" => Color.FromHex("#E0EDF5"),
            "expired" => Color.FromHex("#FDE8ED"),
            _ => Color.FromHex("#F1F5F9")
        };

        // Material type accent — navy/red shades only
        public static Color MaterialAccent(int typeId) => typeId switch
        {
            1 => Color.FromHex("#01223C"), // Navy for Parts
            2 => Color.FromHex("#F82F56"), // Red for Shelf Life
            3 => Color.FromHex("#0A3A5E"), // Med Navy for Tools
            4 => Color.FromHex("#1B5478"), // Light Navy for Rotable
            5 => Color.FromHex("#D12548"), // Dark Red for Consumable
            _ => Accent
        };
    }

    /// <summary>
    /// Proposal B — "Bold Aero"
    /// Richer color blocks, dark header bars, aviation-inspired. LOGMA Navy + Red.
    /// </summary>
    public static class BoldAeroTheme
    {
        // LOGMA brand palette
        public static readonly Color Primary = Color.FromHex("#01223C");      // LOGMA Navy
        public static readonly Color PrimaryLight = Color.FromHex("#0A3A5E");
        public static readonly Color Accent = Color.FromHex("#38BDF8");       // Sky Blue
        public static readonly Color AccentLight = Color.FromHex("#E0F2FE");  // Light Sky Blue
        public static readonly Color Success = Color.FromHex("#0E7A52");
        public static readonly Color Warning = Color.FromHex("#B45309");
        public static readonly Color Danger = Color.FromHex("#0EA5E9");       // Deep Sky Blue

        // Neutrals
        public static readonly Color TextPrimary = Color.FromHex("#0F172A");
        public static readonly Color TextSecondary = Color.FromHex("#475569");
        public static readonly Color TextMuted = Color.FromHex("#94A3B8");
        public static readonly Color Border = Color.FromHex("#CBD5E1");
        public static readonly Color Background = Color.FromHex("#F1F5F9");
        public static readonly Color Surface = Color.FromHex("#FFFFFF");

        // Table
        public static readonly Color TableHeader = Color.FromHex("#01223C");
        public static readonly Color TableHeaderText = Color.FromHex("#FFFFFF");
        public static readonly Color TableRowEven = Color.FromHex("#FFFFFF");
        public static readonly Color TableRowOdd = Color.FromHex("#F8FAFC");

        // Status
        public static Color StatusColor(string status) => status?.ToLower() switch
        {
            "completed" => Success,
            "active" => Success,
            "pending" => Warning,
            "in progress" => PrimaryLight,
            "expired" => Accent,
            _ => TextMuted
        };

        public static Color StatusBackground(string status) => status?.ToLower() switch
        {
            "completed" => Color.FromHex("#D1FAE5"),
            "active" => Color.FromHex("#D1FAE5"),
            "pending" => Color.FromHex("#FEF3C7"),
            "in progress" => Color.FromHex("#E0EDF5"),
            "expired" => Color.FromHex("#E0F2FE"),
            _ => Color.FromHex("#F1F5F9")
        };

        // Material type accent — navy/red shades only
        public static Color MaterialAccent(int typeId) => typeId switch
        {
            1 => Color.FromHex("#01223C"), // Navy for Parts
            2 => Color.FromHex("#38BDF8"), // Sky Blue for Shelf Life
            3 => Color.FromHex("#0A3A5E"), // Med Navy for Tools
            4 => Color.FromHex("#1B5478"), // Light Navy for Rotable
            5 => Color.FromHex("#0284C7"), // Deep Sky for Consumable
            _ => Accent
        };
    }
}
