using AspnetCoreMvc.Model.Context;
using AspnetCoreMvc.Model.Models;
using Microsoft.EntityFrameworkCore;
using QuotationProject.Utils.IRepository;

namespace AspnetCoreMvc.Model.Repository
{
    public class ScheduleRepository : IScheduleRepository
    {
        private ScheduleDbContext _context;
        public ScheduleRepository(ScheduleDbContext context)
        {
            _context = context;
        }
        public async Task Addasync(Schedule schedule)
        {
            // 명확한 네임스페이스 사용으로 Schedule 타입 충돌 방지
            await _context.Schedules.AddAsync(schedule);
            await _context.Schedules.AddAsync(schedule);
            await _context.SaveChangesAsync();
        }

        public async Task Deleteasync(AspnetCoreMvc.Model.Models.Schedule schedule)
        {
            var existingSchedule = await _context.Schedules.FindAsync(schedule.Id);
            if (existingSchedule != null)
            {
                _context.Schedules.Remove(existingSchedule);
            }
            await _context.SaveChangesAsync();
        }

        public async Task<List<AspnetCoreMvc.Model.Models.Schedule>> GetSchedulesAsync(DateTime start, DateTime end)
        {
            return await _context.Schedules
                .Where(s => s.Start >= start && s.End <= end)
                .ToListAsync();
        }

        public async Task UpdateAsync(AspnetCoreMvc.Model.Models.Schedule schedule)
        {
            var existingSchedule = await _context.Schedules.FindAsync(schedule.Id);
            if (existingSchedule != null)
            {
                existingSchedule.Title = schedule.Title;
                existingSchedule.Start = schedule.Start;
                existingSchedule.End = schedule.End;
                existingSchedule.Description = schedule.Description;
                existingSchedule.Color = schedule.Color;
                _context.Entry(existingSchedule).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }
    }
}
