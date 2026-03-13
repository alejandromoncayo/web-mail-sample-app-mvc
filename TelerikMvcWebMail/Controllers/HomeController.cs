using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using TelerikMvcWebMail.Models;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Http;


namespace TelerikMvcWebMail.Controllers
{
    public class HomeController : Controller
    {
        private MailsService mailsService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HomeController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            mailsService = new MailsService(new WebMailEntities(), _httpContextAccessor);
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult NewMail(string id, string mailTo, string subject)
        {
            var idString = "";

            if (!String.IsNullOrEmpty(id))
            {
                idString = id + ": ";
            }
            ViewBag.MailTo = mailTo;
            ViewBag.Subject = idString + HttpUtility.UrlDecode(subject);

            return PartialView("NewMail");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";

            return PartialView();
        }

        public ActionResult Read([DataSourceRequest]DataSourceRequest request)
        {
            return Json(mailsService.Read().ToDataSourceResult(request));
        }


        public ActionResult Update([DataSourceRequest] DataSourceRequest request, MailViewModel mail)
        {
            if (mail != null && ModelState.IsValid)
            {
                mailsService.Update(mail);
            }

            return Json(new[] { mail }.ToDataSourceResult(request, ModelState));
        }


        public ActionResult Create([DataSourceRequest] DataSourceRequest request, MailViewModel mail)
        {
            if (mail != null && ModelState.IsValid)
            {
                mailsService.Create(mail);
            }

            return Json(new[] { mail }.ToDataSourceResult(request, ModelState));
        }

    }
}
