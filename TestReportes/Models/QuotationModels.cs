using System;
using System.Collections.Generic;

namespace TestReportes.Models
{
    // ─── Quotation General Info ─────────────────────────────────────────
    public class QuotationReportModel
    {
        public string WorkOrder { get; set; } = string.Empty;
        public DateTime? CreateDate { get; set; }
        public string Model { get; set; } = string.Empty;
        public string RegNumber { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;

        // Client info
        public string ClientName { get; set; } = string.Empty;
        public string Attention { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Final section
        public string UserName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string MaintenanceManagement { get; set; } = string.Empty;
        public string ResponsibleExecutive { get; set; } = string.Empty;

        // Tax
        public decimal Tax { get; set; }
        public decimal AirportTax { get; set; }

        // Company info for header
        public string CompanyLegalName { get; set; } = string.Empty;
        public string CompanyAddress { get; set; } = string.Empty;

        // Detail tasks
        public List<QuotationTaskDTO> Tasks { get; set; } = new();
    }

    // ─── Task Card (detail line) ────────────────────────────────────────
    public class QuotationTaskDTO
    {
        public int IdTaskMaster { get; set; }
        public string TaskCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string RequirementName { get; set; } = string.Empty;
        public string ATACode { get; set; } = string.Empty;
        public int IdTypeOfTask { get; set; }
        public string TypeOfTaskName { get; set; } = string.Empty; // MM, AD, SB

        // Costs (internal)
        public decimal LaborsCost { get; set; }
        public decimal ServicesCost { get; set; }
        public decimal MaterialsCost { get; set; }

        // Prices (external / client-facing)
        public decimal LaborsPrice { get; set; }
        public decimal ServicesPrice { get; set; }
        public decimal MaterialsPrice { get; set; }

        // Sub-detail items
        public List<QuotationLaborDTO> Labors { get; set; } = new();
        public List<QuotationServiceDTO> Services { get; set; } = new();
        public List<QuotationMaterialDTO> Materials { get; set; } = new();
    }

    // ─── Labor ──────────────────────────────────────────────────────────
    public class QuotationLaborDTO
    {
        public string LaborName { get; set; } = string.Empty;
        public string TypeOfStaffName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
    }

    // ─── External Service ───────────────────────────────────────────────
    public class QuotationServiceDTO
    {
        public string ServiceName { get; set; } = string.Empty;
        public string TypeOfServiceName { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
    }

    // ─── Material ───────────────────────────────────────────────────────
    public class QuotationMaterialDTO
    {
        public string ProductName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
