using System;
using System.Collections.Generic;
using System.Text;
using TestReportes.Models;

namespace TestReportes.DataSources
{
    public static class FakeDataSource
    {
        private static readonly Random Rng = new(42);

        private static readonly string[] PartNumbers = {
        "PN-7842A", "PN-3291B", "PN-1054C", "PN-6738D", "PN-9901E",
        "PN-4420F", "PN-8817G", "PN-2256H", "PN-5573I", "PN-1189J"
    };

        private static readonly string[] ProductNames = {
        "Hydraulic Pump Assembly", "Fuel Filter Element", "Engine Mount Bolt Kit",
        "Avionics Control Unit", "Landing Gear Actuator", "Turbine Blade Set",
        "Cockpit Display Module", "Brake Assembly Kit", "Oil Cooler Unit",
        "Starter Generator", "Pitot Tube Assembly", "Wing Tip Light"
    };

        private static readonly string[] Conditions = { "NEW", "SERVICEABLE", "OVERHAULED", "REPAIRED", "AS REMOVED" };
        private static readonly string[] Zones = { "A-1", "A-2", "B-1", "B-2", "C-1", "C-2", "D-1" };
        private static readonly string[] Locations = { "Shelf 01", "Shelf 02", "Shelf 03", "Rack A", "Rack B", "Bin 01", "Bin 02" };
        private static readonly string[] AircraftModels = { "Boeing 737-800", "Airbus A320neo", "Cessna 172S", "Embraer E175" };
        private static readonly string[] Statuses = { "Completed", "Pending", "In Progress" };

        // ─── Entry Report ────────────────────────────────────────────────

        public static List<EntryReportModel> GetEntryReports(int count = 2)
        {
            return Enumerable.Range(1, count).Select(i => new EntryReportModel
            {
                EntryNumber = $"ENT-{2024000 + i}",
                EntryDate = DateTime.Now.AddDays(-Rng.Next(1, 60)),
                UserName = $"Carlos {(i % 2 == 0 ? "Méndez" : "Ríos")}",
                Role = i % 2 == 0 ? "Warehouse Manager" : "Warehouse Clerk",
                Invoice = $"INV-{Rng.Next(10000, 99999)}",
                AircraftBrandModel = Pick(AircraftModels),
                AircraftRegNumber = $"XA-{(char)('A' + Rng.Next(26))}{(char)('A' + Rng.Next(26))}{(char)('A' + Rng.Next(26))}",
                AircraftSerial = $"SN-{Rng.Next(10000, 99999)}",
                TotalPieces = Rng.Next(5, 50),
                TotalUnitPrice = Math.Round((decimal)(Rng.NextDouble() * 5000 + 500), 2),
                TotalPrice = Math.Round((decimal)(Rng.NextDouble() * 25000 + 2000), 2),
                Route = $"Route {(char)('A' + i)}-{Rng.Next(1, 10)}",
                Remission = $"REM-{Rng.Next(1000, 9999)}",
                Importation = Math.Round((decimal)(Rng.NextDouble() * 500), 2),
                HandlingCost = Math.Round((decimal)(Rng.NextDouble() * 300), 2),
                Status = Pick(Statuses),
                Notes = "Material received in good condition. All items verified against purchase order and inspection completed.",
                DataWarehouse = GenerateWarehouseDetails(Rng.Next(4, 10))
            }).ToList();
        }

        private static List<WarehouseDetailModel> GenerateWarehouseDetails(int count)
        {
            return Enumerable.Range(0, count).Select(i =>
            {
                int materialType = (i % 3) + 1; // Rotate between 1, 2, 3
                return new WarehouseDetailModel
                {
                    IdWarehouseMaterialType = materialType,
                    PartNumber = Pick(PartNumbers),
                    SerialNumber = $"SN-{Rng.Next(100000, 999999)}",
                    ProductName = Pick(ProductNames),
                    Condition = Pick(Conditions),
                    MaterialName = materialType.ToLabel(),
                    EntryQuantity = Rng.Next(1, 20),
                    Zone = Pick(Zones),
                    Location = Pick(Locations),
                    UnitPrice = Math.Round((decimal)(Rng.NextDouble() * 1000 + 50), 2),
                    AdditionalCosts = Math.Round((decimal)(Rng.NextDouble() * 100), 2),
                    ExpireDate = materialType == 2 ? DateTime.Now.AddDays(Rng.Next(30, 365)) : null,
                    CalibrationInterval = materialType == 3 ? Rng.Next(30, 180) : 0,
                    CalibrationDate = materialType == 3 ? DateTime.Now.AddDays(-Rng.Next(10, 90)) : null,
                    Notes = i % 3 == 0 ? "Inspected OK" : ""
                };
            }).ToList();
        }

        // ─── Inventory ───────────────────────────────────────────────────

        public static List<InventoryItemModel> GetInventoryItems(int count = 15)
        {
            return Enumerable.Range(0, count).Select(i =>
            {
                int materialType = (i % 3) + 1;
                return new InventoryItemModel
                {
                    IdWarehouseMaterialType = materialType,
                    PartNumber = Pick(PartNumbers),
                    SerialNumber = $"SN-{Rng.Next(100000, 999999)}",
                    ProductName = Pick(ProductNames),
                    MaterialName = materialType.ToLabel(),
                    Quantity = Rng.Next(1, 100),
                    Zone = Pick(Zones),
                    Location = Pick(Locations),
                    UnitPrice = Math.Round((decimal)(Rng.NextDouble() * 2000 + 25), 2),
                    AdditionalCosts = Math.Round((decimal)(Rng.NextDouble() * 150), 2),
                    ExpireDate = materialType == 2 ? DateTime.Now.AddDays(Rng.Next(-30, 365)) : null,
                    CalibrationInterval = materialType == 3 ? Rng.Next(30, 365) : 0,
                    CalibrationDate = materialType == 3 ? DateTime.Now.AddDays(-Rng.Next(10, 120)) : null,
                    MaterialStatus = materialType >= 2 ? (Rng.NextDouble() > 0.3 ? "Active" : "Expired") : "",
                    RemainderDays = materialType >= 2 ? Rng.Next(-10, 200) : 0,
                    NextCalibration = materialType == 3 ? DateTime.Now.AddDays(Rng.Next(5, 180)) : null,
                    MaterialStatusNumber = Rng.Next(1, 5).ToString()
                };
            }).ToList();
        }

        // ─── Release Report ──────────────────────────────────────────────

        public static List<ReleaseReportModel> GetReleaseReports(int count = 2)
        {
            return Enumerable.Range(1, count).Select(i => new ReleaseReportModel
            {
                ReleaseNumber = $"REL-{2024000 + i}",
                ReleaseDate = DateTime.Now.AddDays(-Rng.Next(1, 30)),
                UserName = $"Ana {(i % 2 == 0 ? "Torres" : "López")}",
                Role = "Warehouse Manager",
                EmployeeName = $"Miguel",
                EmployeeLastName = $"Hernández",
                EmployeeCharge = "Lead Technician",
                WorkOrder = $"WO-{Rng.Next(10000, 99999)}",
                AircraftBrandModel = Pick(AircraftModels),
                AircraftRegNumber = $"XA-{(char)('A' + Rng.Next(26))}{(char)('A' + Rng.Next(26))}{(char)('A' + Rng.Next(26))}",
                AircraftSerial = $"SN-{Rng.Next(10000, 99999)}",
                Folio = $"FOL-{Rng.Next(1000, 9999)}",
                ComponentsCondition = Pick(Conditions),
                Status = Pick(Statuses),
                Notes = "Materials released for scheduled maintenance. All items confirmed by requesting technician.",
                ReleaseDetails = GenerateReleaseDetails(Rng.Next(3, 8))
            }).ToList();
        }

        private static List<ReleaseDetailModel> GenerateReleaseDetails(int count)
        {
            return Enumerable.Range(0, count).Select(i => new ReleaseDetailModel
            {
                IdWarehouseMaterialType = (i % 3) + 1,
                SerialNumber = $"SN-{Rng.Next(100000, 999999)}",
                PartNumber = Pick(PartNumbers),
                Quantity = Rng.Next(1, 15),
                Code = $"CODE-{Rng.Next(100, 999)}",
                Condition = Pick(Conditions)
            }).ToList();
        }

        // ─── Quotation Report ────────────────────────────────────────────

        public static QuotationReportModel GetQuotationReport()
        {
            var tasks = new List<QuotationTaskDTO>();

            // Maintenance Manual tasks
            var mmTasks = new[]
            {
                ("TC-MM-001", "Engine Inspection 500h", "OEM Requirement", "71-00"),
                ("TC-MM-002", "Landing Gear Servicing", "Scheduled Maintenance", "32-10"),
                ("TC-MM-003", "Fuel System Check", "Operational Requirement", "28-20"),
            };
            foreach (var (code, title, req, ata) in mmTasks)
            {
                tasks.Add(GenerateQuotationTask(code, title, req, ata, 1, "MM"));
            }

            // Airworthiness Directives
            var adTasks = new[]
            {
                ("TC-AD-001", "AD 2024-15-09 Wing Spar Inspection", "FAA Mandatory", "57-10"),
                ("TC-AD-002", "AD 2024-08-12 Rudder Hinge Replacement", "FAA Mandatory", "55-30"),
            };
            foreach (var (code, title, req, ata) in adTasks)
            {
                tasks.Add(GenerateQuotationTask(code, title, req, ata, 2, "AD"));
            }

            // Service Bulletins
            var sbTasks = new[]
            {
                ("TC-SB-001", "SB 72-0456 Turbine Blade Upgrade", "Manufacturer Recommended", "72-50"),
                ("TC-SB-002", "SB 34-0123 Navigation Display Update", "Optional Enhancement", "34-00"),
            };
            foreach (var (code, title, req, ata) in sbTasks)
            {
                tasks.Add(GenerateQuotationTask(code, title, req, ata, 3, "SB"));
            }

            return new QuotationReportModel
            {
                WorkOrder = "WO-2024-0847",
                CreateDate = DateTime.Now.AddDays(-5),
                Model = "Boeing 737-800",
                RegNumber = "XA-LMA",
                SerialNumber = "SN-28054",
                ClientName = "Volaris Airlines S.A. de C.V.",
                Attention = "Ing. Roberto Martínez",
                Address = "Hangar 4, AICM, Col. Peñón de los Baños, CDMX, CP 15620",
                UserName = "Carlos Méndez",
                Department = "Engineering",
                MaintenanceManagement = "Ing. Ana Torres",
                ResponsibleExecutive = "Lic. Miguel Hernández",
                Tax = 16.00m,
                AirportTax = 3.50m,
                CompanyLegalName = "LOGMA Aviation Services S.A. de C.V.",
                CompanyAddress = "Blvd. Aeropuerto 2500, Apodaca, N.L., México. C.P. 66600  TEL: +52 (81) 8345-6700",
                Tasks = tasks
            };
        }

        private static QuotationTaskDTO GenerateQuotationTask(string code, string title, string req, string ata, int typeId, string typeName)
        {
            var labors = new List<QuotationLaborDTO>();
            var services = new List<QuotationServiceDTO>();
            var materials = new List<QuotationMaterialDTO>();

            // Generate 1-3 labors
            var laborNames = new[] { "Structural Inspection", "Component Removal", "NDT Testing", "System Verification", "Final Assembly" };
            var staffTypes = new[] { "AMT", "Inspector", "Avionics Tech", "NDT Specialist" };
            int laborCount = Rng.Next(1, 4);
            for (int i = 0; i < laborCount; i++)
            {
                decimal cost = Math.Round((decimal)(Rng.NextDouble() * 150 + 50), 2);
                labors.Add(new QuotationLaborDTO
                {
                    LaborName = Pick(laborNames),
                    TypeOfStaffName = Pick(staffTypes),
                    Quantity = Rng.Next(1, 8),
                    Cost = cost,
                    Price = Math.Round(cost * 1.35m, 2)
                });
            }

            // Generate 0-2 services
            if (Rng.NextDouble() > 0.3)
            {
                var serviceNames = new[] { "NDT X-Ray Inspection", "Paint Stripping", "Chrome Plating", "Heat Treatment", "Chemical Processing" };
                var serviceTypes = new[] { "NDT", "Surface Treatment", "Chemical", "Calibration" };
                var vendors = new[] { "AeroServices MX", "TechLab International", "MRO Solutions", "Precision Aero" };
                int svcCount = Rng.Next(1, 3);
                for (int i = 0; i < svcCount; i++)
                {
                    decimal cost = Math.Round((decimal)(Rng.NextDouble() * 2000 + 500), 2);
                    services.Add(new QuotationServiceDTO
                    {
                        ServiceName = Pick(serviceNames),
                        TypeOfServiceName = Pick(serviceTypes),
                        Vendor = Pick(vendors),
                        Cost = cost,
                        Price = Math.Round(cost * 1.25m, 2)
                    });
                }
            }

            // Generate 1-4 materials
            int matCount = Rng.Next(1, 5);
            for (int i = 0; i < matCount; i++)
            {
                decimal unitCost = Math.Round((decimal)(Rng.NextDouble() * 800 + 20), 2);
                materials.Add(new QuotationMaterialDTO
                {
                    ProductName = Pick(ProductNames),
                    SerialNumber = Rng.NextDouble() > 0.3 ? $"SN-{Rng.Next(100000, 999999)}" : "Virtual",
                    PartNumber = Pick(PartNumbers),
                    Quantity = Rng.Next(1, 6),
                    UnitCost = unitCost,
                    UnitPrice = Math.Round(unitCost * 1.40m, 2)
                });
            }

            return new QuotationTaskDTO
            {
                IdTaskMaster = Rng.Next(1000, 9999),
                TaskCode = code,
                Title = title,
                RequirementName = req,
                ATACode = ata,
                IdTypeOfTask = typeId,
                TypeOfTaskName = typeName,
                LaborsCost = labors.Sum(l => l.Cost * l.Quantity),
                LaborsPrice = labors.Sum(l => l.Price * l.Quantity),
                ServicesCost = services.Sum(s => s.Cost),
                ServicesPrice = services.Sum(s => s.Price),
                MaterialsCost = materials.Sum(m => m.UnitCost * m.Quantity),
                MaterialsPrice = materials.Sum(m => m.UnitPrice * m.Quantity),
                Labors = labors,
                Services = services,
                Materials = materials
            };
        }

        // ─── Work Order Report ───────────────────────────────────────────

        public static WorkOrderReportDTO GetWorkOrderReport(int status = 2)
        {
            var statusNames = new Dictionary<int, string>
            {
                { 1, "Not Started" }, { 2, "In Progress" }, { 3, "Stopped" },
                { 4, "Cancelled" }, { 5, "Finished" }
            };

            // Task Masters — MM
            var tasksMaster = new List<WOTaskMasterDTO>();
            var mmItems = new[]
            {
                ("TC-MM-001", "Engine Inspection 500h", "OEM Requirement", "71-00", "Engine"),
                ("TC-MM-002", "Landing Gear Servicing", "Scheduled Maintenance", "32-10", "Landing Gear"),
                ("TC-MM-003", "Fuel System Check", "Operational Requirement", "28-20", "Aircraft"),
            };
            foreach (var (code, title, req, amm, comp) in mmItems)
            {
                int st = Rng.Next(1, 6);
                tasksMaster.Add(new WOTaskMasterDTO
                {
                    IdTaskMaster = Rng.Next(100, 999),
                    IdTypeOfTask = 1,
                    TaskCode = code,
                    Title = title,
                    RequirementName = req,
                    AMMRef = amm,
                    ComponentTypeName = comp,
                    Workshop = "LOGMA MRO Apodaca",
                    Description = $"Perform {title.ToLower()} per manufacturer guidelines.",
                    Notes = "Reference latest revision of maintenance manual.",
                    CorrectiveActions = status == 3 ? $"Completed {title.ToLower()} — returned to service." : "",
                    NecessaryPartMaterials = Pick(ProductNames),
                    StatusTask = st,
                    StatusTaskName = statusNames[st],
                    IntervalHours = Rng.Next(250, 5000),
                    IntervalCyc = Rng.Next(100, 2000),
                    IntervalDays = Rng.Next(30, 730),
                    ComponentPnOff = Pick(PartNumbers),
                    ComponentSnOff = $"SN-{Rng.Next(100000, 999999)}",
                    ComponentPnOn = Pick(PartNumbers),
                    ComponentSnOn = $"SN-{Rng.Next(100000, 999999)}",
                    Materials = new List<WOTaskMaterialDTO>
                    {
                        new() { ProductName = Pick(ProductNames), PartNumber = Pick(PartNumbers), Quantity = Rng.Next(1,5) },
                        new() { ProductName = Pick(ProductNames), PartNumber = Pick(PartNumbers), Quantity = Rng.Next(1,3) },
                    }
                });
            }

            // Task Masters — AD
            var adItems = new[]
            {
                ("TC-AD-001", "AD 2024-15-09 Wing Spar Inspection", "FAA Mandatory", "57-10"),
                ("TC-AD-002", "AD 2024-08-12 Rudder Hinge Replacement", "FAA Mandatory", "55-30"),
            };
            foreach (var (code, title, req, amm) in adItems)
            {
                int st = Rng.Next(1, 6);
                tasksMaster.Add(new WOTaskMasterDTO
                {
                    IdTaskMaster = Rng.Next(100, 999),
                    IdTypeOfTask = 2,
                    TaskCode = code,
                    Title = title,
                    RequirementName = req,
                    AMMRef = amm,
                    ComponentTypeName = "Aircraft",
                    Workshop = "LOGMA MRO Apodaca",
                    Description = $"Perform {title.ToLower()} as mandated by airworthiness directive.",
                    Notes = "Comply before next flight.",
                    CorrectiveActions = status == 3 ? "AD complied with — released to service." : "",
                    NecessaryPartMaterials = Pick(ProductNames),
                    StatusTask = st,
                    StatusTaskName = statusNames[st],
                    IntervalHours = Rng.Next(500, 3000),
                    IntervalDays = Rng.Next(90, 365),
                    Materials = new List<WOTaskMaterialDTO>
                    {
                        new() { ProductName = Pick(ProductNames), PartNumber = Pick(PartNumbers), Quantity = Rng.Next(1,3) },
                    }
                });
            }

            // Task Masters — SB
            int sbSt = Rng.Next(1, 6);
            tasksMaster.Add(new WOTaskMasterDTO
            {
                IdTaskMaster = Rng.Next(100, 999),
                IdTypeOfTask = 3,
                TaskCode = "TC-SB-001",
                Title = "SB 72-0456 Turbine Blade Upgrade",
                RequirementName = "Manufacturer Recommended",
                AMMRef = "72-50",
                ComponentTypeName = "Engine",
                Workshop = "LOGMA MRO Apodaca",
                Description = "Upgrade turbine blades per service bulletin.",
                Notes = "Improved durability expected.",
                CorrectiveActions = status == 3 ? "SB incorporated — new blades installed." : "",
                NecessaryPartMaterials = "Turbine Blade Set",
                StatusTask = sbSt,
                StatusTaskName = statusNames[sbSt],
                IntervalHours = 2500,
                Materials = new List<WOTaskMaterialDTO>
                {
                    new() { ProductName = "Turbine Blade Set", PartNumber = "PN-7842A", Quantity = 1 },
                }
            });

            // Task Board items
            var tasksBoard = new List<WOTaskBoardDTO>();
            var discItems = new[]
            {
                ("Hydraulic Leak LH MLG", "Minor hydraulic leak detected on left main landing gear actuator.", "Replace seal and reseal actuator."),
                ("Cracked Windshield Inner Pane", "Hairline crack on inner pane, right side.", "Replace inner pane per AMM 56-10."),
            };
            foreach (var (title, desc, action) in discItems)
            {
                int st = Rng.Next(1, 6);
                tasksBoard.Add(new WOTaskBoardDTO
                {
                    TypeOfTask = 1,
                    Title = title,
                    Description = desc,
                    CorrectiveAction = action,
                    Area = "Exterior",
                    Labor = "AMT / Inspector",
                    NecessaryPartMaterials = Pick(ProductNames),
                    RemovedComponents = Pick(PartNumbers),
                    RelatedTask = "TC-MM-002",
                    StatusTask = st,
                    StatusTaskName = statusNames[st],
                });
            }

            int crSt = Rng.Next(1, 6);
            tasksBoard.Add(new WOTaskBoardDTO
            {
                TypeOfTask = 2,
                Title = "Abnormal vibration at cruise",
                Description = "Crew reported abnormal vibration at cruise power on engine #1.",
                CorrectiveAction = "Borescope inspection performed — no defects found. Vibration within limits.",
                Area = "Engine",
                Labor = "AMT",
                NecessaryPartMaterials = "N/A",
                RemovedComponents = "N/A",
                RelatedTask = "TC-MM-001",
                StatusTask = crSt,
                StatusTaskName = statusNames[crSt],
            });

            // Aircraft times
            var times = new List<WOAircraftTimesDTO>
            {
                new() { IdComponentType = 1, SerialNumber = "SN-28054", Model = "737-800", TotalHours = 34520, TotalLandings = 18700, AirConditionHours = 12400 },
                new() { IdComponentType = 2, SerialNumber = "ESN-84102", Model = "CFM56-7B26", TimeSinceNew = 15200, CycleSinceNew = 8300, TimeSinceOverhaul = 3200, CycleSinceOverhaul = 1740 },
                new() { IdComponentType = 2, SerialNumber = "ESN-84103", Model = "CFM56-7B26", TimeSinceNew = 15200, CycleSinceNew = 8280, TimeSinceOverhaul = 5100, CycleSinceOverhaul = 2780 },
                new() { IdComponentType = 4, SerialNumber = "APU-3301", Model = "GTCP131-9B", TimeSinceNew = 9800, CycleSinceNew = 7500 },
            };

            return new WorkOrderReportDTO
            {
                WorkOrderNumber = "WO-2024-0847",
                InternalNumber = "WO-INT-0423",
                RegNumber = "XA-LMA",
                Model = "Boeing 737-800",
                SerialNumber = "SN-28054",
                QuotationNumber = "QT-2024-0312",
                CreateDate = DateTime.Now.AddDays(-15),
                FinishDate = status == 3 ? DateTime.Now.AddDays(-1) : null,
                LogSheet = "LS-2024-0847",
                UserName = "Carlos Méndez",
                Department = "Engineering",
                MaintenanceManagement = "Ing. Ana Torres",
                ResponsibleExecutive = "Lic. Miguel Hernández",
                AuthorizedWorkShop = "LOGMA MRO — Apodaca, N.L.",
                IdWorkOrderStatus = status,
                CompanyLegalName = "LOGMA Aviation Services S.A. de C.V.",
                CompanyAddress = "Blvd. Aeropuerto 2500, Apodaca, N.L., México. C.P. 66600  TEL: +52 (81) 8345-6700",
                TasksMaster = tasksMaster,
                TasksBoard = tasksBoard,
                AircraftTimes = times,
            };
        }

        // ─── Sticker Report ─────────────────────────────────────────────

        public static StickerDTO GetStickerReport()
        {
            return new StickerDTO
            {
                RegNumber = "XB-BJH",
                WorkOrderNumber = "2BJH25",
                AuthorizedWorkShop = "LOGMA MRO — Apodaca, N.L.",
                TextTasks = "Con esta fecha se efectuaron los siguientes trabajos de mantenimiento:",
                Sections = new List<StickerSectionDTO>
                {
                    new()
                    {
                        Title = "Scheduled services",
                        Tasks = new List<StickerTaskDTO>
                        {
                            new() { TaskCode = "J-120001", Title = "Fuel and filters intervals for SN: 53000-54303 or 54305-54566 or 54568-54800 airframe fuel filter", CorrectiveAction = "1" },
                            new() { TaskCode = "F-050012", Title = "1200 hour or 24 month inspection", CorrectiveAction = "2" },
                            new() { TaskCode = "F-050001", Title = "Airframe periodic inspection", CorrectiveAction = "3" },
                            new() { TaskCode = "A-040055", Title = "Yoke assembly", CorrectiveAction = "4" },
                        }
                    }
                },
                TextEnd = "Certificamos que los trabajos antes mencionados en la aeronave, planeador, motor, o componente fueron efectuados, reparados e inspeccionados de acuerdo con la legislacion y reglamentacion vigente y se aprueba para regresar a servicio en condiciones de aeronavegabilidad. Los detalles pertinentes a estos trabajos se encuentran archivados en este taller aeronautico bajo la orden de trabajo no.",
                Signature = new StickerSignatureDTO
                {
                    Name = "Brandon Serrano Pineda",
                    LicenseNumber = "10313211",
                    Title = "Texto de prueba 1"
                }
            };
        }

        // ─── Helpers ─────────────────────────────────────────────────────

        private static T Pick<T>(T[] array) => array[Rng.Next(array.Length)];
    }
}
