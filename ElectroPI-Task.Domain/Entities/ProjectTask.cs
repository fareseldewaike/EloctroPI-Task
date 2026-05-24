using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities
{
    public class ProjectTask : BaseEntity
    {
        public string Title { get; set; } = default!;

        public string Description { get; set; } = default!;

        public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Pending;

        public DateTime DueDate { get; set; }

        public PriorityLevel Priority { get; set; }

        public Guid ProjectId { get; set; }

        public Project Project { get; set; } = default!;
    }
}
