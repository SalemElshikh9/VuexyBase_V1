using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Entities.Identities;

namespace VuexyBase.Domain.Entities.Finanical
{
    public class TransferRequest
    {
        public int Id { get; set; }
        public double AppTax { get; set; }
        public double Total { get; set; }
        public bool Confirm { get; set; }      // تم مراجعة طلب التسوية من الإدارة أم لا
        public bool IsApproved { get; set; } = false;  // تم قبول طلب التسوية أم لا
        public DateTime CreationDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? RejectReasone { get; set; }
        public string ProviderId { get; set; }
        [ForeignKey(nameof(ProviderId))]
        public virtual ApplicationDbUser Provider { get; set; }
    }
}
