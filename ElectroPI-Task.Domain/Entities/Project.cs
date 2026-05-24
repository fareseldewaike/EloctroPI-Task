using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities
{
    public class Project : BaseEntity
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public Guid UserId { get; set; }        
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        
        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}
