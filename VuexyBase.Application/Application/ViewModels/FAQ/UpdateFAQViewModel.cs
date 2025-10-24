using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VuexyBase.Application.Application.ViewModels.FAQ
{
    public class UpdateFAQViewModel
    {
        public int Id { get; set; }

        public string QuestionAr { get; set; }

        public string AnswerAr { get; set; }

        public string QuestionEn { get; set; }

        public string AnswerEn { get; set; }
    }
}
