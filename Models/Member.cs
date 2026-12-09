namespace FitnessClub.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string PlanName { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status =>
            EndDate.Date >= DateTime.Today ? "Идэвхтэй" : "Хугацаа дууссан";
    }
}
