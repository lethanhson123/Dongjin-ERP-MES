using System;
using System.Collections.Generic;
using System.Linq;

namespace RDService.Model
{
    public class AnnualLeaveOverviewFilter
    {
        public long CompanyID { get; set; }
        public int Year { get; set; }
        public long? DepartmentID { get; set; }
        public List<long>? DepartmentIds { get; set; }
        public bool? IsOffice { get; set; }
        public string? SearchString { get; set; }
        public List<string>? EmployeeCodes { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; } = 20;
        public string? SortBy { get; set; } = "EmployeeCode";
        public string? SortDirection { get; set; } = "asc";
        public string Language { get; set; } = "en";

        public const int MaximumEmployeeCodeCount = 500;

        public bool TryNormalizeEmployeeCodes(out List<string> normalizedEmployeeCodes)
        {
            normalizedEmployeeCodes = new List<string>();
            if (EmployeeCodes == null)
            {
                return true;
            }

            if (EmployeeCodes.Count > MaximumEmployeeCodeCount)
            {
                return false;
            }

            var uniqueEmployeeCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var employeeCode in EmployeeCodes)
            {
                if (string.IsNullOrWhiteSpace(employeeCode))
                {
                    continue;
                }

                var normalizedEmployeeCode = employeeCode.Trim();
                if (uniqueEmployeeCodes.Add(normalizedEmployeeCode))
                {
                    normalizedEmployeeCodes.Add(normalizedEmployeeCode);
                }
            }

            return true;
        }

        public List<long> GetEffectiveDepartmentIds()
        {
            if (DepartmentIds != null)
            {
                return DepartmentIds.Where(departmentId => departmentId > 0).Distinct().ToList();
            }

            return DepartmentID.HasValue && DepartmentID.Value > 0
                ? new List<long> { DepartmentID.Value }
                : new List<long>();
        }
    }
}
