namespace Repository.Implement
{
    public class MaterialRepository : BaseRepository<Material>
    , IMaterialRepository
    {
        private readonly Context.Context.Context _context;
        public MaterialRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
        public override int Add(Material model)
        {
            int result = 0;
            try
            {
                Initialization(model);
                _context.ChangeTracker.Clear();
                var existModel = GetByCondition(o => o.CompanyID == model.CompanyID && o.Code == model.Code).FirstOrDefault();
                if (existModel == null)
                {
                    _context.Set<Material>().Add(model);
                }
                else
                {
                    if (existModel != null && existModel.ID > 0)
                    {
                        model.ID = existModel.ID;
                        _context.Set<Material>().Update(model);
                    }
                }
                result = _context.SaveChanges();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public override async Task<int> AddAsync(Material model)
        {
            int result = 0;
            try
            {
                Initialization(model);
                _context.ChangeTracker.Clear();
                var existModel = await GetByCondition(o => o.CompanyID == model.CompanyID && o.Code == model.Code).FirstOrDefaultAsync();
                if (existModel == null)
                {
                    _context.Set<Material>().Add(model);
                }
                else
                {
                    if (existModel != null && existModel.ID > 0)
                    {
                        model.ID = existModel.ID;
                        _context.Set<Material>().Update(model);
                    }
                }
                result = await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        public virtual Material GetByDescription(string Description, long? CompanyID)
        {
            var result = new Material();
            if (!string.IsNullOrEmpty(Description) && CompanyID > 0)
            {
                Description = Description.Trim();
                var MaterialConvert = _context.Set<MaterialConvert>().AsNoTracking().Where(o => o.CompanyID == CompanyID && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description && o.Quantity == null).OrderByDescending(o => o.UpdateDate).FirstOrDefault();
                if (MaterialConvert != null && MaterialConvert.ParentID > 0 && MaterialConvert.MaterialID > 0)
                {
                    result = GetByID(MaterialConvert.ParentID.Value);
                }
                else
                {
                    result = GetByCondition(o => o.CompanyID == CompanyID && o.Active == true && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).FirstOrDefault();
                }
            }
            if (result == null)
            {
                result = new Material();
                result.Active = true;
                result.Code = Description;
                result.CompanyID = CompanyID;
                result.CategoryMaterialID = 9;
                Add(result);
            }
            if (result == null)
            {
                result = new Material();
            }
            return result;
        }
        public virtual Material GetByDescription(string Description, long? CompanyID, long? CategoryMaterialID)
        {
            var result = new Material();
            if (!string.IsNullOrEmpty(Description) && CompanyID > 0)
            {
                Description = Description.Trim();
                var MaterialConvert = _context.Set<MaterialConvert>().AsNoTracking().Where(o => o.CompanyID == CompanyID && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).OrderByDescending(o=> o.UpdateDate).FirstOrDefault();
                if (MaterialConvert != null && MaterialConvert.ParentID > 0 && MaterialConvert.MaterialID > 0)
                {
                    result = GetByID(MaterialConvert.ParentID.Value);
                }
                else
                {
                    result = GetByCondition(o => o.CompanyID == CompanyID && o.Active == true && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).FirstOrDefault();
                }
            }
            if (result == null)
            {
                result = new Material();
                result.Active = true;
                result.Code = Description;
                result.CompanyID = CompanyID;
                result.CategoryMaterialID = CategoryMaterialID;
                Add(result);
            }
            if (result == null)
            {
                result = new Material();
            }
            return result;
        }
        public virtual Material GetByDescriptionFinishGoods(string Description, long? CompanyID, int? QuantitySNP)
        {
            var result = new Material();
            if (!string.IsNullOrEmpty(Description) && CompanyID > 0)
            {
                Description = Description.Trim();
                var MaterialConvert = _context.Set<MaterialConvert>().AsNoTracking().Where(o => o.CompanyID == CompanyID && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).OrderByDescending(o => o.UpdateDate).FirstOrDefault();
                if (MaterialConvert != null && MaterialConvert.ParentID > 0 && MaterialConvert.MaterialID > 0)
                {
                    result = GetByID(MaterialConvert.ParentID.Value);
                }
                else
                {
                    result = GetByCondition(o => o.CompanyID == CompanyID && o.Active == true && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).FirstOrDefault();
                }
            }
            if (result == null)
            {
                result = new Material();
                result.Active = true;
                result.Code = Description;
                result.CompanyID = CompanyID;
                result.QuantitySNP = QuantitySNP;
                result.CategoryMaterialID = 10;
                Add(result);
            }
            if (result == null)
            {
                result = new Material();
            }
            if (result != null && result.ID > 0)
            {
                result.QuantitySNP = QuantitySNP;
                result.CategoryMaterialID = 10;
                Update(result);
            }
            return result;
        }
        public virtual async Task<Material> GetByDescriptionAsync(string Description, long? CompanyID)
        {
            var result = new Material();
            if (!string.IsNullOrEmpty(Description) && CompanyID > 0)
            {
                Description = Description.Trim();
                var MaterialConvert = await _context.Set<MaterialConvert>().AsNoTracking().Where(o => o.CompanyID == CompanyID && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).OrderByDescending(o=> o.UpdateDate).FirstOrDefaultAsync();
                if (MaterialConvert != null && MaterialConvert.ParentID > 0 && MaterialConvert.MaterialID > 0)
                {
                    result = await GetByIDAsync(MaterialConvert.ParentID.Value);
                }
                else
                {
                    result = await GetByCondition(o => o.CompanyID == CompanyID && o.Active == true && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).FirstOrDefaultAsync();
                }
                if (result == null)
                {
                    result = new Material();
                    result.Active = true;
                    result.Code = Description;
                    result.CompanyID = CompanyID;
                    result.CategoryMaterialID = 9;
                    await AddAsync(result);
                }
            }
            if (result == null)
            {
                result = new Material();
            }
            return result;
        }
        public virtual Material GetByDescription_CompanyID_QuantitySNP(string Description, long? CompanyID, int? QuantitySNP)
        {
            var result = new Material();
            if (!string.IsNullOrEmpty(Description) && CompanyID > 0)
            {
                Description = Description.Trim();
                var MaterialConvert = _context.Set<MaterialConvert>().AsNoTracking().Where(o => o.CompanyID == CompanyID && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).OrderByDescending(o => o.UpdateDate).FirstOrDefault();
                if (MaterialConvert != null && MaterialConvert.ParentID > 0 && MaterialConvert.MaterialID > 0)
                {
                    result = GetByID(MaterialConvert.ParentID.Value);
                }
                else
                {
                    result = GetByCondition(o => o.CompanyID == CompanyID && o.Active == true && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).FirstOrDefault();
                }
                if (result == null)
                {
                    result = new Material();
                    result.Active = true;
                    result.Code = Description;
                    result.CompanyID = CompanyID;
                    result.CategoryMaterialID = 9;
                    Add(result);
                }
                if (QuantitySNP > 0)
                {
                    result.QuantitySNP = QuantitySNP;
                    result.CategoryMaterialID = 9;
                    Update(result);
                }
            }
            if (result == null)
            {
                result = new Material();
            }
            return result;
        }
        public virtual Material GetByDescription_CompanyID_QuantitySNP_Name(string Description, long? CompanyID, int? QuantitySNP, string Name)
        {
            var result = new Material();
            if (!string.IsNullOrEmpty(Description) && CompanyID > 0)
            {
                Description = Description.Trim();
                var MaterialConvert = _context.Set<MaterialConvert>().AsNoTracking().Where(o => o.CompanyID == CompanyID && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).OrderByDescending(o => o.UpdateDate).FirstOrDefault();
                if (MaterialConvert != null && MaterialConvert.ParentID > 0 && MaterialConvert.MaterialID > 0)
                {
                    result = GetByID(MaterialConvert.ParentID.Value);
                }
                else
                {
                    result = GetByCondition(o => o.CompanyID == CompanyID && o.Active == true && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).FirstOrDefault();
                }
                if (result == null)
                {
                    result = new Material();
                    result.Active = true;
                    result.Code = Description;
                    result.Name = Name;
                    result.CompanyID = CompanyID;
                    result.CategoryMaterialID = 9;
                    Add(result);
                }
                else
                {
                    result.Name = Name;
                    result.CategoryMaterialID = 9;
                    Update(result);
                }
                if (QuantitySNP > 0)
                {
                    result.QuantitySNP = QuantitySNP;
                    result.CategoryMaterialID = 9;
                    Update(result);
                }
            }
            if (result == null)
            {
                result = new Material();
            }
            return result;
        }
        public virtual Material GetByDescription_CompanyID_QuantitySNP_Name_OriginalEquipmentManufacturer(string Description, long? CompanyID, int? QuantitySNP, string Name, string OriginalEquipmentManufacturer)
        {
            var result = new Material();
            if (!string.IsNullOrEmpty(Description) && CompanyID > 0)
            {
                try
                {
                    Description = Description.Trim();
                    var MaterialConvert = _context.Set<MaterialConvert>().AsNoTracking().Where(o => o.CompanyID == CompanyID && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description && o.Quantity == null).OrderByDescending(o => o.UpdateDate).FirstOrDefault();
                    if (MaterialConvert != null && MaterialConvert.ParentID > 0)
                    {
                        result = GetByID(MaterialConvert.ParentID.Value);
                    }
                    else
                    {
                        result = GetByCondition(o => o.CompanyID == CompanyID && o.Active == true && EF.Functions.Collate(o.Code, "utf8mb4_bin") == Description).FirstOrDefault();
                    }
                    if (result == null)
                    {
                        result = new Material();
                        result.Active = true;
                        result.Code = Description;
                        result.Name = Name;
                        result.CompanyID = CompanyID;
                        result.CategoryMaterialID = 9;
                        if (!string.IsNullOrEmpty(OriginalEquipmentManufacturer))
                        {
                            result.OriginalEquipmentManufacturer = OriginalEquipmentManufacturer;
                        }
                        Add(result);
                    }
                    else
                    {
                        result.Name = Name;
                        result.CategoryMaterialID = 9;
                        if (!string.IsNullOrEmpty(OriginalEquipmentManufacturer))
                        {
                            OriginalEquipmentManufacturer = OriginalEquipmentManufacturer.Trim();
                            if (!string.IsNullOrEmpty(result.OriginalEquipmentManufacturer))
                            {
                                if (result.OriginalEquipmentManufacturer.Contains(OriginalEquipmentManufacturer) == false)
                                {
                                    result.OriginalEquipmentManufacturer = result.OriginalEquipmentManufacturer + ";" + OriginalEquipmentManufacturer;
                                }
                            }
                            else
                            {
                                result.OriginalEquipmentManufacturer = OriginalEquipmentManufacturer;
                            }
                        }
                        Update(result);
                    }
                    if (QuantitySNP > 0)
                    {
                        result.QuantitySNP = QuantitySNP;
                        result.QuantitySNP_TMMTIN_Last = result.QuantitySNP;
                        result.CategoryMaterialID = 9;
                        if (!string.IsNullOrEmpty(OriginalEquipmentManufacturer))
                        {
                            OriginalEquipmentManufacturer = OriginalEquipmentManufacturer.Trim();
                            if (!string.IsNullOrEmpty(result.OriginalEquipmentManufacturer))
                            {
                                if (result.OriginalEquipmentManufacturer.Contains(OriginalEquipmentManufacturer) == false)
                                {
                                    result.OriginalEquipmentManufacturer = result.OriginalEquipmentManufacturer + ";" + OriginalEquipmentManufacturer;
                                }
                            }
                            else
                            {
                                result.OriginalEquipmentManufacturer = OriginalEquipmentManufacturer;
                            }
                        }
                        Update(result);
                    }
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            if (result == null)
            {
                result = new Material();
            }
            return result;
        }

        public async Task<(List<Material> Items, int TotalCount)> GetMaterialListAsync(
            long companyId,
            long categoryFamilyId,
            string? searchKeyword,
            string sortBy,
            string sortDirection,
            int page,
            int pageSize,
            bool convertedOnly = false)
        {
            var query = _context.Set<Material>()
                .AsNoTracking()
                .Where(m => m.CompanyID == companyId
                    && m.CategoryFamilyID == categoryFamilyId
                    && m.Active == true);

            // Chỉ hiện Material đã convert đầy đủ (tất cả field family-specific đều có giá trị)
            if (convertedOnly)
            {
                var familyFilter = BuildFamilyConvertedFilter(categoryFamilyId);
                if (familyFilter != null)
                    query = query.Where(familyFilter);
            }

            // Tìm kiếm theo Code, Name, hoặc ID (partial match)
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                searchKeyword = searchKeyword.Trim();
                query = query.Where(m =>
                    m.Code.Contains(searchKeyword)
                    || m.Name.Contains(searchKeyword)
                    || EF.Functions.Like(m.ID.ToString(), "%" + searchKeyword + "%"));
            }

            // Đếm tổng số record
            var totalCount = await query.CountAsync();

            // Sắp xếp theo whitelist
            query = sortBy switch
            {
                "ID" => sortDirection == "asc" ? query.OrderBy(m => m.ID) : query.OrderByDescending(m => m.ID),
                "Code" => sortDirection == "asc" ? query.OrderBy(m => m.Code) : query.OrderByDescending(m => m.Code),
                "Name" => sortDirection == "asc" ? query.OrderBy(m => m.Name) : query.OrderByDescending(m => m.Name),
                "UpdateDate" => sortDirection == "asc" ? query.OrderBy(m => m.UpdateDate) : query.OrderByDescending(m => m.UpdateDate),
                _ => query.OrderByDescending(m => m.UpdateDate) // default sort
            };

            // Phân trang
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<List<Material>> GetMaterialSearchListAsync(
            long companyId,
            long categoryFamilyId,
            string? searchKeyword)
        {
            List<Material> result = new List<Material>();

            // Bắt buộc CompanyID > 0
            if (companyId <= 0)
            {
                return result;
            }

            var query = _context.Set<Material>()
                .AsNoTracking()
                .Where(m => m.CompanyID == companyId);

            // Filter theo CategoryFamilyID nếu có
            if (categoryFamilyId > 0)
            {
                query = query.Where(m => m.CategoryFamilyID == categoryFamilyId);
            }

            // Có searchKeyword: gộp tìm kiếm nhiều cột bằng 1 query OR (1 lần round-trip, nhanh hơn fallback)
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                searchKeyword = searchKeyword.Trim();
                query = query.Where(m =>
                    (!string.IsNullOrEmpty(m.Code) && m.Code.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.OriginalEquipmentManufacturer) && m.OriginalEquipmentManufacturer.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.CarMaker) && m.CarMaker.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.CarType) && m.CarType.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.Item) && m.Item.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.DevelopmentStage) && m.DevelopmentStage.Contains(searchKeyword))
                    || EF.Functions.Like(m.ID.ToString(), "%" + searchKeyword + "%"));
            }

            result = await query
                .OrderByDescending(m => m.UpdateDate)
                .Take(100)
                .ToListAsync();

            return result;
        }

        // Tìm Terminal theo CategoryFamilyName (LIKE, không phân biệt hoa thường)
        public async Task<List<Material>> GetTerminalSearchListAsync(
            long companyId,
            string? categoryFamilyName,
            string? searchKeyword)
        {
            List<Material> result = new List<Material>();

            // Bắt buộc CompanyID > 0
            if (companyId <= 0)
            {
                return result;
            }

            var query = _context.Set<Material>()
                .AsNoTracking()
                .Where(m => m.CompanyID == companyId);

            // Filter theo CategoryFamilyName nếu có (LIKE — MariaDB collation ci nên không phân biệt hoa thường)
            if (!string.IsNullOrWhiteSpace(categoryFamilyName))
            {
                var familyNameText = categoryFamilyName.Trim();
                query = query.Where(m => m.CategoryFamilyName != null
                    && EF.Functions.Like(m.CategoryFamilyName, "%" + familyNameText + "%"));
            }

            // Có searchKeyword: gộp tìm kiếm nhiều cột bằng 1 query OR (1 lần round-trip, nhanh hơn fallback)
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                searchKeyword = searchKeyword.Trim();
                query = query.Where(m =>
                    (!string.IsNullOrEmpty(m.Code) && m.Code.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.OriginalEquipmentManufacturer) && m.OriginalEquipmentManufacturer.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.CarMaker) && m.CarMaker.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.CarType) && m.CarType.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.Item) && m.Item.Contains(searchKeyword))
                    || (!string.IsNullOrEmpty(m.DevelopmentStage) && m.DevelopmentStage.Contains(searchKeyword))
                    || EF.Functions.Like(m.ID.ToString(), "%" + searchKeyword + "%"));
            }

            result = await query
                .OrderByDescending(m => m.UpdateDate)
                .Take(100)
                .ToListAsync();

            return result;
        }

        // Lấy danh sách Material trùng theo khoá upsert (CompanyID + Code) — collation ci nên không phân biệt hoa/thường
        public async Task<List<Material>> GetListByCompanyIdAndCodeAsync(long companyId, string code)
        {
            // Danh sách rỗng khi thiếu tham số — caller tự hiểu là không có trùng
            List<Material> duplicateMaterialList = new List<Material>();
            if (companyId <= 0 || string.IsNullOrWhiteSpace(code))
            {
                return duplicateMaterialList;
            }
            var trimmedCode = code.Trim();
            duplicateMaterialList = await _context.Set<Material>()
                .AsNoTracking()
                .Where(m => m.CompanyID == companyId && m.Code == trimmedCode)
                .OrderBy(m => m.ID)
                .ToListAsync();
            return duplicateMaterialList;
        }

        public async Task<Material?> GetByCompanyIdAndCodeAsync(long? companyId, string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            var trimmedCode = code.Trim();
            return await _context.Set<Material>()
                .AsNoTracking()
                .Where(material => material.CompanyID == companyId && material.Code == trimmedCode)
                .OrderBy(material => material.ID)
                .FirstOrDefaultAsync();
        }

        // Cập nhật các cột cố định của Material Terminal theo ID — 1 câu UPDATE chỉ SET đúng các cột liệt kê,
        // KHÔNG dùng change tracking (tránh NULL-wipe các cột khác như BaseRepository.Update)
        public async Task<int> UpdateTerminalFixedFieldsAsync(Material terminalValues, bool includeUpdateUserFields)
        {
            if (terminalValues == null || terminalValues.ID <= 0
                || (terminalValues.CompanyID ?? 0) <= 0
                || string.IsNullOrWhiteSpace(terminalValues.Code))
            {
                return 0;
            }
            var targetMaterialQuery = _context.Set<Material>()
                .Where(m => m.ID == terminalValues.ID
                    && m.CompanyID == terminalValues.CompanyID
                    && m.Code == terminalValues.Code.Trim());

            // Resolve được người thao tác (Membership ERP) → ghi luôn audit
            if (includeUpdateUserFields)
            {
                return await targetMaterialQuery.ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Name, terminalValues.Name)
                    .SetProperty(m => m.CategoryFamilyID, terminalValues.CategoryFamilyID)
                    .SetProperty(m => m.CategoryFamilyName, terminalValues.CategoryFamilyName)
                    .SetProperty(m => m.CategoryMaterialID, terminalValues.CategoryMaterialID)
                    .SetProperty(m => m.CategoryMaterialName, terminalValues.CategoryMaterialName)
                    .SetProperty(m => m.UpdateDate, terminalValues.UpdateDate)
                    .SetProperty(m => m.UpdateUserID, terminalValues.UpdateUserID)
                    .SetProperty(m => m.UpdateUserCode, terminalValues.UpdateUserCode)
                    .SetProperty(m => m.UpdateUserName, terminalValues.UpdateUserName));
            }

            // Không resolve được người thao tác → vẫn ghi UpdateDate, giữ nguyên 3 cột user cũ
            return await targetMaterialQuery.ExecuteUpdateAsync(setters => setters
                .SetProperty(m => m.Name, terminalValues.Name)
                .SetProperty(m => m.CategoryFamilyID, terminalValues.CategoryFamilyID)
                .SetProperty(m => m.CategoryFamilyName, terminalValues.CategoryFamilyName)
                .SetProperty(m => m.CategoryMaterialID, terminalValues.CategoryMaterialID)
                .SetProperty(m => m.CategoryMaterialName, terminalValues.CategoryMaterialName)
                .SetProperty(m => m.UpdateDate, terminalValues.UpdateDate));
        }
        public async Task<int> GetMaxClipSerialNumberAsync(long categoryFamilyId, string codePrefix, string codeSuffix)
        {
            var codes = await _context.Set<Material>().AsNoTracking()
                .Where(m => m.CategoryFamilyID == categoryFamilyId
                    && m.Code != null
                    && m.Code.Length == 16
                    && m.Code.StartsWith(codePrefix)
                    && m.Code.EndsWith(codeSuffix))
                .Select(m => m.Code)
                .ToListAsync();
            int maxSerial = 0;
            foreach (var code in codes)
            {
                if (int.TryParse(code.Substring(11, 3), out int serial) && serial > maxSerial)
                    maxSerial = serial;
            }
            return maxSerial;
        }

        /// <summary>
        /// Xây dựng biểu thức lọc Material "đã convert" — kiểm tra tất cả
        /// field family-specific đều có giá trị (không null) tùy theo loại Family.
        /// Trả về null nếu family code không nhận diện được.
        /// </summary>
        private System.Linq.Expressions.Expression<Func<Material, bool>>?
            BuildFamilyConvertedFilter(long categoryFamilyId)
        {
            var family = _context.CategoryFamily.AsNoTracking()
                .FirstOrDefault(f => f.ID == categoryFamilyId);
            if (family == null) return null;

            return family.Code?.ToUpper() switch
            {
                // TERMINAL: Supplier + SQ From/To + Series + Shape + Color
                "T" => m =>
                    m.CompanyID001 != null
                    && m.TerminalSqFrom != null && m.TerminalSqTo != null
                    && m.CategoryMaterialSeriesID != null
                    && m.CategoryMaterialTerminalShapeID != null
                    && m.CategoryMaterialColorID != null,

                // WIRE: Material + SQ + Color
                "W" => m =>
                    m.CategoryWIRESeriID != null
                    && m.CategoryWIRESQID != null
                    && m.CategoryWIREColorID != null,

                // PAD/VINYL SHEET: Type + Width + Height + Color
                "P" => m =>
                    m.CategoryMaterialPADTypeID != null
                    && m.CategoryMaterialPADWidthID != null
                    && m.CategoryMaterialPADHeightID != null
                    && m.CategoryMaterialColorID != null,

                // CLIP: Supplier + Usage + Waterproof + HoleType + Color
                "C" => m =>
                    m.CompanyID001 != null
                    && m.CategoryMaterialClipUsageID != null
                    && m.CategoryMaterialWaterproofID != null
                    && m.CategoryMaterialHoleTypeID != null
                    && m.CategoryMaterialColorID != null,

                // BAND CABLE: Supplier + Usage + Waterproof + HoleType + Color
                "B" => m =>
                    m.CompanyID001 != null
                    && m.CategoryMaterialBandUsageID != null
                    && m.CategoryMaterialWaterproofID != null
                    && m.CategoryMaterialHoleTypeID != null
                    && m.CategoryMaterialColorID != null,

                // SEAL: Supplier + SQ From/To + Series + SealType + Color
                "S" => m =>
                    m.CompanyID001 != null
                    && m.SealSqFrom != null && m.SealSqTo != null
                    && m.CategoryMaterialSeriesID != null
                    && m.CategoryMaterialSEALTypeID != null
                    && m.CategoryMaterialColorID != null,

                // RETAINER: Supplier + Pole + Series + TapRec + Form + Color
                "R" => m =>
                    m.CompanyID001 != null
                    && m.RetainerPole != null
                    && m.CategoryMaterialSeriesID != null
                    && m.CategoryMaterialRETAINERTapRecID != null
                    && m.CategoryMaterialRETAINERFormID != null
                    && m.CategoryMaterialColorID != null,

                // HOUSING: Supplier + Pin + Series + LockType + Color
                "H" => m =>
                    m.CompanyID001 != null
                    && m.HousingPin != null
                    && m.CategoryMaterialSeriesID != null
                    && m.CategoryMaterialHousingLockTypeID != null
                    && m.CategoryMaterialColorID != null,

                // COVER: Supplier + Pin + Series + CoverType + Color
                "V" => m =>
                    m.CompanyID001 != null
                    && m.CoverPin != null
                    && m.CategoryMaterialSeriesID != null
                    && m.CategoryMaterialCoverTypeID != null
                    && m.CategoryMaterialColorID != null,

                // TAPE: Type + Width + Length + Adhesion + Color
                "A" => m =>
                    m.CategoryMaterialTAPETapeTypeID != null
                    && m.CategoryMaterialTAPEWidthID != null
                    && m.CategoryMaterialTAPETapeLengthID != null
                    && m.CategoryMaterialTAPEAdhesionID != null
                    && m.CategoryMaterialColorID != null,

                // TUBE: Type + Form + Diameter + Length + Color
                "U" => m =>
                    m.CategoryMaterialTUBETypeID != null
                    && m.CategoryMaterialTUBEFormID != null
                    && m.CategoryMaterialTUBEDiameterID != null
                    && m.CategoryMaterialTUBELengthID != null
                    && m.CategoryMaterialColorID != null,

                _ => null
            };
        }

        public async Task<Dictionary<long, string>> GetCodesByIdsAsync(List<long> materialIds)
        {
            var result = new Dictionary<long, string>();
            if (materialIds == null || materialIds.Count == 0) return result;

            // Chunk 500 ids/lần để tránh giới hạn tham số MariaDB
            var chunkSize = 500;
            for (var i = 0; i < materialIds.Count; i += chunkSize)
            {
                var chunk = materialIds.Skip(i).Take(chunkSize).ToList();
                var rows = await _context.Set<Material>()
                    .AsNoTracking()
                    .Where(m => chunk.Contains(m.ID) && m.Code != null)
                    .Select(m => new { m.ID, m.Code })
                    .ToListAsync();

                foreach (var row in rows)
                {
                    result[row.ID] = row.Code!;
                }
            }

            return result;
        }
    }
}

