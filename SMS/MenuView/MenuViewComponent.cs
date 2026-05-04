using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SMS.EF;
using SMS.Models.ViewModels.Masters;
using System;
using System.Data.Entity;

namespace SMS.MenuView
{
    public class MenuViewComponent : ViewComponent
    {
        public readonly SMSAppDBContext _context;
        public readonly IMapper _mapper;

        public MenuViewComponent(SMSAppDBContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {

            var menus =  GetMenuAsync();
            return View(menus);
        }
        private  List<MenuMasterViewModel> GetMenuAsync()
        {
            var query = _context.menuMaster.Where(x=>x.isactive==true).OrderBy(x=>x.DisplayOrder).IgnoreQueryFilters().ToList();

            var rootItems = query
                .Where(m => m.ParentId == null)
                .Select(m => new MenuMasterViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ControllerName = m.ControllerName,
                    ActionName = m.ActionName,
                    IconClass = m.IconClass,
                    ParentId = m.ParentId,
                    isactive = m.isactive,
                    Children = query
                        .Where(x => x.ParentId == m.Id && x.isactive==true)
                        .Select(x => new MenuMasterViewModel
                        {
                            Id = x.Id,
                            Title = x.Title,
                            ControllerName = x.ControllerName,
                            ActionName = x.ActionName,
                            IconClass = x.IconClass,
                            ParentId = x.ParentId,
                            isactive = x.isactive,
                            Children = new List<MenuMasterViewModel>() // Optional: recursive for deeper levels
                        }).OrderBy(x=>x.DisplayOrder).ToList()
                }).ToList();

            return rootItems;
        }


    }
}
