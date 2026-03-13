using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

using Microsoft.AspNetCore.Http;


namespace TelerikMvcWebMail.Models
{
    public class EventsService : ISchedulerEventService<EventViewModel>
    {
        private static bool UpdateDatabase = false;

        private WebMailEntities entities;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EventsService(WebMailEntities entities, IHttpContextAccessor httpContextAccessor)
        {
            this.entities = entities;
            _httpContextAccessor = httpContextAccessor;
        }

        public IQueryable<EventViewModel> GetAll()
        {
            IQueryable<EventViewModel> result = _httpContextAccessor.HttpContext.Session.GetString("Events") != null
                ? Newtonsoft.Json.JsonConvert.DeserializeObject<IQueryable<EventViewModel>>(_httpContextAccessor.HttpContext.Session.GetString("Events"))
                : null;

            if (result == null || UpdateDatabase)
            {
                result = entities.Events.Select(task => new EventViewModel
                {
                    TaskID = task.EventID,
                    Title = task.Title,
                    Start = DateTime.SpecifyKind(task.Start, DateTimeKind.Utc),
                    End = DateTime.SpecifyKind(task.End, DateTimeKind.Utc),
                    StartTimezone = task.StartTimezone,
                    EndTimezone = task.EndTimezone,
                    Description = task.Description,
                    IsAllDay = task.IsAllDay,
                    RecurrenceRule = task.RecurrenceRule,
                    RecurrenceException = task.RecurrenceException,
                    RecurrenceID = task.RecurrenceID,
                    Category = task.Category
                }).AsQueryable();

                if (!UpdateDatabase)
                {
                    _httpContextAccessor.HttpContext.Session.SetString("Events", Newtonsoft.Json.JsonConvert.SerializeObject(result.ToList()));
                }
            }

            return result;
        }

        public IEnumerable<EventViewModel> Read()
        {
            return GetAll();
        }

        public void Insert(EventViewModel appointment, ModelStateDictionary modelState)
        {
            if (ValidateModel(appointment, modelState))
            {
                if (string.IsNullOrEmpty(appointment.Title))
                {
                    appointment.Title = "";
                }

                if (!UpdateDatabase)
                {
                    var first = GetAll().OrderByDescending(e => e.TaskID).FirstOrDefault();
                    var id = (first != null) ? first.TaskID : 0;

                    appointment.TaskID = id + 1;
                    var list = GetAll().ToList();
                    list.Insert(0, appointment);
                    // Note: This approach creates a new list and does not persist changes to the database
                }
                else
                {
                    var entity = appointment.ToEntity();

                    entities.Events.Add(entity);
                    entities.SaveChanges();

                    appointment.TaskID = entity.EventID;
                }
            }
        }

        public void Update(EventViewModel appointment, ModelStateDictionary modelState)
        {
            if (ValidateModel(appointment, modelState))
            {
                if (string.IsNullOrEmpty(appointment.Title))
                {
                    appointment.Title = "";
                }

                if (!UpdateDatabase)
                {
                    var target = One(e => e.TaskID == appointment.TaskID);

                    if (target != null)
                    {
                        var list = GetAll().ToList();
                        var existing = list.FirstOrDefault(e => e.TaskID == appointment.TaskID);
                        if (existing != null)
                        {
                            existing.Title = appointment.Title;
                            existing.Start = appointment.Start;
                            existing.End = appointment.End;
                            existing.StartTimezone = appointment.StartTimezone;
                            existing.EndTimezone = appointment.EndTimezone;
                            existing.Description = appointment.Description;
                            existing.IsAllDay = appointment.IsAllDay;
                            existing.RecurrenceRule = appointment.RecurrenceRule;
                            existing.RecurrenceException = appointment.RecurrenceException;
                            existing.RecurrenceID = appointment.RecurrenceID;
                            existing.Category = appointment.Category;
                        }
                    }
                }
                else
                {
                    var entity = appointment.ToEntity();
                    entities.Events.Attach(entity);
                    entities.Entry(entity).State = EntityState.Modified;
                    entities.SaveChanges();
                }
            }
        }

        public void Delete(EventViewModel appointment, ModelStateDictionary modelState)
        {
                if (!UpdateDatabase)
                {
                    var target = One(p => p.TaskID == appointment.TaskID);
                    if (target != null)
                    {
                        var list = GetAll().ToList();
                        list.Remove(target);

                        var recurrenceExceptions = list.Where(m => m.RecurrenceID == appointment.TaskID).ToList();

                        foreach (var recurrenceException in recurrenceExceptions)
                        {
                            list.Remove(recurrenceException);
                        }
                    }
                }
            else
            {
                var entity = appointment.ToEntity();
                entities.Events.Attach(entity);

                var recurrenceExceptions = entities.Events.Where(t => t.RecurrenceID == appointment.TaskID);

                foreach (var recurrenceException in recurrenceExceptions)
                {
                    entities.Events.Remove(recurrenceException);
                }

                entities.Events.Remove(entity);
                entities.SaveChanges();
            }
        }

        private bool ValidateModel(EventViewModel appointment, ModelStateDictionary modelState)
        {
            if (appointment.Start > appointment.End)
            {
                modelState.AddModelError("errors", "End date must be greater or equal to Start date.");
                return false;
            }

            return true;
        }

        public EventViewModel One(Func<EventViewModel, bool> predicate)
        {
            return GetAll().FirstOrDefault(predicate);
        }

        public void Dispose()
        {
            entities.Dispose();
        }
    }
}
