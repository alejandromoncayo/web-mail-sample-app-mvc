using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Text.Json;


namespace TelerikMvcWebMail.Models
{
public class MailsService
{
    private WebMailEntities entities;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static bool UpdateDatabase = false;

    public MailsService(WebMailEntities entities, IHttpContextAccessor httpContextAccessor)
    {
        this.entities = entities;
        _httpContextAccessor = httpContextAccessor;
    }

        public IList<MailViewModel> Read()
        {
            IList<MailViewModel> result;
            var session = _httpContextAccessor.HttpContext.Session;
            var data = session.GetString("Mails");
            if (data != null)
            {
                result = JsonSerializer.Deserialize<IList<MailViewModel>>(data);
            }
            else
            {
                result = null;
            }

            if (result == null || UpdateDatabase)
            {
                result = entities.Mails.Select(message => new MailViewModel
                {
                    ID = message.MessageID,
                    IsRead = message.IsRead,
                    From = message.From,
                    To = message.To,
                    Subject = message.Subject,
                    Date = message.Received,
                    Text = message.Body,
                    Category = message.Category,
                    Email = message.Email
                }).ToList();

                if (!UpdateDatabase)
                {
                    /* Added by CTA: TODO: Replace HttpContext.Current with dependency injection pattern using IHttpContextAccessor. */
            var options = new JsonSerializerOptions();
            var json = JsonSerializer.Serialize(result, options);
            _httpContextAccessor.HttpContext.Session.SetString("Mails", json);
                }
            }

            return result;
        }

        public void Create(MailViewModel mail)
        {
            if (!UpdateDatabase)
            {
                var first = Read().OrderByDescending(e => e.ID).FirstOrDefault();
                var id = (first != null) ? first.ID : 0;

                mail.ID = id + 1;

                Read().Insert(0, mail);
            }
            else
            {
                var entity = mail.ToEntity();

                entities.Mails.Add(entity);
                entities.SaveChanges();

                mail.ID = entity.MessageID;
            }
        }

        public void Update(MailViewModel mail)
        {
            if (!UpdateDatabase)
            {
                var target = One(e => e.ID == mail.ID);

                if (target != null)
                {
                    target.Text = mail.Text;
                    target.From = mail.From;
                    target.Subject = mail.Subject;
                    target.Date = mail.Date;
                    target.IsRead = mail.IsRead;
                    target.To = mail.To;
                    target.Category = mail.Category;
                    target.ID = mail.ID;
                    target.Email = mail.Email;
                }
            }
            else
            {
                var entity = mail.ToEntity();
                entities.Mails.Attach(entity);
                entities.Entry(entity).State = EntityState.Modified;
                entities.SaveChanges();
            }
        }

        public MailViewModel One(Func<MailViewModel, bool> predicate)
        {
            return Read().FirstOrDefault(predicate);
        }

        public void Dispose()
        {
            entities.Dispose();
        }
    }
}
