using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Financial;
using VuexyBase.Application.Application.Services.Dashboard.Financial;
using VuexyBase.Domain.Entities.Finanical;

namespace VuexyBase.Dashboard.Controllers
{
    public class FinancialController : Controller
    {
        private readonly IFinancialService _financialService;
        private readonly IStringLocalizer Localization;

        public FinancialController(IFinancialService financialService, IStringLocalizer localization)
        {
            _financialService = financialService;
            Localization = localization;
        }

        public async Task<IActionResult> Index()
        {
            var transferRequests = await _financialService.GetTransferRequests();
            return View(transferRequests);
        }

        [HttpGet]
        public async Task<IActionResult> GetTransferRequestsTablePartial()
        {
            var transferRequests = await _financialService.GetTransferRequests();
            return PartialView("_TransferRequestsTablePartial", transferRequests);
        }

        [HttpGet]
        public async Task<IActionResult> FilterTransferRequest(int length = 10, string search = "")
        {
            var transferRequest = await _financialService.FilterTransferRequests(length, search);

            ViewData["SelectedLength"] = length;
            ViewData["SearchText"] = search;

            ViewData["FilterActionUrl"] = Url.Action("FilterTransferRequest", "Financial");
            ViewData["ShowStatusFilter"] = true;

            return PartialView("_TransferRequestsTablePartial", transferRequest);

        }

        public async Task<IActionResult> GetAllFinancial()
        {
            var transferRequests = await _financialService.GetAllFinancial();
            return View(transferRequests);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFinancialTablePartial()
        {
            var transferRequests = await _financialService.GetAllFinancial();
            return PartialView("_AllFinancialTablePartial", transferRequests);
        }

        [HttpGet]
        public async Task<IActionResult> FilterAllFinancial(int length, string search, string status)
        {
            var transferRequest = await _financialService.FilterAllFinancial(length, search, status);

            ViewData["SelectedLength"] = length;
            ViewData["SearchText"] = search;
            ViewData["SelectedStatus"] = status;

            ViewData["FilterActionUrl"] = Url.Action("FilterAllFinancial", "Financial");
            ViewData["ShowStatusFilter"] = true;

            return PartialView("_AllFinancialTablePartial", transferRequest);

        }

        [HttpPost]
        public async Task<IActionResult> RejectRequest(int id, string reason)
        {
            await _financialService.RejectRequest(id, reason);
            return Ok(new { message = "تم الرفض بنجاح" });
        }

        [HttpPost]
        public async Task<IActionResult> AcceptRequest(int id, IFormFile receiptImage)
        {
            await _financialService.AcceptRequest(id, receiptImage);
            return Ok(new { message = "تم القبول بنجاح" });
        }
    }
}
