using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Sliders;
using VuexyBase.Application.Application.ViewModels.Nationalities;
using VuexyBase.Application.Application.ViewModels.Sliders;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Entities.More;
using VuexyBase.Domain.Enums.Helper;

namespace VuexyBase.Application.Application.Services.Dashboard.Sliders
{
    public class SliderService : ISliderService
    {
        private readonly ApplicationDbContext _db;
        private readonly IHostingEnvironment _hostingEnvironment;

        public SliderService(ApplicationDbContext db, IHostingEnvironment hostingEnvironment)
        {
            _db = db;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task<bool> ChangeStatus(int id)
        {
            var slider = await _db.Sliders.FindAsync(id);

            if (slider is null)
                return false;

            slider.IsActive = !slider.IsActive;
            try
            {
                _db.Sliders.Update(slider);
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CreateSlider(AddSliderViewModel input)
        {
            var slider = new Slider
            {
                Image = input.Image != null ? UploadHelper.Upload(input.Image, (int)FileName.Sliders, _hostingEnvironment) : null,
                ExpirationDate = input.ExpirationDate,
                CreationDate = DateTime.UtcNow,
                IsActive = true,
            };
            try
            {
                await _db.Sliders.AddAsync(slider);
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteSlider(int id)
        {
            var slider = await _db.Sliders.FindAsync(id);

            if (slider is null)
                return false;
            try
            {
                _db.Sliders.Remove(slider);
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;

            }
        }

        public async Task<bool> EditSlider(UpdateSliderViewModel input)
        {
            var slider = await _db.Sliders.FindAsync(input.Id);

            if (slider is null)
                return false;

            slider.Image = input.Image != null ? UploadHelper.Upload(input.Image, (int)FileName.Sliders, _hostingEnvironment) : slider.Image;
            slider.ExpirationDate = input.ExpirationDate;
            try
            {
                _db.Sliders.Update(slider);
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<ListResultViewModel<SlidersViewModel>> FilterSliders(int length = 10,  string status = "")
        {
            var query = _db.Sliders.AsQueryable();

            // Stats (before filtering by search or status)
            var activeNumber =  query.Count(c => c.IsActive);
            var disabledNumber = query.Count(c => !c.IsActive);
            var totalNumber = query.Count();


            // Apply status filter
            if (!string.IsNullOrWhiteSpace(status) && bool.TryParse(status, out bool isActiveStatus))
            {
                query = query.Where(c => c.IsActive == isActiveStatus);
            }

            // Take only needed items
            var filteredslider = await query
                .Take(length)
                .Select(c => new SlidersViewModel
                {
                    Id = c.Id,
                    Image = c.Image,
                    ExpirationDate = c.ExpirationDate,
                    IsActive = c.IsActive,
                    CreationDate = c.CreationDate,
                })
                .ToListAsync();



            return new ListResultViewModel<SlidersViewModel>
            {
                ActiveCount = activeNumber,
                InactiveCount = disabledNumber,
                TotalCount = totalNumber,
                Items = filteredslider
            };
        }

        public async Task<ListResultViewModel<SlidersViewModel>> GetSliders()
        {
            var sliders = await _db.Sliders.Select(s => new SlidersViewModel
            {
                Id = s.Id,
                Image = s.Image,
                CreationDate = s.CreationDate,
                ExpirationDate = s.ExpirationDate,
                IsActive = s.IsActive
            }).ToListAsync();

            var total = sliders.Count();
            var active = sliders.Count(x => x.IsActive);
            var inactive = total - active;

            return new ListResultViewModel<SlidersViewModel>
            {
                Items = sliders,
                TotalCount = total,
                ActiveCount = active,
                InactiveCount = inactive
            };
        }
    }
}
