using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERPMono.Model;
using Microsoft.AspNetCore.Authorization;
using System.IO;
using ERPMono.Repository;


namespace ERPMono.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserTokenController : ControllerBase
    {
        private readonly GeneralRepository generalRepository;


        public UserTokenController()
        {
            generalRepository = new GeneralRepository();
        }
        

    }
}