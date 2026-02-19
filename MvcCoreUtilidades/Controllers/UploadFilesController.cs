using Microsoft.AspNetCore.Mvc;

namespace MvcCoreUtilidades.Controllers
{
    public class UploadFilesController : Controller
    {
        private IWebHostEnvironment hostEnvironment;

        public UploadFilesController(IWebHostEnvironment hostEnvironment)
        {
            this.hostEnvironment = hostEnvironment;
        }

        public IActionResult SubirFile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubirFile(IFormFile fichero)
        {
            //VAMOS A SUBIR EL FICHERO A LOS ELEMENTOS TEMPORALES DEL EQUIPO
            string rootFolder = hostEnvironment.WebRootPath;
            string fileName = fichero.FileName;
            //CUANDO PENSAMOS EN FICHERO Y SUS RUTAS
            //ESTAMOS PENSANDO EN ALGO PARECIDO A ESTO:
            // C:\misficheros\carpeta\1.txt
            //NET CORE NO ES WINDOWS Y ESTA RUTA ES DE WINDOWS.
            //LAS RUTAS DE LINUX PUEDEN SER DIFERENTE Y MACOS TAMBIEN
            //DEBEMOS CREAR RUTAS CON HERRAMIENTAS DE .NET CORE QUE NOS PERMITAN CREAR RUTAS INDEPENDIENTES DEL SISTEMA OPERATIVO
            string filePath = Path.Combine(rootFolder, "uploads", fileName);
            //PARA SUBIR FICHEROS UTILIZAMOS Stream
            using (Stream stream = new FileStream(filePath, FileMode.Create))
            {
                await fichero.CopyToAsync(stream);
            }
            ViewData["FILENAME"] = fileName;
            ViewData["MENSAJE"] = "Fichero subido a: " + filePath;
                return View();
        }
    }
}
