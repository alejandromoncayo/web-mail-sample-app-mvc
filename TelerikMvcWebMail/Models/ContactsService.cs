using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;


namespace TelerikMvcWebMail.Models
{
public class ContactsService
{
    private WebMailEntities entities;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static bool UpdateDatabase = false;

    public ContactsService(WebMailEntities entities, IHttpContextAccessor httpContextAccessor)
    {
        this.entities = entities;
        _httpContextAccessor = httpContextAccessor;
    }

        public IList<ContactViewModel> GetAll()
        {
            IList<ContactViewModel> result;
            var session = _httpContextAccessor.HttpContext.Session;
            var contactsJson = session.GetString("Contacts");
            if (contactsJson != null)
            {
                result = JsonSerializer.Deserialize<IList<ContactViewModel>>(contactsJson);
            }
            else
            {
                result = null;
            }

            if (result == null || UpdateDatabase)
            {
                result = entities.People.Select(e => new ContactViewModel
                {
                    EmployeeID = e.Id,
                    Name = e.Name,
                    Phone = e.Phone,
                    Country = e.Country,
                    City = e.City,
                    Company = e.Company,
                    Category = e.Category,
                    Title = e.Title,
                    Email = e.Email
                }).ToList();

                if (!UpdateDatabase)
                {
                    /* Added by CTA: TODO: Replace HttpContext.Current with dependency injection pattern using IHttpContextAccessor. */
_httpContextAccessor.HttpContext.Session.SetString("Contacts", JsonSerializer.Serialize(result));
                }
            }

            return result;
        }

        public IEnumerable<ContactViewModel> Read()
        {
            return GetAll();
        }

        public void Insert(ContactViewModel contact)
        {
            if (string.IsNullOrEmpty(contact.Name))
            {
                contact.Name = "New contact";
            }

            if (!UpdateDatabase)
            {
                GetAll().Insert(0, contact);
            }
            else
            {
                var entity = contact.ToEntity();

                entities.People.Add(entity);
                entities.SaveChanges();

                contact.EmployeeID = entity.Id;
            }
        }

        public void Update(ContactViewModel contact)
        {
            if (string.IsNullOrEmpty(contact.Name))
            {
                contact.Name = "";
            }

            if (!UpdateDatabase)
            {
                var target = One(e => e.EmployeeID == contact.EmployeeID);

                if (target != null)
                {
                    target.Category = contact.Category;
                    target.City = contact.City;
                    target.Company = contact.Company;
                    target.Country = contact.Country;
                    target.Email = contact.Email;
                    target.Phone = contact.Phone;
                    target.Name = contact.Name;
                    target.Title = contact.Title;
                }
            }
            else
            {
                var entity = contact.ToEntity();
                entities.People.Attach(entity);
                entities.Entry(entity).State = EntityState.Modified;
                entities.SaveChanges();
            }
        }

        public void Delete(ContactViewModel contact)
        {
            if (!UpdateDatabase)
            {
                var target = One(p => p.EmployeeID == contact.EmployeeID);
                if (target != null)
                {
                    GetAll().Remove(target);
                }
            }
            else
            {
                var entity = contact.ToEntity();
                entities.People.Attach(entity);
                entities.People.Remove(entity);
                entities.SaveChanges();
            }
        }

        public ContactViewModel One(Func<ContactViewModel, bool> predicate)
        {
            return GetAll().FirstOrDefault(predicate);
        }

        public void Dispose()
        {
            entities.Dispose();
        }
    }
}
