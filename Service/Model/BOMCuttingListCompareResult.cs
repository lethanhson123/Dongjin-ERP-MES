namespace Service.Model
{
    public class BOMCuttingListCompareSuffixOption
    {
        public long ID { get; set; }
        public string Suffix { get; set; } = string.Empty;
        public string? Project { get; set; }
        public string? Item { get; set; }
        public string? Group { get; set; }
        public string DisplayLabel { get; set; } = string.Empty;
    }

    public class BOMCuttingListCompareResult
    {
        // Danh sách dữ liệu các dòng của File mới kèm trạng thái CHECK (True / False / NA)
        public List<Dictionary<string, object>> NewFileData { get; set; } = new List<Dictionary<string, object>>();

        // Danh sách dữ liệu các dòng của File cũ tham khảo kèm trạng thái CHECK
        public List<Dictionary<string, object>> ReferenceFileData { get; set; } = new List<Dictionary<string, object>>();

        // Tên file mới
        public string? NewFileName { get; set; }

        // Tên file tham khảo
        public string? ReferenceFileName { get; set; }

        // Số dòng khớp hoàn toàn 12 thông số kỹ thuật (True)
        public int CountTrue { get; set; }

        // Số dòng khác biệt thông số kỹ thuật (False) của File mới
        public int CountFalse { get; set; }

        // Số dòng mới xuất hiện, không tìm thấy cir_no ở file tham khảo (NA) của File mới
        public int CountNA { get; set; }

        // Số dòng khớp hoàn toàn của File cũ tham khảo (True)
        public int RefCountTrue { get; set; }

        // Số dòng khác biệt thông số kỹ thuật của File cũ tham khảo (False)
        public int RefCountFalse { get; set; }

        // Số dòng không tìm thấy cir_no ở file mới (NA - dòng bị xóa/bỏ ở bản mới)
        public int RefCountNA { get; set; }

        // Mã PartNo mới trích xuất từ cột 'part_no' ở Hàng 2 (hoặc Hàng 3) của File mới
        public string? NewFilePartNo { get; set; }

        // Mã L1 đã chọn từ dropdown
        public string? SelectedL1Code { get; set; }

        // Các dòng tham chiếu Data Source phân biệt theo suffix và Project/Item/Group.
        public List<BOMCuttingListCompareSuffixOption> DistinctSuffixes { get; set; } = new List<BOMCuttingListCompareSuffixOption>();

        // Mã mạch của dòng tạo mới đầu tiên, dùng làm ví dụ xem trước.
        public string? SampleCircuitNo { get; set; }

        // Danh sách dữ liệu Bảng Kết Quả (43 cột chuẩn Data Source + 2 cột L1 động)
        public List<Dictionary<string, object?>> ResultData { get; set; } = new List<Dictionary<string, object?>>();

        // Danh sách dữ liệu Bảng Phương Án Xử Lý (12 cột Data Source, số dòng bằng 100% số dòng lỗi của File Mới)
        public List<Dictionary<string, object?>> SolutionData { get; set; } = new List<Dictionary<string, object?>>();

        // Danh sách dữ liệu Bảng Dây Cần Xử Lý (gồm các dòng lỗi và các dòng cùng bộ SP/ST của File Mới)
        public List<Dictionary<string, object>> NewFileErrorRows { get; set; } = new List<Dictionary<string, object>>();
    }
}
