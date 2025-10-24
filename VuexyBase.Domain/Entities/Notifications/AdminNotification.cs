using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Domain.Enums.Notifications;

namespace VuexyBase.Domain.Entities.Notifications
{
    public class AdminNotification
    {
        [Key]
        public int Id { get; set; }

        public string MessageAr { get; set; }
        public string MessageEn { get; set; }


        public DateTime CreationDate { get; set; } = DateTime.UtcNow;

        public AdminNotificationsType Type { get; set; }

        public bool IsSeen { get; set; }

    }
}
