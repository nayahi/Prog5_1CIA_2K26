using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Prog5_1CIA_2K26.Models;

namespace Prog5_1CIA_2K26.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Sum(int num1, int num2)
        {
            int result = num1 + num2;
            ViewData["Result"] = result;
            return View();
        }

        public IActionResult Calculadora(string operacion, double numero1, double numero2)
        {
            double resultado = 0;
            string mensaje = string.Empty;

            switch (operacion)
            {
                case "suma":
                    resultado = numero1 + numero2;
                    mensaje = "La suma es: ";
                    break;
                case "resta":
                    resultado = numero1 - numero2;
                    mensaje = "La resta es: ";
                    break;
                case "multiplicacion":
                    resultado = numero1 * numero2;
                    mensaje = "La multiplicación es: ";
                    break;
                case "division":
                    if (numero2 != 0)
                    {
                        resultado = numero1 / numero2;
                        mensaje = "La división es: ";
                    }
                    else
                    {
                        mensaje = "Error: No se puede dividir entre cero.";
                    }
                    break;
                default:
                    mensaje = "Operación no válida.";
                    break;
            }

            ViewData["Mensaje"] = mensaje;
            ViewData["Resultado"] = resultado;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
