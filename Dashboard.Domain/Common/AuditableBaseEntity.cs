using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Domain.Common
{
    public abstract class AuditableBaseEntity
    {
        public  int Id { get; set; }
        public int?  CreatedById { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? ModifiedById { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
