using JobPortal.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JobPortal.Utilities
{
    public class CommonUtilities
    {
        public static IEnumerable<SelectListItem>GetVendorList(ApplicationDbContext context)
        {
            return context.Vendor
                .Select(v=> new SelectListItem
                {
                    Value =v.VendorId.ToString(),
                    Text = v.VendorName
                })
                .ToList();
        }
        public static IEnumerable<SelectListItem> GetCategoryList(ApplicationDbContext context)
        {
            return context.Category
                .Select(v => new SelectListItem
                {
                    Value = v.CategoryId.ToString(),
                    Text = v.CategoryName
                })
                .ToList();
        }

    }
}
