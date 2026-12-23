namespace Repository.Interface
{
    public interface IMaterialRepository : IBaseRepository<Material>
    {
        Material GetByDescription(string Description, long? CompanyID);
        Material GetByDescription(string Description, long? CompanyID, long? CategoryMaterialID);
        Task<Material> GetByDescriptionAsync(string Description, long? CompanyID);
        Material GetByDescription_CompanyID_QuantitySNP(string Description, long? CompanyID, int? QuantitySNP);
        Material GetByDescription_CompanyID_QuantitySNP_Name(string Description, long? CompanyID, int? QuantitySNP, string Name);
        Material GetByDescription_CompanyID_QuantitySNP_Name_OriginalEquipmentManufacturer(string Description, long? CompanyID, int? QuantitySNP, string Name, string OriginalEquipmentManufacturer);
        Material GetByDescriptionFinishGoods(string Description, long? CompanyID, int? QuantitySNP);
        Task<(List<Material> Items, int TotalCount)> GetMaterialListAsync(long companyId, long categoryFamilyId, string? searchKeyword, string sortBy, string sortDirection, int page, int pageSize, bool convertedOnly = false);
        Task<List<Material>> GetMaterialSearchListAsync(long companyId, long categoryFamilyId, string? searchKeyword);
        // Tìm Terminal theo CategoryFamilyName (LIKE, không phân biệt hoa thường)
        Task<List<Material>> GetTerminalSearchListAsync(long companyId, string? categoryFamilyName, string? searchKeyword);
        // Lấy danh sách Material trùng theo khoá upsert (CompanyID + Code) — dùng cho bảng trùng lặp ở modal Quick Create
        Task<List<Material>> GetListByCompanyIdAndCodeAsync(long companyId, string code);
        Task<Material?> GetByCompanyIdAndCodeAsync(long? companyId, string code);
        // Cập nhật các cột cố định của Material Terminal theo ID (kèm audit nếu resolve được người thao tác)
        Task<int> UpdateTerminalFixedFieldsAsync(Material terminalValues, bool includeUpdateUserFields);
        Task<int> GetMaxClipSerialNumberAsync(long categoryFamilyId, string codePrefix, string codeSuffix);
        Task<Dictionary<long, string>> GetCodesByIdsAsync(List<long> materialIds);
    }
}

