using Microsoft.AspNetCore.Mvc;

namespace MvcCoreUtilidades.Controllers
{
    public class UploadFilesController : Controller
    {
        private HelperPathProvider helperPathProvider;

        public UploadFilesController(HelperPathProvider helperPathProvider)
        {
            this.helperPathProvider = helperPathProvider;
        }

        public IActionResult SubirFile()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubirFile(IFormFile fichero)
        {
            //VAMOS A SUBIR EL FICHERO A LOS ELEMENTOS TEMPORALES DEL EQUIPO
            string fileName = fichero.FileName;
            string path = this.helperPathProvider.MapPath(fileName, Folders.Images);

            using (Stream stream = new FileStream(path, FileMode.Create))
            {
                await fichero.CopyToAsync(stream);
            }

            //GENERAR LA URL PARA MOSTRAR LA IMAGEN EN LA VISTA
            string urlImagen = this.helperPathProvider.MapUrlPath(fileName, Folders.Images);
            
            ViewData["PATH"] = urlImagen;
            ViewData["MENSAJE"] = "Fichero subido a: " + path;
            return View();
        }
    }
}
