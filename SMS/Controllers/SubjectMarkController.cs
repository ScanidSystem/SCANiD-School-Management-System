using AutoMapper;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Exams;
using SMS.Models.Database.Masters;
using SMS.Models.Infrastucture;
using SMS.Models.Lookups;
using SMS.Models.ViewModels.Exams;
using SMS.Models.ViewModels.Helpers;

namespace SMS.Controllers
{
    public class SubjectMarkController : BaseController
    {
        private readonly SMSAppDBContext _context;
        readonly IMapper _mapper;

        public SubjectMarkController(IConfiguration configuration, IMapper mapper,SMSAppDBContext context)
        {
            this._context=context;
            _mapper = mapper;
        }


        public IActionResult Details()
        {
            ViewBag.Standards = GetStandards();
            ViewBag.Exams = GetExams();
            ViewBag.Subjects = GetSubjects();
            return View();
        }

        private List<ValuePairModel> GetStandards()
        {
            return _context.Standards.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

            private List<ValuePairModel> GetExams()
            {
                var records = _context.Exams.Where(s => s.isactive == true);
                if (records.Any())
                {
                    var list = new List<ValuePairModel>();
                    var standards = GetStandards();
                    foreach (var record in records)
                    {
                        var standard = standards.Where(s => s.Value == record.std.ToString()).FirstOrDefault();
                        list.Add(new ValuePairModel { Name = record.examname + " - " + standard.Name, Value = record.id.ToString() });
                    }
                    return list;
                }
                return new List<ValuePairModel>();
            }

        public IActionResult Read(string draw, string start, int length)
        {
            // Sort Column Name  
            var sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
            // Sort Column Direction ( asc ,desc)  
            var sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
            // Search Value from (Search box)  
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int skip = start != null ? Convert.ToInt32(start) : 0;
            int recordsTotal = 0;

            var standard = (!string.IsNullOrEmpty(Request.Form["standard"])) ? Convert.ToString(Request.Form["standard"]).Trim() : string.Empty;
            var exam = (!string.IsNullOrEmpty(Request.Form["exam"])) ? Convert.ToString(Request.Form["exam"]).Trim() : string.Empty;
            var entities = GetSubjectMarks(standard, exam);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(ExamViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
                    | System.Reflection.BindingFlags.Public);
                if (sortValue != null)
                {
                    if (sortColumnDirection == "asc")
                        entities = entities.OrderBy(c => sortValue.GetValue(c, null)).ToList();
                    else
                        entities = entities.OrderByDescending(c => sortValue.GetValue(c, null)).ToList();
                }
            }

            //total number of rows count 
            recordsTotal = entities.Count();
            //Paging   
            var data = entities.Skip(skip).Take(length).ToList();

            //Returning Json Data  
            return Json(new { draw = draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data });
        }

        public JsonResult ValidateExam(int exam, int standard)
        {
           
            var entry = _context.Exams.Where(e => e.id == exam && e.std == standard).FirstOrDefault();
            if (entry != null)
                return Json(new JsonResultModel { status = ResponseMessages.success });
            else
                return Json(new JsonResultModel { status = ResponseMessages.nodata });
        }

        public IActionResult AddSubject(SubjectMarksViewModel marksmodel)
        {
           
            if (marksmodel.id > 0)
            {
                var existinEntry = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.examname == marksmodel.examname
                                    && s.std == marksmodel.std && s.subject == marksmodel.subject
                                    && s.id != marksmodel.id)
                                    .FirstOrDefault();
                if (existinEntry != null)
                    return Json(new JsonResultModel { status = ResponseMessages.duplicate });

                var model = _context.SubjectMarks.Where(a => a.id == marksmodel.id).FirstOrDefault();
                if (model != null)
                {
                    model.lastupdatedby = GetUsername();
                    model.lastupdatedon = DateTime.Now;
                    model.srno = marksmodel.srno;
                    model.subject = marksmodel.subject;
                    model.minmarks = marksmodel.minmarks;
                    model.maxmarks = marksmodel.maxmarks;
                    model.grade = marksmodel.grade;
                    model.scholastic_academic = marksmodel.scholastic_academic;
                    model.scholastic_nonacademic = marksmodel.scholastic_nonacademic;
                    _context.SubjectMarks.Update(model);
                    _context.SaveChanges();
                }
            }
            else
            {
                var existinEntry = _context.SubjectMarks.Where(s => s.isactive == true && s.academicyear == GetAcademicYear()
                                    && s.examname == marksmodel.examname
                                    && s.std == marksmodel.std && s.subject == marksmodel.subject)
                                    .FirstOrDefault();
                if (existinEntry != null)
                    return Json(new JsonResultModel { status = ResponseMessages.duplicate });

                marksmodel.isactive = true;
                marksmodel.createdby = GetUsername();
                marksmodel.createdon = DateTime.Now;
                marksmodel.lastupdatedby = GetUsername();
                marksmodel.lastupdatedon = DateTime.Now;
                marksmodel.check = 1;
                marksmodel.academicyear = GetAcademicYear();
                _context.SubjectMarks.Add(_mapper.Map<SubjectMarksModel>(marksmodel));
                _context.SaveChanges();
            }
            return Json(new JsonResultModel { status = ResponseMessages.success });
        }

        private List<SubjectMarksViewModel> GetSubjectMarks(string standard, string exam)
        {
           
            if (!string.IsNullOrEmpty(standard) && !string.IsNullOrEmpty(exam))
            {
                var records = _mapper.Map<List<SubjectMarksViewModel>>(_context.SubjectMarks.Where(x =>
                                                    x.isactive == true && x.academicyear == GetAcademicYear()
                                                    && (!string.IsNullOrEmpty(standard) ? x.std.ToString() == standard : x.std == x.std)
                                                    && (!string.IsNullOrEmpty(exam) ? x.examname.ToString() == exam : x.examname == x.examname)
                                                    ).OrderBy(o => o.examname).ToList());
                if (records.Any())
                {
                    var subjects = GetSubjects();
                    if (subjects.Any())
                    {
                        foreach (var record in records)
                        {
                            var subject = subjects.Where(s => s.Value == record.subject.ToString()).FirstOrDefault();
                            if (subject != null)
                                record.subjectname = subject.Name;
                        }
                    }
                }
                return records;
            }
            else
            {
               //return _context.SubjectMarks.Select(x => new SubjectMarksViewModel()
               //{
               //    id=x.id,
               //    //examname=x.examname,
               //    subject=x.subject,
               //    srno=x.srno,
               //    std=x.std,
               //    minmarks=x.minmarks,
               //    maxmarks=x.maxmarks,
               //    academicyear=x.academicyear,
               //    grade=x.grade
               //    //subjectname=x.subjectname,

               //}).Where(q=>q.isactive==true).ToList();
               //var query= _mapper.Map<List<SubjectMarksViewModel>>(_context.SubjectMarks.ToList());
                return new List<SubjectMarksViewModel>();
            }
        }

        public List<ValuePairModel> GetSubjects()
        {
           
            return _context.Subjects.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.subject,
                Value = s.id.ToString(),
            }).OrderBy(a => a.Name).ToList();
        }

        public IActionResult GetSubjectMarks(int subjectmarks)
        {
           
            var model = _context.SubjectMarks.Where(a => a.id == subjectmarks && a.isactive == true).FirstOrDefault();
            if (model == null) model = new SubjectMarksModel();
            return Json(model);
        }
    }
}
