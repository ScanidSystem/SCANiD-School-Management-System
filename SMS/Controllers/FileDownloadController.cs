using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SMS.EF;

namespace SMS.Controllers
{
    public class FileDownloadController : BaseController
    {
        readonly IConfiguration _configuration;
        readonly IMapper _mapper;

        public FileDownloadController(IConfiguration configuration, IMapper mapper)
        {
            _configuration = configuration;
            _mapper = mapper;
        }

       
    }
}
