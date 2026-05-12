using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class EventBl : IEvents
    {
        public readonly AppDb _db;

        public EventBl(AppDb db)
        {
            _db = db;
        }

        public async Task<bool> CreateEvent(Event data)
        {
            await _db.events.AddAsync(data);
            int res = await _db.SaveChangesAsync();
            if (res > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<List<Event>> ViewAllEvents()
        {
            var res = await (from s in _db.events select s).ToListAsync();
            return res;
        }

        public async Task<Event> ViewEventById(int EventId)
        {
             var res = await (from s in _db.events select s).FirstOrDefaultAsync(x => x.EventId == EventId);
            return res;
        }

        public async Task<bool> UpdateEvent(Event data)
        {
            _db.events.Update(data);
            int res= await _db.SaveChangesAsync();
            if(res > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> DeleteEvent(int EventId)
        {
             var res = await _db.events.FindAsync(EventId);
            if (res != null)
            {
                _db.events.Remove(res);
                int result= await _db.SaveChangesAsync();
                if(result > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return false;
        }
    }
}
