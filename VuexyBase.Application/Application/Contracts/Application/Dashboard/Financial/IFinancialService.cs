using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Common.Results;
using VuexyBase.Application.Application.ViewModels.Financial;

namespace VuexyBase.Application.Application.Contracts.Application.Dashboard.Financial
{
    public interface IFinancialService
    {
        Task<List<TransferRequestViewModel>> GetTransferRequests();
        Task<List<TransferRequestViewModel>> FilterTransferRequests(int length = 10, string search = "");
        Task<ListResultViewModel<TransferRequestViewModel>> GetAllFinancial();
        Task<ListResultViewModel<TransferRequestViewModel>> FilterAllFinancial(int length = 10, string search = "", string status = "");
        Task RejectRequest(int id, string reason);
        Task AcceptRequest(int id, IFormFile receiptImage);
    }
}
