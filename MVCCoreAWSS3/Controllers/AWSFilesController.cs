using Microsoft.AspNetCore.Mvc;
using MVCCoreAWSS3.Services;

namespace MVCCoreAWSS3.Controllers
{
    public class AWSFilesController : Controller
    {
        private ServiceStorageS3 service;

        public AWSFilesController(ServiceStorageS3 service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            List<string> files = await service.GetFilesAsync();
            ViewData["code"] = TempData["code"];
            return View(files);
        }

        public async Task<IActionResult> Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            int code;
            using (Stream stream = file.OpenReadStream())
            {
                code = await service.UploadFileAsync(file.FileName, stream);
            }
            TempData["code"] = "Code: " + code;
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string name)
        {
            await service.DeleteFileAsync(name);
            return RedirectToAction("Index");
        }
    }
}
