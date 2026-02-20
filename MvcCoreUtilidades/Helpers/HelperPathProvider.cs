//Enumeracion con las carpetas que deseemos subir ficheros 
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

public enum Folders { Uploads, Images, Facturas, Temporal, Productos }
public class HelperPathProvider
{
    private IWebHostEnvironment hostEnvironment;
    private IServer server;

    public HelperPathProvider(IWebHostEnvironment hostEnvironment, IServer server)
    {
        this.hostEnvironment = hostEnvironment;
        this.server = server;
    }

    //TENDREMOS UN METODO QUE SE ENCARGAR DE RESOLVER LA RUTA  
    //COMO STRING CUANDO RECIBAMOS EL FICHERO Y LA CARPETA 
    public string MapPath(string fileName, Folders folder)
    {
        string carpeta = "";
        if (folder == Folders.Images)
        {
            carpeta = "images";
        }
        else if (folder == Folders.Uploads)
        {
            carpeta = "uploads";
        }
        else if (folder == Folders.Facturas)
        {
            carpeta = "facturas";
        }
        else if (folder == Folders.Temporal)
        {
            carpeta = "temp";
        }
        else if (folder == Folders.Productos)
        {
            carpeta = "images/productos";
        }
        string rootPath = this.hostEnvironment.WebRootPath;
        string path = Path.Combine(rootPath, carpeta, fileName);
        return path;
    }

    public string MapUrlPath(string fileName, Folders folder)
    {
        string carpeta = "";
        if (folder == Folders.Images)
        {
            carpeta = "images";
        }
        else if (folder == Folders.Uploads)
        {
            carpeta = "uploads";
        }
        else if (folder == Folders.Facturas)
        {
            carpeta = "facturas";
        }
        else if (folder == Folders.Temporal)
        {
            carpeta = "temp";
        }
        else if (folder == Folders.Productos)
        {
            carpeta = "images/productos";
        }

        //FORMA RELATIVA PARA DEVOLVER LA URL DE LA IMAGEN YA QUE EL NAVEGADOR LA RESUELVE DESDE EL DOMINIO RAIZ DE LA APLICACION
        return $"/{carpeta}/{fileName}";

        //FORMA ABSOLUTA (PARA EMAILS, APIS, ETC.) - REQUIERE REGISTRAR IHttpContextAccessor EN PROGRAM.CS
        //var request = this.httpContextAccessor.HttpContext?.Request;
        //string baseUrl = $"{request.Scheme}://{request.Host}{request.PathBase}";
        //string fileUrl = $"{baseUrl}/{carpeta}/{fileName}";
        //return fileUrl;
        //PARA SABER EL NOMBRE DEL SERVIDOR TENEMOS UNA CLASE LLAMADA IServer 
        //var adresses = this.server.Features.Get<IServerAddressesFeature>().Addresses;
        //string serverUrl = adresses.FirstOrDefault() ?? "";
        //DEVOLVEMOS LA RUTA URL
        //string urlPath = $"{serverUrl}/{carpeta}/{fileName}";
    }
}
