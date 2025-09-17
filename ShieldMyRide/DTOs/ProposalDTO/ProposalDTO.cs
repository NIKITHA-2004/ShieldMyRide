namespace ShieldMyRide.DTOs.ProposalDTO
{
    public class ProposalDTO
    {
        public int Id { get; set; }
        public string VehicleType { get; set; }
        public int UserAge { get; set; }
        public string CoverageType { get; set; }
        public string Addons { get; set; }
        public decimal Premium { get; set; }
        public string Status { get; set; }
    }
}
