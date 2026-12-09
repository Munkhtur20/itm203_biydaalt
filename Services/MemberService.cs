using FitnessClub.Models;

namespace FitnessClub.Services
{
    public class MemberService
    {
        private readonly JsonDataService dataService;
        private const string FileName = "members.json";

        public List<Member> Members { get; private set; }

        public MemberService(JsonDataService service)
        {
            dataService = service;
            Members = dataService.Load<Member>(FileName);
        }

        public void AddMember(Member member)
        {
            member.Id = Members.Count == 0
                ? 1
                : Members.Max(m => m.Id) + 1;

            Members.Add(member);
            Save();
        }

        public void UpdateMember(Member updatedMember)
        {
            Member? member = Members.FirstOrDefault(
                m => m.Id == updatedMember.Id);

            if (member == null)
                return;

            member.FullName = updatedMember.FullName;
            member.Phone = updatedMember.Phone;
            member.Email = updatedMember.Email;
            member.PlanName = updatedMember.PlanName;
            member.StartDate = updatedMember.StartDate;
            member.EndDate = updatedMember.EndDate;

            Save();
        }

        public void DeleteMember(int id)
        {
            Member? member = Members.FirstOrDefault(m => m.Id == id);

            if (member == null)
                return;

            Members.Remove(member);
            Save();
        }

        public List<Member> SearchMember(string keyword)
        {
            return Members
                .Where(m =>
                    m.FullName.Contains(keyword,
                        StringComparison.OrdinalIgnoreCase)
                    || m.Phone.Contains(keyword)
                    || m.Email.Contains(keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public void Save()
        {
            dataService.Save(FileName, Members);
        }
    }
}
