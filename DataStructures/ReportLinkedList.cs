using MunicipalServicesMvc.Models;

namespace MunicipalServicesMvc.DataStructures
{
    public sealed class ReportLinkedList
    {
        private ReportNode? head;
        private int count;

        public int Count => count;

        public void AddFirst(IssueReport value)
        {
            var node = new ReportNode(value) { Next = head };
            head = node;
            count++;
        }

        public IssueReport? FindById(string id)
        {
            var cur = head;
            while (cur != null)
            {
                if (cur.Value.Id == id) return cur.Value;
                cur = cur.Next;
            }
            return null;
        }

        public IEnumerable<IssueReport> Forward()
        {
            var cur = head;
            while (cur != null)
            {
                yield return cur.Value;
                cur = cur.Next;
            }
        }
    }
}
