using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RDData.Model
{
    public  class AnnualLeaveViewer : BaseModel
    {
        public int? AnnualLeaveRequestId { get; set; }
        public int? ViewerId { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
