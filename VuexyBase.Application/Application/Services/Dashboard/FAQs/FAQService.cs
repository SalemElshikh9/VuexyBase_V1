using Microsoft.EntityFrameworkCore;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.FAQs;
using VuexyBase.Application.Application.ViewModels.Client;
using VuexyBase.Application.Application.ViewModels.FAQ;
using VuexyBase.Application.Application.ViewModels.TrainingPackages;
using VuexyBase.Application.Persistence;
using VuexyBase.Dashboard.ViewModels.User;
using VuexyBase.Domain.Entities.More;
using VuexyBase.Domain.Enums.Helper;

namespace VuexyBase.Application.Application.Services.Dashboard.FAQs
{
    public class FAQService : IFAQService
    {
        private readonly ApplicationDbContext _context;

        public FAQService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ChangeStatus(int id)
        {
            var res = await _context.FAQs.FindAsync(id);

            if (res is null)
                return false;

            res.IsActive = !res.IsActive;
            try
            {
                _context.FAQs.Update(res);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> Create(AddFAQViewModel input)
        {
            var fAQ = new FAQ
            {
                QuestionAr = input.QuestionAr,
                QuestionEn = input.QuestionEn,
                AnswerAr = input.AnswerAr,
                AnswerEn = input.AnswerEn,
                IsActive = true
            };
            try
            {
                await _context.FAQs.AddAsync(fAQ);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> Delete(int id)
        {
            var fAQ = await _context.FAQs.FindAsync(id);

            if (fAQ is null)
                return false;

            try
            {
                _context.FAQs.Remove(fAQ);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> Edit(UpdateFAQViewModel input)
        {
            var fAQ = await _context.FAQs.FindAsync(input.Id);

            if (fAQ is null)
                return false;

            fAQ.QuestionAr = input.QuestionAr;
            fAQ.QuestionEn = input.QuestionEn;
            fAQ.AnswerAr = input.AnswerAr;
            fAQ.AnswerEn = input.AnswerEn;
            try
            {
                _context.FAQs.Update(fAQ);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<ListResultViewModel<FAQViewModel>> FilterFAQs(int length = 10, string search = "", string status = "")
        {
            var query =  _context.FAQs.AsQueryable();

            var activeNumber = await query.CountAsync(c => c.IsActive);
            var disabledNumber = await query.CountAsync(c => !c.IsActive);
            var totalNumber = await query.CountAsync();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.QuestionAr.Contains(search) || c.QuestionEn.Contains(search) || c.AnswerAr.Contains(search) || c.AnswerEn.Contains(search));
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(status) && bool.TryParse(status, out bool isActiveStatus))
            {
                query = query.Where(c => c.IsActive == isActiveStatus);
            }

            // Materialize list; if length == 0, return all
            if (length > 0)
            {
                query = query.Take(length);
            }

            var filteredFAQs = await query
                .Select(c => new FAQViewModel
                {
                    Id = c.Id,
                    QuestionAr = c.QuestionAr,
                    QuestionEn = c.QuestionEn,
                    AnswerEn = c.AnswerEn,
                    AnswerAr = c.AnswerAr,
                    IsActive = c.IsActive,
                })
                .ToListAsync();


            return new ListResultViewModel<FAQViewModel>
            {
                ActiveCount = activeNumber,
                InactiveCount = disabledNumber,
                TotalCount = totalNumber,
                Items = filteredFAQs
            };
        }

        public async Task<ListResultViewModel<FAQViewModel>> GetFAQs()
        {
            var fAQs = await _context.FAQs
               .Select(mg => new FAQViewModel
               {
                   Id = mg.Id,
                   QuestionAr = mg.QuestionAr,
                   QuestionEn = mg.QuestionEn,
                   AnswerAr = mg.AnswerAr,
                   AnswerEn = mg.AnswerEn,
                   IsActive = mg.IsActive,
               })
               .ToListAsync();

            var total = fAQs.Count();
            var active = fAQs.Count(x => x.IsActive);
            var inactive = total - active;



            return new ListResultViewModel<FAQViewModel>
            {
                Items = fAQs,
                TotalCount = total,
                ActiveCount = active,
                InactiveCount = inactive
            };
        }
    }
}
