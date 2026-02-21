using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenPrimeraUnidad.Entity;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;

namespace ExamenPrimeraUnidad.Controllers
{
    [Route("api/seguridad")]
    [ApiController]
    public class Contraseña : ControllerBase
    {
    [HttpPost("validar-password")]
    public IActionResult ValidarPassword(string contra)
    {
        new ValidacionEntity
        {
            Password = ""
        };
        
        bool Mayus = false;bool Minus = false; bool numero = false;
        bool special = false;

        if (contra.Length < 8)
         
            return BadRequest(new { Message = "Debe tener al menos 8 caracteres." });

            for (int i = 0; i < contra.Length; i++)
            {
                char c = contra[i];

                if (c >= 'A' && c <= 'Z')
                    Mayus = true;
                else if (c >= 'a' && c <= 'z')
                    Minus = true;
                else if (c >= '0' && c <= '9')
                    numero = true;
                else
                    special = true;
            }

            if (Mayus && Minus && numero && special)
            return Ok(new { Message = "Contraseña segura." });
            else
            return BadRequest(new { Message = "La contraseña debe contener mayúsculas, minúsculas, números y caracteres especiales." });
    }
    }
}