using Microsoft.EntityFrameworkCore;
using VuexyBase.Application.Application.Contracts.Application.API.Shared;
using VuexyBase.Application.Application.DTOs.SharedDto;
using VuexyBase.Application.Application.DTOs.TrainingPackages;
using VuexyBase.Application.Common.Results;
using VuexyBase.Application.Persistence;

namespace VuexyBase.Application.Application.Services.API.Shared
{
    public class SharedService : ISharedService
    {
        private readonly ApplicationDbContext _context;

        public SharedService(ApplicationDbContext context)
        {
            _context = context;
        }

        

       
        //public async Task<string> UploadFileUsingApi(uploadImageDto model)
        //{

        //    var apiUrl = $"{AppRoutes.DashboardUrl}{ApiRoutes.GeneralApi.UploadImage}";

        //    try
        //    {
        //        using (var httpClient = new HttpClient())
        //        {
        //            var formData = new MultipartFormDataContent();

        //            // Use the stream without explicitly disposing it
        //            var fileContent = new StreamContent(model.Image.OpenReadStream());
        //            fileContent.Headers.ContentType = new MediaTypeHeaderValue("multipart/form-data");
        //            formData.Add(fileContent, "image", model.Image.FileName);

        //            formData.Add(new StringContent(model.FileName.ToString()), "fileName");

        //            var response = await httpClient.PostAsync($"{apiUrl}", formData);

        //            string jsonString = await response.Content.ReadAsStringAsync();

        //            var responseObject = JsonConvert.DeserializeAnonymousType(jsonString, new { result = "" });
        //            return responseObject.result;

        //        }
        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //}

    }
}
