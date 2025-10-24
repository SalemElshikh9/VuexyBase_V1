using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.Common.Helpers
{
    public static class TranslationHelper
    {
        private static readonly Dictionary<string, string> ModuleTranslations = new()
        {
            { "Add-MediaCenter", "تم أضافة مركز إعلامي" },
            { "Delete-MediaCenter", "تم حذف مركز إعلامي" },
            { "Edit-MediaCenter", "تم تعديل مركز إعلامي" },

            { "Add-Nationality", "تم أضافة جنسية" },
            { "Delete-Nationality", "تم حذف جنسية" },
            { "Edit-Nationality", "تم تعديل جنسية" },


            { "Edit-Users", "تم تعديل مستخدم" },
            { "Edit-Order", "تم تعديل طلب" },

            { "Edit-Settings", "تم تعديل اداراة الصفحات الثابتة" },

            { "Add-Questions", "تم أضافة سؤال شائع" },
            { "Delete-Questions", "تم حذف سؤال شائع" },
            { "Edit-Questions", "تم تعديل سؤال شائع" },


            { "Add-OrderServiceType", "تم أضافة نوع خدمة طلب" },
            { "Delete-OrderServiceType", "تم حذف نوع خدمة طلب" },
            { "Edit-OrderServiceType", "تم تعديل نوع خدمة طلب" },

            { "Add-TreatmentType", "تم أضافة نوع طلب علاج" },
            { "Delete-TreatmentType", "تم حذف نوع خدمة طلب علاج" },
            { "Edit-TreatmentType", "تم تعديل نوع خدمة طلب علاج" },

            { "Add-CaseType", "تم أضافة نوع قضية" },
            { "Delete-CaseType", "تم حذف نوع قضية" },
            { "Edit-CaseType", "تم تعديل نوع قضية" },

            { "Add-ViolationType", "تم أضافة نوع تعدي علي الأراضي الحكومية" },
            { "Delete-ViolationType", "تم حذف نوع تعدي علي الأراضي الحكومية" },
            { "Edit-ViolationType", "تم تعديل نوع تعدي علي الأراضي الحكومية" },

            { "Add-Prison", "تم أضافة سجن" },
            { "Delete-Prison", "تم حذف سجن" },
            { "Edit-Prison", "تم تعديل سجن" },

            { "Add-DestinationEntity", "تم أضافة جهة مختصة" },
            { "Delete-DestinationEntity", "تم حذف جهة مختصة" },
            { "Edit-DestinationEntity", "تم تعديل جهة مختصة" },

            { "Add-RelativeRelation", "تم أضافة صلة قرابة" },
            { "Delete-RelativeRelation", "تم حذف صلة قرابة" },
            { "Edit-RelativeRelation", "تم تعديل صلة قرابة" },

            { "Add-Government", "تم أضافة محافظة" },
            { "Delete-Government", "تم حذف  محافظة" },
            { "Edit-Government", "تم تعديل  محافظة" },

            { "Add-Center", "تم أضافة مركز محافظة" },
            { "Delete-Center", "تم حذف مركز محافظة" },
            { "Edit-Center", "تم تعديل مركز محافظة" },

            { "Add-SendNotification", "تم أرسال أشعار" },

            { "Delete-ContactUs", "تم حذف طلب تواصل معنا" },

            { "Delete-Complaints", "تم حذف طلب شكوي أو أقتراح" },

            { "Edit-ServiceProceduresGuide", "تم تعديل دليل اجراءات الخدمات" },

            { "Edit-Admin", "تم تعديل صلاحية مستخدم" },



        };



        public static string TranslateModule(string module) =>
            ModuleTranslations.TryGetValue(module, out var translated) ? translated : module;


    }

}
