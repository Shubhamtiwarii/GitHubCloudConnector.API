using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubCloudConnector.Application.DTOs
{
    public class IssueDto
    {
        public string Title { get; set; }
        public string State { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
