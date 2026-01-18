using AspnetCoreMvc.Model.Models;

using System;
using System.Collections.Generic;
using System.Text;

namespace AspnetCoreMvc.Model.IRepository
{
   public  interface IQuotationItemRepository
    {
        Task AddAsync(QuotationItem quotationItem); // 리턴 타입 Task 필수
        Task ModfiyAsunc(QuotationItem quotationItem);
        Task RemoveAsync(long id);
        Task<QuotationItem> GetByIdAsync(long id);
        Task DeleteAsync(long id);
    }
}
