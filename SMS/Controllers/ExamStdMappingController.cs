using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.ViewModels.Exams;
<<<<<<< HEAD
using System.Collections.Generic;
using System.Linq;
=======
using System.Threading.Tasks;
>>>>>>> 54f603a8ba0f036f147877ed838b31cdefe783f8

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
            var exams = _context.Examsmaster.Where(e => e.isactive == true && e.academicyear == currentYear).ToList();

            var mappings = _context.ExamStdMapping.Where(m => m.academicyear == currentYear) .ToList();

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
                        IsSelected = mappings.Any(m => m.ExamId == exam.id && m.StanderdId == std.id)
                    });
                }

                model.Add(row);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Save(List<ExamStdMappingViewModel> model)
        
        {
          
           var currentYear = GetAcademicYear();

            //remove old mappings
            var oldMappings = _context.ExamStdMapping
               .Where(m => m.academicyear == currentYear)
               .ToList();
            _context.ExamStdMapping.RemoveRange(oldMappings);
            //deactivate old mappings instead of deleting



            // insert new mappings
            foreach (var row in model)
            {
                foreach (var exam in row.Exams)
                {
                    if (exam.IsSelected)
                    {
                    _context.ExamStdMapping.Add(new ExamStdMapping
                    {
                        isactive = exam.IsSelected,
                        ExamId = exam.ExamId,
                        StanderdId = row.StdId,
                        academicyear = currentYear,
                        createdby = GetUsername(),
                        createdon = DateTime.Now
                    });
                    }
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Mapping saved successfully";
            return RedirectToAction("All");
        }
    }
}
