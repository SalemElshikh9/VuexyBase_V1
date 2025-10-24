using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.HealthQuestions
{
    public class HealthQuestionsViewModel
    {
        public int Id { get; set; }

        public string QuestionAr { get; set; }

        public string QuestionEn { get; set; }

        public bool IsActive { get; set; }
    }
}
