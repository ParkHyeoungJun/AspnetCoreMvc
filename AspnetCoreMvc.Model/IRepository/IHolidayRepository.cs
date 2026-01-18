
using System;
using System.Collections.Generic;
using System.Text;

namespace AspnetCoreMvc.Model.IRepository
{
    public interface IHolidayRepository
    {
        Task Addasync(Holiday holiday);
        Task Updateasync(Holiday holiday);
        Task Deleteasync(Holiday holiday);
        Task<List<Holiday>> GetHolidaysAsync(DateTime start, DateTime end);
    }
}
