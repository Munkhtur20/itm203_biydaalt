namespace FitnessClub.Models
{
    public class MembershipPlan
    {
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int DurationMonths { get; set; }
    }
}
