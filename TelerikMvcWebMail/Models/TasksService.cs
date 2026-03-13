using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Text.Json;


namespace TelerikMvcWebMail.Models
{
public class TasksService
{
    private WebMailEntities entities;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static bool UpdateDatabase = false;

    public TasksService(WebMailEntities entities, IHttpContextAccessor httpContextAccessor)
    {
        this.entities = entities;
        _httpContextAccessor = httpContextAccessor;
    }

        public IList<TaskViewModel> GetAll()
        {
            IList<TaskViewModel> result;
            var session = _httpContextAccessor.HttpContext.Session;
            var data = session.Get("Tasks");
            if (data != null)
            {
                result = JsonSerializer.Deserialize<IList<TaskViewModel>>(data);
            }
            else
            {
                result = null;
            }

            if (result == null || UpdateDatabase)
            {
                result = entities.Tasks.Select(e => new TaskViewModel
                {
                    Category = e.Category,
                    CreatedOn = e.DateCreated,
                    Id = e.Id,
                    Subject = e.Subject,
                    Content = e.NoteContent
                }).ToList();

                if (!UpdateDatabase)
                {
                    /* Added by CTA: TODO: Replace HttpContext.Current with dependency injection pattern using IHttpContextAccessor. */
var options = new JsonSerializerOptions();
var serialized = JsonSerializer.SerializeToUtf8Bytes(result, options);
_httpContextAccessor.HttpContext.Session.Set("Tasks", serialized);
                }
            }

            return result;
        }

        public IEnumerable<TaskViewModel> Read()
        {
            return GetAll();
        }

        public void Insert(TaskViewModel task)
        {
            if (string.IsNullOrEmpty(task.Subject))
            {
                task.Subject = "New task";
            }

            if (!UpdateDatabase)
            {
                var first = GetAll().OrderByDescending(e => e.Id).FirstOrDefault();
                var id = (first != null) ? first.Id : 0;

                task.Id = id + 1;

                GetAll().Add(task);
            }
            else
            {
                var entity = task.ToEntity();

                entities.Tasks.Add(entity);
                entities.SaveChanges();

                task.Id = entity.Id;
            }
        }

        public void Update(TaskViewModel task)
        {
            if (string.IsNullOrEmpty(task.Subject))
            {
                task.Subject = "Changed task";
            }

            if (!UpdateDatabase)
            {
                var target = One(e => e.Id == task.Id);

                if (target != null)
                {
                    target.Category = task.Category;
                    target.Subject = task.Subject;
                    target.Content = task.Content;
                }
            }
            else
            {
                var entity = task.ToEntity();
                entities.Tasks.Attach(entity);
                entities.Entry(entity).State = EntityState.Modified;
                entities.SaveChanges();
            }
        }

        public void Delete(TaskViewModel task)
        {
            if (!UpdateDatabase)
            {
                var target = One(p => p.Id == task.Id);
                if (target != null)
                {
                    GetAll().Remove(target);
                }
            }
            else
            {
                var entity = task.ToEntity();
                entities.Tasks.Attach(entity);
                entities.Tasks.Remove(entity);
                entities.SaveChanges();
            }
        }

        public TaskViewModel One(Func<TaskViewModel, bool> predicate)
        {
            return GetAll().FirstOrDefault(predicate);
        }

        public void Dispose()
        {
            entities.Dispose();
        }
    }
}
