using VuexyBase.Domain.Entities.Cities;

namespace VuexyBase.Dashboard.ViewModelTest
{
    public class ViewModelTest
    {
        // This is a placeholder class for ViewModel tests.
        public int Id { get; set; }
        public string Name { get; set; }
        public string Details { get; set; }
        public List<string> Images { get; set; }
        public DateTime PublishDate { get; set; }
        
        public string Country { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public bool status { get; set; }
        public bool IsActive { get; set; }
        public bool IsHidden { get; set; }
        static List<ViewModelTest> views = new List<ViewModelTest>();

        static ViewModelTest()
        {
            views.Add(new ViewModelTest()
            {
                Id = 1,
                Name = "Advertisement One",
                Details = "This is the first advertisement.",
                Images = new List<string> { "~/assets/img/backgrounds/1.jpg", "~/assets/img/backgrounds/2.jpg" ,
                 "~/assets/img/backgrounds/3.jpg", "~/assets/img/backgrounds/4.jpg" },
                PublishDate = DateTime.Now.AddDays(-10),
                Country = "USA",
                City = "New York",
                Region = "NY",
                status = true,
                IsActive = true,
                IsHidden = false
            });
            views.Add(new ViewModelTest()
            {
                Id = 2,
                Name = "Advertisement Two",
                Details = "This is the second advertisement.",
                Images = new List<string> { "~/assets/img/backgrounds/3.jpg", "~/assets/img/backgrounds/4.jpg" },
                PublishDate = DateTime.Now.AddDays(-5),
                Country = "Canada",
                City = "Toronto",
                Region = "ON",
                status = false,
                IsActive = false,
                IsHidden = true
            });
            views.Add(new ViewModelTest()
            {
                Id = 3,
                Name = "Advertisement Three",
                Details = "This is the third advertisement.",
                Images = new List<string> { "~/assets/img/backgrounds/5.jpg", "~/assets/img/backgrounds/6.jpg" },
                PublishDate = DateTime.Now.AddDays(-1),
                Country = "UK",
                City = "London",
                Region = "LDN",
                status = true,
                IsActive = true,
                IsHidden = false
            });
            views.Add(new ViewModelTest()
            {
                Id = 4,
                Name = "Advertisement Four",
                Details = "This is the fourth advertisement.This is the fourth advertisement.This is the fourth advertisement.This is the fourth advertisement.This is the fourth advertisement.This is the fourth advertisement.This is the fourth advertisement.",
                Images = new List<string> { "~/assets/img/backgrounds/7.jpg", "~/assets/img/backgrounds/1.jpg", "~/assets/img/backgrounds/2.jpg" },
                PublishDate = DateTime.Now,
                Country = "Australia",
                City = "Sydney",
                Region = "NSW",
                status = false,
                IsActive = false,
                IsHidden = true
            });
        }

        public static List<ViewModelTest> GetViewModels()
        {
            
            return views;

        }
    }
}
