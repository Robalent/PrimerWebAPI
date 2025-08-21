using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PrimerWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimalController : ControllerBase
    {

        // POST api/<AnimalController>
        [HttpPost]
        public List<Animal> GetAnimales (Animal animal)
        {
            List<Animal> lista = new List<Animal>();
            for (int i = 0;i<5; i++)
            {
                lista.Add(animal);
            }

            return lista;
        }

        
    }
}
