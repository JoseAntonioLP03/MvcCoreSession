using Microsoft.AspNetCore.Mvc;
using MvcCoreSession.Extensions;
using MvcCoreSession.Helpers;
using MvcCoreSession.Models;

namespace MvcCoreSession.Controllers
{
    public class EjemploSessionController : Controller
    {
        HelperSessionContextAccessor helper;

        public EjemploSessionController(HelperSessionContextAccessor helper)
        {
            this.helper = helper;
        }
        public IActionResult Index()
        {
            List<Mascota> mascotas = this.helper.GetMascotasSession();
            return View();
        }
        public IActionResult SessionSimple(string accion)
        {
            if (accion != null)
            {
                if(accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    HttpContext.Session.SetString("nombre", "Programeitor");
                    HttpContext.Session.SetString("hora", DateTime.Now.ToLongTimeString());
                    ViewData["MENSAJE"] = "Datos almacenados en la session";
                }else if (accion.ToLower() == "mostrar")
                {
                    //RECUPERAMOS DATOS EN SESSION 
                    ViewData["NOMBRE"] = HttpContext.Session.GetString("nombre");
                    ViewData["HORA"] = HttpContext.Session.GetString("hora");
                }
            }
            return View();
        }

        public IActionResult SessionMascotaBytes(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Wall-E";
                    mascota.Raza = "Cleaner";
                    mascota.Edad = 18;
                    //Para almacenar la moscata en Session , debemos convertirlo a byte[]
                    byte[] data = HelperBinarySession.ObjectToByte(mascota);
                    //ALMACENAMOS EL OBJETO EN SESSION
                    HttpContext.Session.Set("MASCOTA", data);
                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //RECUPERAMOS DATOS EN SESSION
                    //EN BYTES QUE TENEMOS EN SESSION
                    byte[] data = HttpContext.Session.Get("MASCOTA");
                    //CONVERTIMOS BYTES A OBJECT
                    Mascota mascota = (Mascota)HelperBinarySession.ByteToObject(data);
                    //PARA REPRESENTARLO DE FORMA VISUAL , LO ENVIAMOS A VIEWDATA
                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }
        public IActionResult SessionMascotaCollectionBytes(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    List<Mascota> mascotaList = new List<Mascota>
                    {
                        new Mascota{Nombre = "Nala" , Raza="Leona" , Edad=21},
                        new Mascota{Nombre = "Sebastian" , Raza="Cangrejo" , Edad=24},
                        new Mascota{Nombre = "Rafiki" , Raza="Brujo" , Edad=23},
                        new Mascota{Nombre = "Olaf" , Raza="Muñeco" , Edad=14},

                    };
                    byte[] data = HelperBinarySession.ObjectToByte(mascotaList);
                    HttpContext.Session.Set("MASCOTAS", data);
                    ViewData["MENSAJE"] = "Coleccion almacenada correctamento";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    byte[] data = HttpContext.Session.Get("MASCOTAS");
                    List<Mascota> mascotasList = (List<Mascota>)HelperBinarySession.ByteToObject(data);
                    return View(mascotasList);
                }
            }
            return View();
        }

        public IActionResult SessionMascotaJson(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Dug";
                    mascota.Raza = "Perro";
                    mascota.Edad = 6;
                    // QUEREMOS GUARDAR EL OBJETO MASCOTA COMO STRING EN SESSION
                    string mascotaJson = HelperJsonSession.SerializeObject<Mascota>(mascota);
                    HttpContext.Session.SetString("MASCOTA_JSON",mascotaJson);
                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //RECUPERAMOS DATOS EN SESSION
                    string jsonMascota = HttpContext.Session.GetString("MASCOTA_JSON");
                    Mascota mascota = HelperJsonSession.DeserializeObject<Mascota>(jsonMascota);
                    //PARA REPRESENTARLO DE FORMA VISUAL , LO ENVIAMOS A VIEWDATA
                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }
        public IActionResult SessionMascotaGeneric(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Desdentado";
                    mascota.Raza = "Dragon";
                    mascota.Edad = 12;
                    HttpContext.Session.SetObject("MASCOTAGENERIC", mascota);
                    // QUEREMOS GUARDAR EL OBJETO MASCOTA COMO STRING EN SESSION
                    string mascotaJson = HelperJsonSession.SerializeObject<Mascota>(mascota);
                    HttpContext.Session.SetString("MASCOTA_JSON", mascotaJson);
                    ViewData["MENSAJE"] = "Mascota almacenada en Session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //RECUPERAMOS DATOS EN SESSION
                    string jsonMascota = HttpContext.Session.GetString("MASCOTA_JSON");
                    Mascota mascota = HelperJsonSession.DeserializeObject<Mascota>(jsonMascota);
                    //PARA REPRESENTARLO DE FORMA VISUAL , LO ENVIAMOS A VIEWDATA
                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }
        public IActionResult SessionMascotaCollectionGeneric(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    List<Mascota> mascotaList = new List<Mascota>
                    {
                        new Mascota{Nombre = "Nala" , Raza="Leona" , Edad=21},
                        new Mascota{Nombre = "Sebastian" , Raza="Cangrejo" , Edad=24},
                        new Mascota{Nombre = "Rafiki" , Raza="Brujo" , Edad=23},
                        new Mascota{Nombre = "Olaf" , Raza="Muñeco" , Edad=14},

                    };
                    HttpContext.Session.SetObject("MASCOTASLIST", mascotaList);
                    ViewData["MENSAJE"] = "Coleccion almacenada correctamento";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    List<Mascota> mascotasList = HttpContext.Session.GetObject<List<Mascota>>("MASCOTASLIST");
                    return View(mascotasList);
                }
            }
            return View();
        }
    }
}
