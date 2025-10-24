using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VuexyBase.Dashboard.ViewModelTest;

namespace VuexyBase.Dashboard.Controllers
{
    public class AdvertismentController : Controller
    {
        // GET: AdvertismentController
        public ActionResult Index(
            string? cardType,
            string? search,
            string? status,
            string? visibility,
            DateTime? from,
            DateTime? to,
            int? pageSize,
            int? page)
        {
            var data = ViewModelTest.ViewModelTest.GetViewModels().AsQueryable();

            // Search by name or details (case-insensitive)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                data = data.Where(a =>
                    (!string.IsNullOrEmpty(a.Name) && a.Name.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(a.Details) && a.Details.Contains(s, StringComparison.OrdinalIgnoreCase))
                );
            }

            // Status: active | inactive
            if (!string.IsNullOrEmpty(status))
            {
                if (string.Equals(status, "active", StringComparison.OrdinalIgnoreCase))
                {
                    data = data.Where(a => a.IsActive);
                }
                else if (string.Equals(status, "inactive", StringComparison.OrdinalIgnoreCase))
                {
                    data = data.Where(a => !a.IsActive);
                }
            }

            // Visibility: visible | hidden
            if (!string.IsNullOrEmpty(visibility))
            {
                if (string.Equals(visibility, "visible", StringComparison.OrdinalIgnoreCase))
                {
                    data = data.Where(a => !a.IsHidden);
                }
                else if (string.Equals(visibility, "hidden", StringComparison.OrdinalIgnoreCase))
                {
                    data = data.Where(a => a.IsHidden);
                }
            }

            // Date range filters (PublishDate)
            if (from.HasValue)
            {
                data = data.Where(a => a.PublishDate >= from.Value);
            }

            if (to.HasValue)
            {
                data = data.Where(a => a.PublishDate <= to.Value);
            }

            data = data.OrderByDescending(a => a.PublishDate);

            // Pagination
            var size = pageSize.GetValueOrDefault(10);
            if (size <= 0) size = 10;
            var currentPage = page.GetValueOrDefault(1);
            if (currentPage <= 0) currentPage = 1;

            var totalCount = data.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)size);
            if (totalPages == 0) totalPages = 1;
            if (currentPage > totalPages) currentPage = totalPages;

            var paged = data.OrderBy(a => a.Id).Skip((currentPage - 1) * size).Take(size).ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.TotalPages = totalPages;

            return View(paged);
        }

        // GET: AdvertismentController/Details/5
        public ActionResult Details(int id)
        {
            var data = ViewModelTest.ViewModelTest.GetViewModels();
            var advertisement = data.FirstOrDefault(a => a.Id == id);
            
            if (advertisement == null)
            {
                return NotFound();
            }
            
            return View(advertisement);
        }

        // GET: AdvertismentController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdvertismentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        // Action to return the modal partial view
        public ActionResult EditModal(int id)
        {
            // Get your advertisement by id
            var advertisement = VuexyBase.Dashboard.ViewModelTest.ViewModelTest
                .GetViewModels().FirstOrDefault(x=> x.Id==id); 
            if (advertisement == null)
                return NotFound();
            return PartialView("_EditAdvertisementModal", advertisement);
        }

        [HttpPost]
        public ActionResult Edit(VuexyBase.Dashboard.ViewModelTest.ViewModelTest model)
        {
            try
            {
                // Your existing edit logic here
                // Save changes to database
                var advertisement = VuexyBase.Dashboard.ViewModelTest.ViewModelTest
                .GetViewModels().FirstOrDefault(x => x.Id == model.Id);
                if (advertisement == null)
                    return NotFound();
                #region ManualMapping 

                advertisement.Name = model.Name;
                advertisement.IsActive = model.IsActive;
                advertisement.status = model.status;
                advertisement.City = model.City;
                advertisement.Country = model.Country;
                advertisement.Region = model.Region;
                advertisement.Details = model.Details;
                advertisement.PublishDate = model.PublishDate;
                advertisement.IsHidden = model.IsHidden;

                #endregion
                return Json(new { success = true, message = "Advertisement updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        //// GET: AdvertismentController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    var data = ViewModelTest.ViewModelTest.GetViewModels();
        //    var advertisement = data.FirstOrDefault(a => a.Id == id);
            
        //    if (advertisement == null)
        //    {
        //        return NotFound();
        //    }
            
        //    return View(advertisement);
        //}

        public ActionResult DeleteModal(int id)
        {
            var advertisement = ViewModelTest.ViewModelTest
                .GetViewModels().FirstOrDefault(x => x.Id == id);
            if (advertisement == null)
            {
                return NotFound();
            }
            return PartialView("_DeleteModalSimple", advertisement);
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var advertisement = VuexyBase.Dashboard.ViewModelTest.ViewModelTest
                .GetViewModels().FirstOrDefault(x => x.Id == id);
                if (advertisement == null)
                    return NotFound();
                VuexyBase.Dashboard.ViewModelTest.ViewModelTest
                .GetViewModels().Remove(advertisement);
                // Delete the advertisement from database

                return Json(new { success = true, message = "Advertisement deleted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // GET: AdvertismentController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    var data = ViewModelTest.ViewModelTest.GetViewModels();
        //    var advertisement = data.FirstOrDefault(a => a.Id == id);
            
        //    if (advertisement == null)
        //    {
        //        return NotFound();
        //    }
            
        //    return View(advertisement);
        //}

        // POST: AdvertismentController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        // In a real application, you would delete from database here
        //        // For now, we'll just redirect back to index
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        // AJAX Delete endpoint
        [HttpPost]
        public JsonResult DeleteAdvertisement(int id)
        {
            try
            {
                // In a real application, you would delete from database here
                // For now, we'll just return success
                return Json(new { success = true, message = "Advertisement deleted successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error deleting advertisement: " + ex.Message });
            }
        }
    }
}
