using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using SMS.Helpers;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class ExamStdMappingController : BaseController
    {
        public IActionResult All()
        {
            var _context = GetContext();

            var standards = _context.Standards.Where(s => s.isactive == true).ToList();

            var exams = _context.Examsmaster.Where(e => e.isactive == true && e.academicyear == GetAcademicYear()).ToList();

            var model = new List<ExamStdMappingViewModel>();
            foreach (var std in standards)
            {
                var row = new ExamStdMappingViewModel
                {
                    StdId = std.id,
                    StdName = std.std
                };

                foreach (var exam in exams)
                {
                    row.Exams.Add(new ExamCheckBoxViewModel
                    {
                        ExamId = exam.id,
                        ExamName = exam.examname,
                        // Check if mapping exists
                        IsSelected = exam.std == std.id
                    });
                }

                model.Add(row);
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Save(List<ExamStdMappingViewModel> model)
        {
            var _context = GetContext();

            foreach (var row in model)
            {
                foreach (var exam in row.Exams)
                {
                    var examRecord = _context.Examsmaster.FirstOrDefault(e => e.id == exam.ExamId);
                    if (examRecord != null)
                    {
                        // Update std mapping based on checkbox
                        examRecord.std = exam.IsSelected ? row.StdId : (int?)null;
                        _context.Examsmaster.Update(examRecord);
                    }
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Mapping saved successfully!";
            return RedirectToAction("All");
        }
    }
}
