using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.Financial
{
    public class TransferRequestViewModel
    {
        public int Id { get; set; }
        public string ProviderName { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public double AppTax { get; set; }
        public double Total { get; set; }
        public double AmountDue => Total - AppTax;
        public bool Confirm { get; set; }      // تم مراجعة طلب التسوية من الإدارة أم لا
        public bool IsApproved { get; set; } = false;  // تم قبول طلب التسوية أم لا
        public DateTime CreationDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? RejectReasone { get; set; }
    }
}
