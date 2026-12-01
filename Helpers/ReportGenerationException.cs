namespace SPReporter.Helpers
{
    /// <summary>
    /// Kullanıcıya gösterilmek üzere hazırlanmış, anlaşılır rapor hatası.
    /// Details listesi uzun olabileceği için ekranda kısaltılır, tamamı log dosyasına yazılır.
    /// </summary>
    public class ReportGenerationException : Exception
    {
        public IReadOnlyList<string> Details { get; }
        public string? Solution { get; }

        public ReportGenerationException(string message, IEnumerable<string>? details = null, string? solution = null)
            : base(message)
        {
            Details = details?.ToList() ?? new List<string>();
            Solution = solution;
        }

        public string ToFullText()
        {
            var lines = new List<string> { Message };
            lines.AddRange(Details.Select(d => " - " + d));
            if (!string.IsNullOrEmpty(Solution))
            {
                lines.Add(string.Empty);
                lines.Add(Solution);
            }
            return string.Join(Environment.NewLine, lines);
        }

        public string ToShortText(int maxDetailCount)
        {
            var lines = new List<string> { Message };
            lines.AddRange(Details.Take(maxDetailCount).Select(d => " - " + d));
            if (Details.Count > maxDetailCount)
            {
                lines.Add($" ... ve {Details.Count - maxDetailCount} kayıt daha.");
            }
            if (!string.IsNullOrEmpty(Solution))
            {
                lines.Add(string.Empty);
                lines.Add(Solution);
            }
            return string.Join(Environment.NewLine, lines);
        }
    }
}
