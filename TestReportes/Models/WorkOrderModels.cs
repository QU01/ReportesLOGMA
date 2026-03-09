using System;
using System.Collections.Generic;

namespace TestReportes.Models
{
    // ─── Work Order ─────────────────────────────────────────────────────
    public class WorkOrderReportDTO
    {
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string InternalNumber { get; set; } = string.Empty;
        public string RegNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string QuotationNumber { get; set; } = string.Empty;
        public DateTime? CreateDate { get; set; }
        public DateTime? FinishDate { get; set; }
        public string LogSheet { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string MaintenanceManagement { get; set; } = string.Empty;
        public string ResponsibleExecutive { get; set; } = string.Empty;
        public string AuthorizedWorkShop { get; set; } = string.Empty;
        public int IdWorkOrderStatus { get; set; } // 1=Not started, 2=Open, 3=Closed

        // Company
        public string CompanyLegalName { get; set; } = string.Empty;
        public string CompanyAddress { get; set; } = string.Empty;

        // Children
        public List<WOTaskMasterDTO> TasksMaster { get; set; } = new();
        public List<WOTaskBoardDTO> TasksBoard { get; set; } = new();
        public List<WOAircraftTimesDTO> AircraftTimes { get; set; } = new();
    }

    // ─── Task Master (scheduled tasks) ──────────────────────────────────
    public class WOTaskMasterDTO
    {
        public int IdTaskMaster { get; set; }
        public int IdTypeOfTask { get; set; } // 1=MM, 2=AD, 3=SB
        public string TaskCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string RequirementName { get; set; } = string.Empty;
        public string ComponentTypeName { get; set; } = string.Empty;
        public string WorkOrderItemNumber { get; set; } = string.Empty;
        public string AMMRef { get; set; } = string.Empty;
        public string CorrectiveActions { get; set; } = string.Empty;
        public string NecessaryPartMaterials { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public string Workshop { get; set; } = string.Empty;

        // Components on/off
        public string ComponentPnOff { get; set; } = string.Empty;
        public string ComponentSnOff { get; set; } = string.Empty;
        public string ComponentPnOn { get; set; } = string.Empty;
        public string ComponentSnOn { get; set; } = string.Empty;

        // Status
        public int StatusTask { get; set; }
        public string StatusTaskName { get; set; } = string.Empty;

        // Intervals
        public decimal IntervalHours { get; set; }
        public decimal IntervalCyc { get; set; }
        public decimal IntervalDays { get; set; }
        public string IntervalDaysFormat { get; set; } = "d";
        public decimal IntervalAirCondHours { get; set; }
        public decimal IntervalAPUHours { get; set; }
        public decimal IntervalAPUCyc { get; set; }
        public decimal IntervalRin { get; set; }
        public decimal IntervalCSN1ng { get; set; }
        public decimal IntervalCSN2np { get; set; }

        // Materials (for task card detail page)
        public List<WOTaskMaterialDTO> Materials { get; set; } = new();
    }

    // ─── Task Board (discrepancies, crew, esthetics) ────────────────────
    public class WOTaskBoardDTO
    {
        public int TypeOfTask { get; set; } // 1=Discrepancy, 2=Crew Report, 3=Esthetics
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CorrectiveAction { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string Labor { get; set; } = string.Empty;
        public string NecessaryPartMaterials { get; set; } = string.Empty;
        public string RemovedComponents { get; set; } = string.Empty;
        public string RelatedTask { get; set; } = string.Empty;
        public int StatusTask { get; set; }
        public string StatusTaskName { get; set; } = string.Empty;
        public string WorkOrderItemNumber { get; set; } = string.Empty;
    }

    // ─── Aircraft Times ─────────────────────────────────────────────────
    public class WOAircraftTimesDTO
    {
        public int IdComponentType { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal? TotalHours { get; set; }
        public decimal? TotalLandings { get; set; }
        public decimal? AirConditionHours { get; set; }
        public decimal? TotalRin { get; set; }
        public decimal? TimeSinceNew { get; set; }
        public decimal? TimeSinceOverhaul { get; set; }
        public decimal? CycleSinceNew { get; set; }
        public decimal? CycleSinceOverhaul { get; set; }
        public decimal? CSN1ng { get; set; }
        public decimal? CSN2np { get; set; }
    }

    // ─── Task Material ──────────────────────────────────────────────────
    public class WOTaskMaterialDTO
    {
        public string ProductName { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}
