using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ExamenPrimeraUnidad.Controllers
{
    [Route("api/conversiones")]
    [ApiController]
    public class Temperatura : ControllerBase
    {
        [HttpGet("temperatura/valor={valor}&de={escalaOrigen}&a={escalaDestino}")]
        public IActionResult Temperaturas(int valor, string escalaOrigen, string escalaDestino)
        {
            double valorConvertido = 0;
             if(escalaOrigen == "Celsius" || escalaOrigen == "celsius" && escalaDestino == "Fahrenheit" || escalaDestino == "fahrenheit")
            {
                valorConvertido = (valor * 9 / 5) + 32;
            }
            else if (escalaOrigen == "Fahrenheit" && escalaDestino == "Celsius")
            {
                valorConvertido = (valor - 32) * 5 / 9;

            }
            else if (escalaOrigen == "Celsius" && escalaDestino == "Kelvin")
            {
                valorConvertido = valor + 273.15;

            }
            else if (escalaOrigen == "Kelvin" && escalaDestino == "Celsius")
            {
                valorConvertido = valor - 273.15;

            }
           

            return Ok(new { valorOriginal = valor, escalaOrigen = escalaOrigen, valorConvertido = valorConvertido, escalaDestino = escalaDestino});
        }
    }
}