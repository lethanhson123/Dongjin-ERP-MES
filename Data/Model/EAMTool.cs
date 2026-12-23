using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Model
{
    /// <summary>
    /// Tool (khuôn/applicator) master trong DB ERP.
    /// Nguồn gốc dữ liệu ban đầu: MES legacy (TTOOLMASTER + ttoolmaster2),
    /// liên kết ngược qua SourceToolIdx / SourceToolMasterIdx để sync idempotent.
    /// </summary>
    public partial class EAMTool : BaseModel
    {
        // ── Định danh ────────────────────────────────────────────────
        public string? Applicator { get; set; }
        public long? GroupID { get; set; }           // FK → EAMLookupItem.ID (Category='tool_group')
        public string? Seq { get; set; }

        // ── Thông tin định danh / nhập kho (đối chiếu file PKI ASSET) ─
        public string? NameEn { get; set; }              // Tên tiếng Anh (cột NAME/ENGLISH)
        public string? SerialNumber { get; set; }        // Số serial (cột SERIAL)
        public string? Unit { get; set; }                // Đơn vị tính: EA/… (cột UNIT)
        public decimal? Quantity { get; set; }           // Số lượng (cột Quantity)
        public decimal? Amount { get; set; }             // Thành tiền (cột AMOUNT)
        public string? InvoiceNumber { get; set; }       // Số hoá đơn (cột INV NUMBER)
        public string? DeclarationNumber { get; set; }   // Số tờ khai hải quan (cột CUSTOM DECLARATION)
        public DateTime? PurchaseDate { get; set; }      // Ngày tờ khai (cột CUSTOM DATE)
        public decimal? PriceUSD { get; set; }           // Đơn giá USD (cột PRICE)


        // ── Thông số kỹ thuật ────────────────────────────────────────
        public string? Type { get; set; }
        public string? Gauge { get; set; }
        public string? Supplier { get; set; }
        public string? Status { get; set; }          // Working / Available / NULL
        public long? WkCnt { get; set; }
        public long? MaxCnt { get; set; }
        public long? TotWkCnt { get; set; }
        public string? SppNo { get; set; }
        public string? CoplNor { get; set; }
        public string? AnvilNor { get; set; }
        public string? CombCode { get; set; }

        // ── Liên kết nguồn MES ───────────────────────────────────────
        public int? SourceToolIdx { get; set; }          // TTOOLMASTER.TOOL_IDX
        public int? SourceToolMasterIdx { get; set; }    // ttoolmaster2.TOOLMASTER_IDX
        [NotMapped]
        public bool? IsSeqChild { get; set; }            // request routing flag for child SEQ synchronization
        [NotMapped]
        public long? SeqMasterID { get; set; }           // EAMToolSeq.ID for stable child SEQ edits
        public string? SourceSeq { get; set; }
        public DateTime? LastSyncDate { get; set; }

        // ── Field tính toán (không map DB) ───────────────────────────
        [NotMapped]
        public double WearPercent =>
            (MaxCnt.GetValueOrDefault(0) > 0 && WkCnt.GetValueOrDefault(0) > 0)
                ? Math.Min(100.0, Math.Round((double)WkCnt.GetValueOrDefault(0) / MaxCnt!.Value * 100.0, 1))
                : 0.0;

        [NotMapped]
        public string RiskLevel =>
            MaxCnt.GetValueOrDefault(0) <= 0 ? "Normal"
                : (WkCnt.GetValueOrDefault(0) >= MaxCnt!.Value ? "Overdue"
                    : (WearPercent >= 80.0 ? "Warning" : "Normal"));

        public EAMTool()
        {
            Active = true;
        }
    }

    /// <summary>Bộ lọc nâng cao cho màn Tools (truyền qua BaseParameter.SearchStringFilter*).</summary>
    public class EAMToolFilter
    {
        public string? Applicator { get; set; }
        public string? Seq { get; set; }
        public string? Status { get; set; }
        public string? Supplier { get; set; }
        public string? RiskFilter { get; set; }   // All / Normal / Warning / Overdue
        public string? DeviceCode { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Limit { get; set; } = 0;       // 0 = All
    }
}
