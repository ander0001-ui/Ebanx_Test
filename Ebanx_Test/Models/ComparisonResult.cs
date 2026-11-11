namespace Vendas_Mais1.Models
{
    public sealed record ModalidadeComparison(string Modalidade, decimal Sheet1Value, decimal Sheet2Value, decimal Difference);

    public sealed class ComparisonResult
    {
        public ComparisonResult(IReadOnlyList<ModalidadeComparison> rows)
        {
            Rows = rows;
        }

        public IReadOnlyList<ModalidadeComparison> Rows { get; }

        public decimal TotalSheet1 => Rows.Sum(row => row.Sheet1Value);

        public decimal TotalSheet2 => Rows.Sum(row => row.Sheet2Value);

        public decimal TotalDifference => Rows.Sum(row => row.Difference);
    }
}
