using System.ComponentModel.DataAnnotations;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class FamAssetAllocation
    {
        public decimal? AllocationId { get; set; }

        public string? AllocationNo { get; set; }
        [Key]
        public decimal? AssetId { get; set; }

        public string? ItemName { get; set; }

        public string? Model { get; set; }

        public string? Make { get; set; }

        public string? SerialNumber { get; set; }

        public decimal? AllocatedBy { get; set; }

        public string? AllocatedByEmpName { get; set; }

        [Key]
        public decimal? AllocatedTo { get; set; }

        public string? AllocatedToEmpName { get; set; }

        public string? AllocatedToEmpDept { get; set; }

        public string? AllocatedToEmpDesignation { get; set; }

        public DateTime? AllocationDate { get; set; }

        public decimal? AssetStatus { get; set; }

        public string? AssetUpdationLiveLocation { get; set; }

        public string? AssetUpdationRemark { get; set; }

        public DateTime? AssetUpdationDate { get; set; }

        public decimal? AssetComplaintStatus { get; set; }

        public string? SurRequestReson { get; set; }

        public string? SurRequestDescription { get; set; }

        public DateTime? SurRequestDate { get; set; }

        public string? SurrenderDescription { get; set; }

        public DateTime? SurrenderDate { get; set; }

        public decimal? SurrenderBy { get; set; }

        public decimal? SurrenderTo { get; set; }

        public string? SurrenderToName { get; set; }

        public string? SurrenderByName { get; set; }

        public string? ExtraComponents { get; set; }

        public decimal? CancelAllocationStatus { get; set; }

        public DateTime? CancelDate { get; set; }

        public decimal? CancelEmpcode { get; set; }

        public string? AllocatedBag { get; set; }

        public string? SurrenderedMouse { get; set; }

        public string? SurrenderedBag { get; set; }

        public string? Billdate { get; set; }

        public string? Warrantymonths { get; set; }

        public string? Warrantystarts { get; set; }

        public string? Warrantyends { get; set; }

        public string? Warrantydays { get; set; }

        public string? Basicspec { get; set; }

        public string? AllocatedMouse { get; set; }
    }

}
