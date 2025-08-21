using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PrimerWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        //estos métodos se van a abrir en el swagger 


        // POST api/<PersonaController>
        [HttpPost]
        public List<Persona> GetPersonas(Persona persona)
        {
            List<Persona> lista = new List<Persona>();
            for (int i = 0; i<5; i++)
            {
                lista.Add(persona);
            }
           
            return lista;
        }

      
    }
}
