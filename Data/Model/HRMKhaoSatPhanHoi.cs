namespace Data.Model
{
    public partial class HRMKhaoSatPhanHoi : BaseModel
    {
        public DateTime? Date { get; set; }
        public long? HRMCauHoiID { get; set; }
        public long? HRMCauHoiDapAnID { get; set; }
        public HRMKhaoSatPhanHoi()
        {
        }
    }
}

