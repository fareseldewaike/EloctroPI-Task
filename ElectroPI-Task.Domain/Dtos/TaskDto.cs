using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Dtos
{
    public class TaskDto
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ProjectTaskStatus Status { get; set; }

        public DateTime DueDate { get; set; }

        public PriorityLevel Priority { get; set; }

        public Guid ProjectId { get; set; }

        public string ProjectName { get; set; } = string.Empty;
    }
}
