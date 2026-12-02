using training_service.Models;
using training_service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Reflection;

namespace training_service.Controllers
{
    [Route("api/coaches")]
    [ApiController]
    public class CoachController : ControllerBase
    {
        CoachService _service;
        public CoachController(CoachService service)
        {
            _service = service;
        }


        [HttpGet]
        public  List<CoachOutput> Get() =>  _service.GetAll();


        [HttpGet("{id}")]
        public  IActionResult Get(String id)
        {
            var coach =  _service.GetById(id);

            if (coach is null)
            {
                return NotFound();
            }

            return CreatedAtAction(nameof(Get), coach);
        }


        [HttpPost]
        public  IActionResult Post(CoachInput coach)
        {
             _service.Create(coach);
            return CreatedAtAction(nameof(Post), coach);
        }


        [HttpPut("{id}")]
        public  IActionResult Update(String id, CoachInput updatecoach)
        {
            var currentcoach =  _service.GetById(id);

            if (currentcoach is null)
            {
                return NotFound();
            }

             _service.Update(id, updatecoach);

            return NoContent();
        }


        [HttpDelete("{id}")]
        public  IActionResult Delete(String id)
        {
            var result =  _service.Delete(id);

            if (result.DeletedCount == 0)
            {
                return NotFound();
            }

            return NoContent();
        }


        [HttpDelete("all")]
        public  IActionResult DeleteAll()
        {
             _service.DeleteAll();
            return NoContent();
        }
    }
}
