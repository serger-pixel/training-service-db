using training_service.Models;
using training_service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Reflection;

namespace training_service.Controllers
{
    [Route("api/programs")]
    [ApiController]
    public class TrainingController : ControllerBase
    {
        TrainingService _service;
        public TrainingController(TrainingService service) { 
            _service = service;
        }


        [HttpGet]
        public List<TrainingOutput> Get() => _service.GetAll();


        [HttpGet("{id}")]
        public  IActionResult Get(String id)
        {
            var program =  _service.GetById(id);

            if (program is null)
            {
                return NotFound();
            }

            return CreatedAtAction(nameof(Get), program);
        }

        [HttpPost]
        public  IActionResult Post(TrainingInput program)
        {
            var resutl =  _service.Create(program);
            if (resutl is null) {
                return NotFound();
            }
            return CreatedAtAction(nameof(Post), program);
        }


        [HttpPut("{id}")]
        public  IActionResult Update(String id, TrainingInput updateProgram)
        {
            var currentProgram =  _service.GetById(id);

            if (currentProgram is null)
            {
                return NotFound();
            }

             _service.Update(id, updateProgram);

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
