using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ExamenPrimeraUnidad.Controllers
{
    [Route("api/matemáticas")]
    [ApiController]
    public class Tablas : ControllerBase
    {
        [HttpGet("tabla/{numero}hasta={limite}")]
        public IActionResult GetTabla(int numero, int limite)
        {
             if (limite < 0)
            {
                return BadRequest(new { Message = "El número debe ser positivo" });
            }

            List<string> tabla = new List<string>();
            for (int i = 1; i <= limite; i++)
            {
               string resultado = numero.ToString().PadLeft(3) + " x " +
                            i.ToString().PadLeft(2) + " = " +
                            (numero * i).ToString().PadLeft(4);
               tabla.Add(resultado);
            }

            return Ok(new { numero = numero, hasta = limite, tabla = tabla});
        }
    }
}