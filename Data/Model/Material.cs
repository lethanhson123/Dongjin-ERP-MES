namespace Data.Model
{
    public partial class Material : BaseModel
    {
        public string? PartNumber { get; set; }
        public bool? IsSNP { get; set; }
        public bool? IsFIFO { get; set; }
        public bool? IsSpecial { get; set; }
        public long? MESID { get; set; }
        public DateTime? MESCreateDate { get; set; }
        public string? MESCreateUserCode { get; set; }
        public string? MESCreateUserName { get; set; }
        public DateTime? MESUpdateDate { get; set; }
        public string? MESUpdateUserCode { get; set; }
        public string? MESUpdateUserName { get; set; }
        public long? FactoryID { get; set; }
        public string? FactoryName { get; set; }
        public bool? IsFactory01 { get; set; }
        public bool? IsFactory02 { get; set; }
        public decimal? QuantityInput { get; set; }
        public decimal? QuantityOutput { get; set; }
        public int? QuantitySNP { get; set; }
        public int? QuantitySNP_TMMTIN_Last { get; set; }
        public decimal? Quantity { get; set; }
        public long? CategoryMaterialID { get; set; }
        public string? CategoryMaterialName { get; set; }
        public long? CategoryLocationID { get; set; }
        public string? CategoryLocationName { get; set; }
        public string? Process { get; set; }
        public long? CategoryFamilyID { get; set; }
        public string? CategoryFamilyName { get; set; }
        public long? CategoryLineID { get; set; }
        public string? CategoryLineName { get; set; }
        public string? OriginalEquipmentManufacturer { get; set; }
        public string? CarMaker { get; set; }
        public string? CarType { get; set; }
        public string? VehicleCode { get; set; }
        public string? SubModel { get; set; }
        public string? Item { get; set; }
        public string? DevelopmentStage { get; set; }        
        public long? CategoryLocationID01 { get; set; }
        public string? CategoryLocationName01 { get; set; }
        public decimal? TerminalSqFrom { get; set; }
        public decimal? TerminalSqTo { get; set; }
        public decimal? SealSqFrom { get; set; }
        public decimal? SealSqTo { get; set; }
        public decimal? Diameter { get; set; }
        public long? CategoryWIREColorID { get; set; }
        public long? CategoryWIRESeriID { get; set; }
        public long? CategoryWIREShapeID { get; set; }
        public long? CategoryWIRESQID { get; set; }
        public long? CategoryMaterialSeriesID { get; set; }
        public long? CategoryMaterialTerminalShapeID { get; set; }
        public long? CategoryMaterialColorID { get; set; }
        public long? CategoryMaterialTerminalSQID { get; set; }
        public long? CategoryMaterialPADTypeID { get; set; }
        public long? CategoryMaterialPADWidthID { get; set; }
        public long? CategoryMaterialPADHeightID { get; set; }
        public long? CategoryMaterialClipUsageID { get; set; }
        public long? CategoryMaterialWaterproofID { get; set; }
        public long? CategoryMaterialHoleTypeID { get; set; }
        public long? CategoryMaterialBandUsageID { get; set; }
        public long? CategoryMaterialSEALTypeID { get; set; }
        public int? RetainerPole { get; set; }
        public long? CategoryMaterialRETAINERTapRecID { get; set; }
        public long? CategoryMaterialRETAINERFormID { get; set; }
        public int? HousingPin { get; set; }
        public long? CategoryMaterialHousingLockTypeID { get; set; }
        public int? CoverPin { get; set; }
        public long? CategoryMaterialCoverTypeID { get; set; }
        public long? CategoryMaterialTAPETapeTypeID { get; set; }
        public long? CategoryMaterialTAPEWidthID { get; set; }
        public long? CategoryMaterialTAPETapeLengthID { get; set; }
        public long? CategoryMaterialTAPEAdhesionID { get; set; }
        public long? CategoryMaterialTUBETypeID { get; set; }
        public long? CategoryMaterialTUBEFormID { get; set; }
        public long? CategoryMaterialTUBEDiameterID { get; set; }
        public long? CategoryMaterialTUBELengthID { get; set; }
        public long? CategoryMaterialLABELTypeID { get; set; }
        public long? CategoryMaterialLABELLengthID { get; set; }
        public long? CategoryMaterialLABELWidthID { get; set; }
        public long? CategoryMaterialGrommetTypeID { get; set; }
        public long? CategoryMaterialGrommetMaterialID { get; set; }
        public long? CategoryMaterialGrommetPanelHoleShapeID { get; set; }
        public long? CategoryMaterialGrommetBundleSizeID { get; set; }
        public long? CategoryMaterialGrommetPanelHoleSizeID { get; set; }
        public long? CategoryMaterialProtectorMaterialID { get; set; }
        public long? CategoryMaterialProtectorSpecificationID { get; set; }
        public long? CategoryMaterialProtectorShapeID { get; set; }
        public long? CompanyID001 { get; set; }
        public decimal? DiameterTo { get; set; }
        public string? Source { get; set; }
        public long? CategoryUnitID { get; set; }
        public string? CategoryUnitName { get; set; }

        public Material()
        {
            Active = true;
        }
    }
}

