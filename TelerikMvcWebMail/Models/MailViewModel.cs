using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;


namespace TelerikMvcWebMail.Models
{
    public class MailViewModel
    {
        public int ID { get; set; }

        public bool? IsRead { get; set; }

        public string From { get; set; }

        public string Subject { get; set; }

        public DateTime? Date { get; set; }

        public string Text { get; set; }

        public string Category { get; set; }

        public string To { get; set; }

        public string Email { get; set; }

        internal Mail ToEntity()
        {
            return new Mail
            {
                Body = Text,
                From = From,
                Subject = Subject,
                Received = Date,
                IsRead = IsRead,
                To = To,
                Category = Category,
                MessageID = ID,
                Email = Email
            };
        }
    }
}
