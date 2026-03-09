using System;
using System.Collections.Generic;
using System.Text;

namespace TestReportes.Models
{
    public class EntryReportModel
    {
        public string EntryNumber { get; set; } = string.Empty;
        public DateTime? EntryDate { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Invoice { get; set; } = string.Empty;
        public string AircraftBrandModel { get; set; } = string.Empty;
        public string AircraftRegNumber { get; set; } = string.Empty;
        public string AircraftSerial { get; set; } = string.Empty;
        public decimal TotalPieces { get; set; }
        public decimal TotalUnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string Route { get; set; } = string.Empty;
        public string Remission { get; set; } = string.Empty;
        public decimal Importation { get; set; }
        public decimal HandlingCost { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<WarehouseDetailModel> DataWarehouse { get; set; } = new();
    }

    public class WarehouseDetailModel
    {
        public int IdWarehouseMaterialType { get; set; }
        public string PartNumber { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string MaterialName { get; set; } = string.Empty;
        public decimal EntryQuantity { get; set; }
        public string Zone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal AdditionalCosts { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int CalibrationInterval { get; set; }
        public DateTime? CalibrationDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    // ─── Inventory Report Models ─────────────────────────────────────────

    public class InventoryItemModel
    {
        public int IdWarehouseMaterialType { get; set; }
        public string PartNumber { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string MaterialName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Zone { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal AdditionalCosts { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int CalibrationInterval { get; set; }
        public DateTime? CalibrationDate { get; set; }
        public string MaterialStatus { get; set; } = string.Empty;
        public int RemainderDays { get; set; }
        public DateTime? NextCalibration { get; set; }
        public string MaterialStatusNumber { get; set; } = string.Empty;
    }

    // ─── Release Report Models ───────────────────────────────────────────

    public class ReleaseReportModel
    {
        public string ReleaseNumber { get; set; } = string.Empty;
        public DateTime? ReleaseDate { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeLastName { get; set; } = string.Empty;
        public string EmployeeCharge { get; set; } = string.Empty;
        public string WorkOrder { get; set; } = string.Empty;
        public string AircraftBrandModel { get; set; } = string.Empty;
        public string AircraftRegNumber { get; set; } = string.Empty;
        public string AircraftSerial { get; set; } = string.Empty;
        public string Folio { get; set; } = string.Empty;
        public string ComponentsCondition { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<ReleaseDetailModel> ReleaseDetails { get; set; } = new();
    }

    public class ReleaseDetailModel
    {
        public int IdWarehouseMaterialType { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
    }

    // ─── Shared ──────────────────────────────────────────────────────────

    public enum MaterialType
    {
        Parts = 1,
        ShelfLife = 2,
        Tools = 3,
        Rotable = 4,
        Consumable = 5
    }

    public static class MaterialTypeExtensions
    {
        public static string ToLabel(this int typeId) => typeId switch
        {
            1 => "Parts",
            2 => "Shelf Life",
            3 => "Tools",
            4 => "Rotable",
            5 => "Consumable",
            _ => "Unknown"
        };

        public static string ToIcon(this int typeId) => typeId switch
        {
            1 => "PRT",
            2 => "SHL",
            3 => "TLS",
            4 => "ROT",
            5 => "CON",
            _ => "-"
        };
    }

}
