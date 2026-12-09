using FitnessClub.Models;

namespace FitnessClub.Services
{
    public class PaymentService
    {
        private readonly JsonDataService dataService;
        private const string FileName = "payments.json";

        public List<Payment> Payments { get; private set; }

        public PaymentService(JsonDataService service)
        {
            dataService = service;
            Payments = dataService.Load<Payment>(FileName);
        }

        public void AddPayment(Payment payment)
        {
            payment.Id = Payments.Count == 0
                ? 1
                : Payments.Max(p => p.Id) + 1;

            Payments.Add(payment);
            Save();
        }

        public decimal GetTotalRevenue()
        {
            return Payments.Sum(p => p.Amount);
        }

        public void DeletePayment(int id)
        {
            Payment? payment = Payments.FirstOrDefault(p => p.Id == id);

            if (payment == null)
                return;

            Payments.Remove(payment);
            Save();
        }

        public void Save()
        {
            dataService.Save(FileName, Payments);
        }
    }
}
