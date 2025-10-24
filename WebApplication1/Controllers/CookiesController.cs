using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

namespace csAuthcookie.Controllers
{
    public class CookiesController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            var cookies = GetRequestCookies();
            return View(cookies);
        }

        [HttpPost]
        public ActionResult Crear(string nombre, string valor, int dias)
        {
            if (!string.IsNullOrEmpty(nombre))
            {
                HttpCookie cookie = new HttpCookie(nombre, valor ?? "");
                cookie.Expires = DateTime.Now.AddDays(dias > 0 ? dias : 1);
                cookie.HttpOnly = false;
                cookie.Secure = false;
                Response.Cookies.Add(cookie);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Borrar(string nombre)
        {
            if (!string.IsNullOrEmpty(nombre) && Request.Cookies[nombre] != null)
            {
                HttpCookie cookie = new HttpCookie(nombre);
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }
            return RedirectToAction("Index");
        }

        private List<HttpCookie> GetRequestCookies()
        {
            var list = new List<HttpCookie>();
            foreach (string name in Request.Cookies.AllKeys)
            {
                var c = Request.Cookies[name];
                if (c != null) list.Add(c);
            }

            // Mostrar también las cookies del sistema (HttpOnly)
            if (Request.Cookies[".ASPXAUTH"] != null && !list.Exists(x => x.Name == ".ASPXAUTH"))
                list.Add(Request.Cookies[".ASPXAUTH"]);

            if (Request.Cookies["ASP.NET_SessionId"] != null && !list.Exists(x => x.Name == "ASP.NET_SessionId"))
                list.Add(Request.Cookies["ASP.NET_SessionId"]);

            return list;
        }
    }
}
