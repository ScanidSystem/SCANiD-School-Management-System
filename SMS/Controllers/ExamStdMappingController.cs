using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Exams;

namespace SMS.Controllers
{
    public class ExamStdMappingController : BaseController
    {

        private readonly SMSAppDBContext _context;
        public ExamStdMappingController(SMSAppDBContext context)
        {
           this._context = context;
        }

        public IActionResult All()
        {
            var currentYear = GetAcademicYear();
            var standards = _context.Standards.Where(s => s.isactive == true).ToList();
            var exams = _context.Examsmaster
                .Where(e => e.isactive == true && e.academicyear == currentYear)
                .ToList();

            var mappings = _context.ExamStdMapping
                .Where(m => m.academicyear == currentYear)
                .ToList();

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
                        IsSelected = mappings.Any(m => m.examid == exam.id && m.stdid == std.id)
                    });
                }

                model.Add(row);
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Save(List<ExamStdMappingViewModel> model)
        {
          
            var currentYear = GetAcademicYear();

            // remove old mappings
            var oldMappings = _context.ExamStdMapping
                .Where(m => m.academicyear == currentYear)
                .ToList();
            _context.ExamStdMapping.RemoveRange(oldMappings);

            // insert new mappings
            foreach (var row in model)
            {
                foreach (var exam in row.Exams)
                {
                    if (exam.IsSelected)
                    {
                        _context.ExamStdMapping.Add(new ExamStdMapping
                        {
                            examid = exam.ExamId,
                            stdid = row.StdId,
                            academicyear = currentYear
                        });
                    }
                }
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Mapping saved successfully!";
            TempData["SuccessMessage"] = "Mapping saved successfully";
            return RedirectToAction("All");
        }
    }
}
