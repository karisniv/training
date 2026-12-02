using Microsoft.AspNetCore.Mvc;
using MyWebApiAPP.Services;
using System.Threading.Tasks;
using MyWebApiAPP.Models;
namespace MyWebApiAPP.Controllers
{
    [ApiController]
    [Route("api/subject")]
    public class SubjectMarkController: ControllerBase
    {
        private readonly SubjectMarkService subMarkService;
        public SubjectMarkController(SubjectMarkService _subMarkService)
        {
            subMarkService = _subMarkService;
        }
 [HttpGet]
        public async Task<IActionResult> GetAll(){
           
                var all_marks=await subMarkService.GetAllSubjectMarks();
                return Ok(all_marks);
        
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id){
            var this_subject = await subMarkService.GetSubjectMarkById(id);
            if(this_subject == null)
                return NotFound("Not found");
            return Ok(this_subject);
            }
            [HttpPost]
            public async Task<IActionResult> Create([FromBody] SubjectMark subMark){
               if(!ModelState.IsValid){
                return BadRequest(ModelState);
               }
               var createdMark=await subMarkService.AddSubjectMark(subMark);
               return Ok(createdMark);
                 }
          
        }
 
    }
 
