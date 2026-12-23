namespace Service.Model
{
    public partial class TraceabilityDetailModelTranfer
    {
        public TraceabilityDetail? TraceabilityDetail { get; set; }
        public List<BOM>? ListBOM { get; set; }
        public List<BOMDetail>? ListBOMDetail { get; set; }
        public List<WarehouseInputDetailBarcodeMaterial>? ListWarehouseInputDetailBarcodeMaterial { get; set; }
        public List<TraceabilityHistory>? ListTraceabilityHistory { get; set; }
        public List<torderlist>? Listtorderlist { get; set; }
        public List<torderinspection>? Listtorderinspection { get; set; }
        public List<torderlist_lp>? Listtorderlist_lp { get; set; }
        public List<torderinspection_lp>? Listtorderinspection_lp { get; set; }
        public List<torderlist_spst>? Listtorderlist_spst { get; set; }
        public List<torderinspection_spst>? Listtorderinspection_spst { get; set; }
        public List<torderlist_sw>? Listtorderlist_sw { get; set; }
        public List<torderinspection_sw>? Listtorderinspection_sw { get; set; }

        public TraceabilityDetailModelTranfer()
        {
            TraceabilityDetail = new TraceabilityDetail();
            ListBOM = new List<BOM>();
            ListBOMDetail = new List<BOMDetail>();
            ListWarehouseInputDetailBarcodeMaterial = new List<WarehouseInputDetailBarcodeMaterial>();
            ListTraceabilityHistory = new List<TraceabilityHistory>();
            Listtorderlist = new List<torderlist>();
            Listtorderinspection = new List<torderinspection>();
            Listtorderlist_lp = new List<torderlist_lp>();
            Listtorderinspection_lp = new List<torderinspection_lp>();
            Listtorderlist_spst = new List<torderlist_spst>();
            Listtorderinspection_spst = new List<torderinspection_spst>();
            Listtorderlist_sw = new List<torderlist_sw>();
            Listtorderinspection_sw = new List<torderinspection_sw>();
        }
    }
}
