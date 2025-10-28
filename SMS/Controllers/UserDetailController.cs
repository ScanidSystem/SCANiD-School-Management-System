using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SMS.EF;
using SMS.Models.Database.Users;
using SMS.Models.ViewModels.Users;

namespace SMS.Controllers
{
    public class UserDetailController : Controller
    {
        private readonly SMSAppDBContext _context;
        private readonly IMapper _mapper;

        public UserDetailController(SMSAppDBContext context, IMapper mapper)
        {
           this. _context = context;
           this._mapper = mapper;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Details(int Id)
        {

            if (Id == 0)
            {
                ModelState.AddModelError("Id", " Id Not Found");
            }
            var query= await _context.Users.FindAsync(Id);
            return View(query);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new UserViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                string hashedPassword = HashPassword(model.password);
                model.password = hashedPassword; 

                var userEntity = _mapper.Map<UserModel>(model);
                _context.Users.Add(userEntity);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            return View(model);
        }

        public string HashPassword(string password)
        {
            var passwordHasher = new PasswordHasher<object>();
            string hashedPassword = passwordHasher.HashPassword("null", password);
            return hashedPassword;
        }

    }
}
