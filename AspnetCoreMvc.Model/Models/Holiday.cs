using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspnetCoreMvc.Model
{
    [Table("Holiday")]
    public class Holiday
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime Date { get; set; } // 날짜
        public bool IsRecurring { get; set; }
    }
}
