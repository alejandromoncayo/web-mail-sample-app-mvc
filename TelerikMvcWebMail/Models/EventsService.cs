using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Linq.Expressions;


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
            IQueryable<EventViewModel> result;
            var sessionData = _httpContextAccessor.HttpContext.Session.GetString("Events");
            if (sessionData != null)
            {
                result = JsonSerializer.Deserialize<IList<EventViewModel>>(sessionData).AsQueryable();
            }
            else
            {
                result = System.Linq.Enumerable.Empty<EventViewModel>().AsQueryable();
            }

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
                });

                if (!UpdateDatabase)
                {
/* Added by CTA: TODO: Replace HttpContext.Current with dependency injection pattern using IHttpContextAccessor. */
                    _httpContextAccessor.HttpContext.Session.SetString("Events", JsonSerializer.Serialize(result.ToList()));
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
                    // No‑database scenario – nothing to do here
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
                        target.Title = appointment.Title;
                        target.Start = appointment.Start;
                        target.End = appointment.End;
                        target.StartTimezone = appointment.StartTimezone;
                        target.EndTimezone = appointment.EndTimezone;
                        target.Description = appointment.Description;
                        target.IsAllDay = appointment.IsAllDay;
                        target.RecurrenceRule = appointment.RecurrenceRule;
                        target.RecurrenceException = appointment.RecurrenceException;
                        target.RecurrenceID = appointment.RecurrenceID;
                        target.Category = appointment.Category;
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
                // No‑database scenario – nothing to do here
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

        public EventViewModel One(Expression<Func<EventViewModel, bool>> predicate)
        {
            return entities.Events.Select(task => new EventViewModel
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
            }).FirstOrDefault(predicate);
        }

        public void Dispose()
        {
            entities.Dispose();
        }


    }
}
