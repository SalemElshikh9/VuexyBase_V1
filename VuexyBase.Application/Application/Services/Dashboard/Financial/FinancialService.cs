using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Helpers;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Financial;
using VuexyBase.Application.Application.ViewModels.Financial;
using VuexyBase.Application.Application.ViewModels.MuscleGroups;
//using VuexyBase.Application.Migrations;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Enums.Helper;

namespace VuexyBase.Application.Application.Services.Dashboard.Financial
{
    public class FinancialService : IFinancialService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHostingEnvironment _hostingEnvironment;

        public FinancialService(ApplicationDbContext context, IHostingEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }
        public async Task<List<TransferRequestViewModel>> GetTransferRequests()
        {
            var transferRequests = await _context.TransferRequests
                .Where(x => !x.Confirm)
                .Select(tr => new TransferRequestViewModel
            {
                Id = tr.Id,
                ProviderName = tr.Provider.User_Name,
                AppTax = tr.AppTax,
                Total = tr.Total,
                Confirm = tr.Confirm,
                IsApproved = tr.IsApproved,
                CreationDate = tr.CreationDate,
                ImageUrl = tr.ImageUrl,
                RejectReasone = tr.RejectReasone
            }).ToListAsync();

            if (transferRequests == null || !transferRequests.Any())
                return new List<TransferRequestViewModel>();

            return transferRequests;
        }

        public async Task<ListResultViewModel<TransferRequestViewModel>> GetAllFinancial()
        {
            var transferRequest = await _context.TransferRequests
                .Where(c => c.Confirm)
                .Select(x => new TransferRequestViewModel
                {
                    Id = x.Id,
                    ProviderName = x.Provider.User_Name,
                    AppTax = x.AppTax,
                    Total = x.Total,
                    Confirm = x.Confirm,
                    IsApproved = x.IsApproved,
                    CreationDate = x.CreationDate,
                    ImageUrl = x.ImageUrl,
                    RejectReasone = x.RejectReasone
                })
                .ToListAsync();

            var acceptedNumber = transferRequest.Count(c => c.IsApproved);
            var rejectedNumber = transferRequest.Count(c => !c.IsApproved);
            var totalNumber = transferRequest.Count();

            return new ListResultViewModel<TransferRequestViewModel>
            {
                ActiveCount = acceptedNumber,
                InactiveCount = rejectedNumber,
                TotalCount = totalNumber,
                Items = transferRequest
            };
        }

        public async Task AcceptRequest(int id, IFormFile receiptImage)
        {
            var request = await _context.TransferRequests.FirstOrDefaultAsync(u => u.Id == id);
            if (request != null)
            {
                request.Confirm = true;
                request.IsApproved = true;
                if (receiptImage != null)
                {
                    request.ImageUrl = UploadHelper.Upload(receiptImage, (int)FileName.TransferRequest, _hostingEnvironment);
                }
                _context.TransferRequests.Update(request);
                await _context.SaveChangesAsync();
            }
        }

        public async Task RejectRequest(int id, string reason)
        {
            var request = await _context.TransferRequests.FirstOrDefaultAsync(u => u.Id == id);
            if (request != null)
            {
                request.Confirm = true;
                request.IsApproved = false;
                request.RejectReasone = reason;
                _context.TransferRequests.Update(request);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<TransferRequestViewModel>> FilterTransferRequests(int length = 10, string search = "")
        {
            var query = _context.TransferRequests
                .Where(c => !c.Confirm);

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Provider.User_Name.Contains(search));
            }

            // Take only needed items
            var filteredTrabsferRequest = await query
                .Take(length)
                .Select(tr => new TransferRequestViewModel
                {
                    Id = tr.Id,
                    ProviderName = tr.Provider.User_Name,
                    AppTax = tr.AppTax,
                    Total = tr.Total,
                    Confirm = tr.Confirm,
                    IsApproved = tr.IsApproved,
                    CreationDate = tr.CreationDate,
                    ImageUrl = tr.ImageUrl,
                    RejectReasone = tr.RejectReasone
                })
                .ToListAsync();

            return filteredTrabsferRequest;


        }

        public async Task<ListResultViewModel<TransferRequestViewModel>> FilterAllFinancial(int length = 10, string search = "", string status = "")
        {
            var query = _context.TransferRequests
                .Where(c => c.Confirm);

            // Stats (before filtering by search or status)
            var acceptedNumber = await query.CountAsync(c => c.IsApproved);
            var rejectedNumber = await query.CountAsync(c => !c.IsApproved);
            var totalNumber = await query.CountAsync();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Provider.User_Name.Contains(search));
            }

            // Apply status filter
            if (!string.IsNullOrWhiteSpace(status) && bool.TryParse(status, out bool isActiveStatus))
            {
                query = query.Where(c => c.IsApproved == isActiveStatus);
            }

            // Take only needed items
            var filteredTrabsferRequest = await query
                .Take(length)
                .Select(tr => new TransferRequestViewModel
                {
                    Id = tr.Id,
                    ProviderName = tr.Provider.User_Name,
                    AppTax = tr.AppTax,
                    Total = tr.Total,
                    Confirm = tr.Confirm,
                    IsApproved = tr.IsApproved,
                    CreationDate = tr.CreationDate,
                    ImageUrl = tr.ImageUrl,
                    RejectReasone = tr.RejectReasone
                })
                .ToListAsync();

            return new ListResultViewModel<TransferRequestViewModel>
            {
                ActiveCount = acceptedNumber,
                InactiveCount = rejectedNumber,
                TotalCount = totalNumber,
                Items = filteredTrabsferRequest
            };
        }
    }
}
