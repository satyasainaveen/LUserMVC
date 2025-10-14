using LUserMVC.Models;
using LUserMVC.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.Drawing;
using System.Text;

namespace LUserMVC.Controllers
{
    public class LoginUserController : Controller
    {
        private readonly LoginUserRepository _repository;

        public LoginUserController(LoginUserRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("AdminLogin");

            var users = _repository.GetAll();
            return View(users);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LoginUser user)
        {
            if (user.UserName == "admin" && user.Password == "admin123")
            {
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction(nameof(Index));
            }

            if (_repository.Exists(user))
            {
                ModelState.AddModelError("", "User with same details already exists");
                return View(user);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _repository.Add(user);
                    TempData["Message"] = "User added successfully!";
                    return RedirectToAction("Index", "Home");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error: " + ex.Message);
                    return View(user);
                }
            }
             return View(user);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("AdminLogin");

            var user = _repository.GetById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(LoginUser user)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("AdminLogin");

            if (ModelState.IsValid)
            {
                _repository.Update(user);
                return RedirectToAction(nameof(Index));
            }
            return View(user);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("AdminLogin");

            var user = _repository.GetById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("AdminLogin");

            _repository.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminLogin(string username, string password)
        {
            if (username == "admin" && password == "admin123")
            {
                HttpContext.Session.SetString("UserRole", "Admin");
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "Invalid credentials");
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserRole");
            return RedirectToAction("AdminLogin");
        }

        public IActionResult Details(int id)
        {
            var user = _repository.GetById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpGet]
        public IActionResult DownloadExcel()

        {
            try
            {
                OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;


                var users = _repository.GetAll();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Users");

                    worksheet.Cells[1, 1].Value = "UserName";
                    worksheet.Cells[1, 2].Value = "Mobile";
                    worksheet.Cells[1, 3].Value = "Email";
                    worksheet.Cells[1, 4].Value = "Address";
                    worksheet.Cells[1, 5].Value = "Date";

                    using (var range = worksheet.Cells[1, 1, 1, 5])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                    }

                    int row = 2;
                    foreach (var user in users)
                    {
                        worksheet.Cells[row, 1].Value = user.UserName;
                        worksheet.Cells[row, 2].Value = user.Mobile;
                        worksheet.Cells[row, 3].Value = user.Email;
                        worksheet.Cells[row, 4].Value = user.Address;
                        worksheet.Cells[row, 5].Value = user.Date.ToString("yyyy-MM-dd");
                        row++;
                    }

                    worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                    var stream = new System.IO.MemoryStream(package.GetAsByteArray());
                    string fileName = "UserData.xlsx";
                    string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                    return File(stream.ToArray(), contentType, fileName);
                }
            }
            catch (Exception ex)
            {
                // Optionally, log error to file or TempData
                TempData["ExportError"] = ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
