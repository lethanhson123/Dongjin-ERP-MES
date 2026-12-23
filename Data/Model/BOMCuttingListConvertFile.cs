using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Model
{
    public partial class BOMCuttingListConvertFile : BaseModel
    {
        public string? FileSize { get; set; }
        public long? BOMCuttingListConvertCarModelID { get; set; }
        public long? BOMCuttingListConvertL1ID { get; set; }
        public string? L1Code { get; set; }

        [NotMapped]
        public string? CarModelName { get; set; }

        public BOMCuttingListConvertFile()
        {
        }
    }
}
