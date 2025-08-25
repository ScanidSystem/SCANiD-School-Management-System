using AutoMapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.IdCards;
using SMS.Models.Database.Masters;
using SMS.Models.SearchModels;
using SMS.Models.ViewModels;
using SMS.Models.ViewModels.Helpers;
using SMS.Models.ViewModels.IdCards;
using SMS.Models.ViewModels.Masters;
using SMS.Models.ViewModels.Student;

namespace SMS.Controllers
{
    public class IdCardSettingsController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public IdCardSettingsController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

        public IActionResult All()
        {
            if (TempData["SuccessMessage"] != null)
            {
                ViewBag.SuccessMessage = TempData["SuccessMessage"].ToString();
            }

            ViewBag.Standards = getStandards();
            ViewBag.Orientations = getOrientations();
            return View();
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

            var searchModel = new IdCardSettingsSearchModel
            {
                std = (!string.IsNullOrEmpty(Request.Form["std"])) ? Convert.ToString(Request.Form["std"]).Trim() : string.Empty,
                orientation = (!string.IsNullOrEmpty(Request.Form["orientation"])) ? Convert.ToString(Request.Form["orientation"]).Trim() : string.Empty,
            };
            var entities = GetSettings(searchModel);

            //Sorting  
            if ((!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortColumnDirection)))
            {
                var sortValue = typeof(IdCardSettingViewModel).GetProperty(sortColumn.ToUpper(), System.Reflection.BindingFlags.IgnoreCase | System.Reflection.BindingFlags.Instance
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

        private List<IdCardSettingViewModel> GetSettings(IdCardSettingsSearchModel searchModel)
        {
            var _context = GetContext();
            if (searchModel != null && (!string.IsNullOrEmpty(searchModel.std) || !string.IsNullOrEmpty(searchModel.orientation)))
            {
                return _mapper.Map<List<IdCardSettingViewModel>>(_context.IdCardSettings.Where(x => x.isactive == true
                                                                && (!string.IsNullOrWhiteSpace(searchModel.std) ? x.std == searchModel.std : x.std == x.std)
                                                                && (!string.IsNullOrWhiteSpace(searchModel.orientation) ? x.orientation == searchModel.orientation : x.orientation == x.orientation)
                                                                ).OrderBy(o => o.std).ToList());
            }
            else
            {
                return _mapper.Map<List<IdCardSettingViewModel>>(_context.IdCardSettings.Where(m => m.isactive == true).OrderBy(o => o.std).ToList());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new IdCardSettingViewModel { stds = getStandards(), orientations = getOrientations(), fonts = getFonts(), fontsizes = getFontSizes() });
        }

        private string AddImage(IFormFile StudentImage)
        {
            var studentimage = Guid.NewGuid().ToString();
            var FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot" + _configuration["SchoolDocs"].ToString() + GetSchoolName() + "\\");
            studentimage = studentimage + System.IO.Path.GetExtension(StudentImage.FileName);
            var storepath = Path.Combine(FolderPath, studentimage);
            using (Stream fileStream = new FileStream(storepath, FileMode.Create, FileAccess.Write))
            {
                StudentImage.CopyTo(fileStream);
            }
            return studentimage;
        }


        [HttpPost]
        public IActionResult Create(IdCardSettingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.IdCardSettings.Where(s => s.isactive == true && s.std.ToLower() == model.std.ToLower()).FirstOrDefault() != null)
                {
                    model.stds = getStandards();
                    model.orientations = getOrientations();
                    model.fonts = getFonts();
                    model.fontsizes = getFontSizes();
                    ViewBag.ErrorMessage = "Id Card Settings entry for same Standard already exists";
                    return View(model);
                }

                string idcardbackground = string.Empty;
                if (model.IDCardBackgroundImage != null && model.IDCardBackgroundImage.Length > 0)
                {
                    idcardbackground = AddImage(model.IDCardBackgroundImage);
                    model.backgroundimage = (!string.IsNullOrEmpty(idcardbackground)) ? idcardbackground : string.Empty;
                }

                model.isactive = true;
                model.createdon = DateTime.Now;
                model.lastupdatedon = DateTime.Now;
                model.createdby = GetUsername();
                model.lastupdateby = GetUsername();
                _context.IdCardSettings.Add(_mapper.Map<IdCardSettingModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "New Id Card Setting entry created successfully";
                return RedirectToAction("all");
            }
            model.stds = getStandards();
            model.orientations = getOrientations();
            model.fonts = getFonts();
            model.fontsizes = getFontSizes();
            return View(model);
        }

        [HttpGet]
        [Route("idcardsettings/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var _context = GetContext();
            var model = _mapper.Map<IdCardSettingViewModel>(_context.IdCardSettings.Where(s => s.id == id).FirstOrDefault());
            if (model != null)
            {
                model.stds = getStandards();
                model.orientations = getOrientations();
                model.fonts = getFonts();
                model.fontsizes = getFontSizes();
                if (!string.IsNullOrEmpty(model.backgroundimage))
                    model.webcardbackgroundpath = _configuration.GetSection("SchoolDocsWebPath").Value + GetSchoolName() + "//" + model.backgroundimage;
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(IdCardSettingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var _context = GetContext();
                if (_context.IdCardSettings.Where(s => s.isactive == true && s.id != model.id && s.std.ToLower() == model.std.ToLower()).FirstOrDefault() != null)
                {
                    ViewBag.ErrorMessage = "Id Card Setting entry with same Standard already exists";
                    model.stds = getStandards();
                    model.orientations = getOrientations();
                    model.fonts = getFonts();
                    model.fontsizes = getFontSizes();
                    return View(model);
                }

                string logo = string.Empty;
                if (model.IDCardBackgroundImage != null && model.IDCardBackgroundImage.Length > 0)
                {
                    logo = AddImage(model.IDCardBackgroundImage);
                    model.backgroundimage = (!string.IsNullOrEmpty(logo)) ? logo : string.Empty;
                }
                else
                {
                    model.backgroundimage = model.backgroundimage;
                }

                model.lastupdatedon = DateTime.Now;
                model.lastupdateby = GetUsername();
                _context.IdCardSettings.Update(_mapper.Map<IdCardSettingModel>(model));
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Id Card Setting record updated successfully";
                return RedirectToAction("all");
            }
            model.stds = getStandards();
            model.orientations = getOrientations();
            model.fonts = getFonts();
            model.fontsizes = getFontSizes();
            return View(model);
        }

        private List<ValuePairModel> getStandards()
        {
            var _context = GetContext();
            return _context.Standards.Where(s => s.isactive == true).Select(s => new ValuePairModel
            {
                Name = s.std,
                Value = s.std,
            }).OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> getOrientations()
        {
            return new List<ValuePairModel>()
            {
                new ValuePairModel { Name = "Horizontal", Value = "Horizontal" },
                new ValuePairModel { Name = "Vertical", Value = "Vertical" },
            }.OrderBy(a => a.Name).ToList();
        }

        private List<ValuePairModel> getFontSizes()
        {
            return new List<ValuePairModel>
            {
                new ValuePairModel { Name = "5", Value = "5" },
                new ValuePairModel { Name = "6", Value = "6" },
                new ValuePairModel { Name = "7", Value = "7" },
                new ValuePairModel { Name = "8", Value = "8" },
                new ValuePairModel { Name = "9", Value = "9" },
                new ValuePairModel { Name = "10", Value = "10" },
            };
        }

        private List<ValuePairModel> getFonts()
        {
            return new List<ValuePairModel>()
            {
                new ValuePairModel { Name = "Arial", Value = "Arial" },
                new ValuePairModel { Name = "Arial Italic", Value = "Arial Italic" },
                  new ValuePairModel { Name = "Calibri", Value = "Calibri" },
                new ValuePairModel { Name = "Cambria", Value = "Cambria" },
                  new ValuePairModel { Name = "Candara", Value = "Candara" },
                new ValuePairModel { Name = "Comic Sans MS", Value = "Comic Sans MS" },
                  new ValuePairModel { Name = "Consolas", Value = "Consolas" },
                new ValuePairModel { Name = "Constantia", Value = "Constantia" },
                  new ValuePairModel { Name = "Corbel", Value = "Corbel" },
                new ValuePairModel { Name = "Courier New", Value = "Courier New" },
                  new ValuePairModel { Name = "Ebrima", Value = "Ebrima" },
                new ValuePairModel { Name = "Gabriola", Value = "Gabriola" },
                  new ValuePairModel { Name = "Georgia", Value = "Georgia" },
                new ValuePairModel { Name = "Impact", Value = "Impact" },
                 new ValuePairModel { Name = "Javanese Text", Value = "Javanese Text" },
                new ValuePairModel { Name = "Leelawadee UI", Value = "Leelawadee UI" },
                  new ValuePairModel { Name = "Lucida Console", Value = "Lucida Console" },
                new ValuePairModel { Name = "Marlett", Value = "Marlett" },
                  new ValuePairModel { Name = "Microsoft Sans Serif", Value = "Microsoft Sans Serif" },
                new ValuePairModel { Name = "Myanmar Text", Value = "Myanmar Text" },
                  new ValuePairModel { Name = "Palatino Linotype", Value = "Palatino Linotype" },
                new ValuePairModel { Name = "Segoe Print", Value = "Segoe Print" },
                  new ValuePairModel { Name = "Segoe UI", Value = "Segoe UI" },
                new ValuePairModel { Name = "Sitka Small", Value = "Sitka Small" },
                  new ValuePairModel { Name = "Tahoma", Value = "Tahoma" },
                new ValuePairModel { Name = "Trebuchet MS", Value = "Trebuchet MS" },
                  new ValuePairModel { Name = "Verdana", Value = "Verdana" },
                new ValuePairModel { Name = "Wingdings", Value = "Wingdings" },
            }.OrderBy(a => a.Name).ToList();
        }
    }
}
