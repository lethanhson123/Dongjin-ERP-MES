using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RDData.Model
{
    public class AnnualLeaveApprover : BaseModel
    {
        public int? AnnualLeaveRequestId { get; set; }
        public int? ApproverId { get; set; }
        public string? ApproverRole { get; set; }
        public int? Sequence { get; set; }
        public string? Status { get; set; }
        public DateTime? ApprovedDate { get; set; }

        public string? Comments { get; set; }

        public string? SignatureImage { get; set; }

        public DateTime? AssignedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

    }
}
