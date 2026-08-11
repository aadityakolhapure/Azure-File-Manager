using AzureFileManager.Models;
using AzureFileManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AzureFileManager.Controllers
{
    public class BlobController : Controller
    {
        private readonly IBlobStorageService _services;

        public BlobController(IBlobStorageService services)
        {
            _services = services;
        }
        public async Task<IActionResult> Index()
        {
            var containers = await _services.GetContainersAsync();
            return View(containers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ContainerModel model)
        {
            try
            {
                await _services.CreateContainerAsync(model.ContainerName);

                TempData["Success"] = "Container created successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _services.DeleteContainerAsync(id);

            TempData["Success"] = "Container Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Upload()
        {
            ViewBag.Containers = await _services.GetContainersAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(UploadFileModel model)
        {
            if (model.File == null)
            {
                return Content("File is null");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Containers = await _services.GetContainersAsync();
                return View(model);
            }

            await _services.UploadFileAsync(model.ContainerName, model.File);

            TempData["Success"] = "Uploaded Successfully";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> File(string id)
        {
            try
            {
                var files = await _services.GetBlobFile(id);

                ViewBag.Container = id;

                return View(files);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> DeleteFile(string containerName, string fileName)
        {
            await _services.DeleteFileAsync(containerName, fileName);

            TempData["Success"] = "File deleted successfully.";

            return RedirectToAction("File", new { id = containerName });
        }
    }
}

