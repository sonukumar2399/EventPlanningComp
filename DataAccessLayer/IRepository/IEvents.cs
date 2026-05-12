using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.IRepository
{
    public interface IEvents
    {
        Task<List<Event>> ViewAllEvents();
        Task<Event> ViewEventById(int EventId);
        Task<bool> CreateEvent(Event data);
        Task<bool> UpdateEvent(Event data);

        Task<bool>DeleteEvent(int EventId);
    }
}
