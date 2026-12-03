
using Banking.Application;
using Banking.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Banking.Mvc.Web.UI.Controllers
{
    public class BranchController : Controller
    {
        private readonly BranchService _branchService;

        public BranchController(BranchService branchService)
        {
            _branchService = branchService;
        }

        public IActionResult Index()
        {
            var branches = _branchService.GetAllBranches();
            return View(branches);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Branch branch)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                ViewBag.Errors = string.Join(", ", errors);
                return View(branch);
            }

            _branchService.AddBranch(branch);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Branch branch = _branchService.GetBranchById(id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Branch branch)
        {
            if (!ModelState.IsValid)
                return View(branch);

            _branchService.UpdateBranch(branch);
            return RedirectToAction("Index");
        }

        // GET: Branch/Delete/3
        [HttpGet]
        public IActionResult Delete(int id)
        {
            Branch branch = _branchService.GetBranchById(id);

            if (branch == null)
                return NotFound();

            return View(branch);
        }

        // POST: Branch/Delete/3
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _branchService.DeleteBranch(id);
            return RedirectToAction("Index");
        }
    }
}
