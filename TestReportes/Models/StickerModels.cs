using System;
using System.Collections.Generic;

namespace TestReportes.Models
{
    // ─── Sticker Report ─────────────────────────────────────────────────
    public class StickerDTO
    {
        public string RegNumber { get; set; } = string.Empty;
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string AuthorizedWorkShop { get; set; } = string.Empty;

        // Text blocks
        public string TextTasks { get; set; } = string.Empty;
        public string TextEnd { get; set; } = string.Empty;

        // Task sections (each with its own label)
        public List<StickerSectionDTO> Sections { get; set; } = new();

        // Signature
        public StickerSignatureDTO? Signature { get; set; }
    }

    public class StickerSectionDTO
    {
        public string Title { get; set; } = string.Empty;  // e.g. "Scheduled services"
        public List<StickerTaskDTO> Tasks { get; set; } = new();
    }

    public class StickerTaskDTO
    {
        public string TaskCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string CorrectiveAction { get; set; } = string.Empty;
    }

    public class StickerSignatureDTO
    {
        public string Name { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
    }
}
