using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ExamenPrimeraUnidad.Controllers
{
    [Route("api/salud")]
    [ApiController]
    public class Examen : ControllerBase
    {
        [HttpGet("imc_peso=peso{peso}&altura{altura}")]
        public IActionResult IMC(int peso, int altura, double imc)
        {
            imc = peso / (altura * altura);

            string clasificación;
            if (imc < 18.5)
        {
            clasificación = "Su categoría: Bajo peso";
        }
        else if (imc >= 18.5 && imc < 25)
        {
            clasificación = "Su categoría: Normal";
        }
        else if (imc >= 25 && imc < 30)
        {
            clasificación = "Su categoría: Sobrepeso";
        }
        else
        {
            clasificación = "Su categoría: Obesidad";
        }

            return Ok(new { peso = peso, altura = altura, imc = imc, clasificación = clasificación});
        }
    }
}