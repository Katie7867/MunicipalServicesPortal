using MunicipalServicesMvc.Models;

namespace MunicipalServicesMvc.DataStructures
{
    public sealed  class ReportNode
    {
        public IssueReport Value { get; }
        public ReportNode? Next { get; set; }
        public ReportNode(IssueReport value) => Value = value;
    }
}
