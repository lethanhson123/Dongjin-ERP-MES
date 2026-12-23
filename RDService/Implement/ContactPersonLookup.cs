using Microsoft.EntityFrameworkCore;

namespace RDService.Implement
{
    /// <summary>
    /// Tra ContactPerson (bảng thuộc DB RAD) từ EmployeeCode.
    /// Tách interface để test resolve holder không cần DB RAD thật.
    /// </summary>
    public interface IContactPersonLookup
    {
        /// <summary>
        /// Trả map EmployeeCode -> ContactPerson (kèm department đầu tiên đang active).
        /// Code không tìm thấy sẽ không có trong map.
        /// </summary>
        Task<Dictionary<string, ContactPerson>> FindByEmployeeCodesAsync(IEnumerable<string> employeeCodes);
    }

    public class EfContactPersonLookup : IContactPersonLookup
    {
        private readonly RDContext.Context.Context _radContext;

        public EfContactPersonLookup(RDContext.Context.Context radContext)
        {
            _radContext = radContext;
        }

        public async Task<Dictionary<string, ContactPerson>> FindByEmployeeCodesAsync(IEnumerable<string> employeeCodes)
        {
            var result = new Dictionary<string, ContactPerson>(StringComparer.OrdinalIgnoreCase);

            var codes = employeeCodes
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (codes.Count == 0) return result;

            // Trước đây hàm này tải TOÀN BỘ ContactPeople (+ Include department) về bộ nhớ rồi
            // lọc phía client. Với bảng nhân sự lớn, mỗi lần preview phải kéo cả bảng -> request
            // rất chậm và trình duyệt tự huỷ kết nối (status 0). Giờ chỉ lọc đúng các mã cần
            // dùng (chia lô để câu SQL không quá dài), so sánh không phân biệt hoa thường.
            const int batchSize = 100;
            var people = new List<ContactPerson>();

            foreach (var batch in codes.Chunk(batchSize))
            {
                var upperCodes = batch.Select(c => c.ToUpperInvariant()).ToArray();

                var rows = await _radContext.ContactPerson
                    .AsNoTracking()
                    .Where(p => p.IsActive
                                && p.EmployeeCode != null
                                && upperCodes.Contains(p.EmployeeCode.ToUpper()))
                    .ToListAsync();

                people.AddRange(rows);
            }

            foreach (var person in people)
            {
                if (person.EmployeeCode != null && codes.Contains(person.EmployeeCode, StringComparer.OrdinalIgnoreCase))
                {
                    result[person.EmployeeCode] = person;
                }
            }

            return result;
        }
    }
}
