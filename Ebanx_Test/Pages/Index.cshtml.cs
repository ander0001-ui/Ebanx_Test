using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;
using System.Text;
using Vendas_Mais1.Models;

namespace Vendas_Mais1.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public IFormFile? Sheet1 { get; set; }

        [BindProperty]
        public IFormFile? Sheet2 { get; set; }

        public string? ErrorMessage { get; set; }

        public string? SuccessMessage { get; set; }

        public ComparisonResult? Result { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (Sheet1 == null || Sheet2 == null)
            {
                ErrorMessage = "É necessário enviar os dois arquivos CSV para comparar.";
                return Page();
            }

            try
            {
                var totals1 = await ReadTotalsAsync(Sheet1);
                var totals2 = await ReadTotalsAsync(Sheet2);
                Result = CreateComparison(totals1, totals2);

                if (Result == null || Result.Rows.Count == 0)
                {
                    ErrorMessage = "Nenhum dado foi processado. Verifique se os arquivos CSV estão no formato correto.";
                }
                else
                {
                    SuccessMessage = $"✅ Comparação realizada com sucesso! Processados {Result.Rows.Count} tipos de modalidade.";
                    ErrorMessage = null; // Limpar mensagem de erro se houver
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Erro ao processar os arquivos: {ex.Message}";
                SuccessMessage = null;
            }

            return Page();
        }

        private static async Task<Dictionary<string, decimal>> ReadTotalsAsync(IFormFile file)
        {
            using var stream = file.OpenReadStream();
            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);

            var firstLine = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(firstLine))
            {
                throw new InvalidOperationException("O arquivo CSV está vazio.");
            }

            var separator = DetectSeparator(firstLine);
            var rawHeaders = ParseCsvLine(firstLine, separator).Select(value => value.Trim()).ToArray();
            var headers = rawHeaders
                .Select((value, index) => new { Text = NormalizeHeader(value), Index = index })
                .ToDictionary(x => x.Text, x => x.Index);

            var modalidadeColumn = FindColumn(headers, new[] {
                "modalidade", "meio", "tipo", "forma", "entrada", "canal",
                "pagamento", "metodo de pagamento", "metodo", "meio de pagamento", "forma de pagamento", "tipo de pagamento",
                "tipo de venda", "venda", "natureza", "bandeira", "meio de captura"
            }, rawHeaders);
            var valorColumn = FindColumn(headers, new[] {
                "valor", "amount", "total", "receita", "value", "valor bruto", "valor liquido", "valor líquido",
                "valor final", "valor pago", "valor transacao", "valor transação", "gross amount", "net amount",
                "transaction amount", "amount paid", "sale value", "total pago"
            }, rawHeaders);

            Console.WriteLine($"DEBUG: Arquivo {file.FileName}");
            Console.WriteLine($"DEBUG: Colunas encontradas: {string.Join(", ", rawHeaders)}");
            Console.WriteLine($"DEBUG: Modalidade coluna: {modalidadeColumn} ({rawHeaders[modalidadeColumn]})");
            Console.WriteLine($"DEBUG: Valor coluna: {valorColumn} ({rawHeaders[valorColumn]})");

            var totals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
            {
                ["PIX"] = 0m,
                ["Crédito"] = 0m,
                ["Débito"] = 0m,
                ["Voucher"] = 0m,
            };

            string? line;
            var lineCount = 0;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                lineCount++;
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var fields = ParseCsvLine(line, separator);
                if (modalidadeColumn >= fields.Length || valorColumn >= fields.Length)
                {
                    continue;
                }

                var tipoTexto = fields[modalidadeColumn].Trim();
                if (string.IsNullOrEmpty(tipoTexto))
                {
                    continue;
                }

                var valor = GetDecimalValue(fields[valorColumn]);
                if (valor == null)
                {
                    continue;
                }

                var modalidade = NormalizeModalidade(tipoTexto);
                if (modalidade == null)
                {
                    continue;
                }

                totals[modalidade] += valor.Value;
            }

            if (lineCount == 0)
            {
                throw new InvalidOperationException("O arquivo CSV não contém linhas de dados após o cabeçalho.");
            }

            Console.WriteLine($"DEBUG: Totais finais - PIX: {totals["PIX"]}, Crédito: {totals["Crédito"]}, Débito: {totals["Débito"]}, Voucher: {totals["Voucher"]}");

            return totals;
        }

        private static char DetectSeparator(string headerLine)
        {
            if (headerLine.Contains('\t'))
            {
                return '\t';
            }

            if (headerLine.Contains(';') && !headerLine.Contains(','))
            {
                return ';';
            }

            return ',';
        }

        private static string[] ParseCsvLine(string line, char separator)
        {
            var values = new List<string>();
            var current = new StringBuilder();
            var inQuotes = false;

            for (var i = 0; i < line.Length; i++)
            {
                var c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }

                    continue;
                }

                if (c == separator && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                    continue;
                }

                current.Append(c);
            }

            values.Add(current.ToString());
            return values.ToArray();
        }

        private static int FindColumn(Dictionary<string, int> headers, string[] candidates, string[] rawHeaders)
        {
            var normalizedHeaders = headers.Keys.ToArray();
            var normalizedCandidates = candidates.Select(NormalizeHeader).ToArray();

            // 1) Busca exata no cabeçalho normalizado
            for (var i = 0; i < normalizedCandidates.Length; i++)
            {
                if (headers.TryGetValue(normalizedCandidates[i], out var exactIndex))
                {
                    return exactIndex;
                }
            }

            // 2) Busca por substring no cabeçalho normalizado
            foreach (var candidate in normalizedCandidates)
            {
                foreach (var header in headers)
                {
                    if (!string.IsNullOrEmpty(candidate) && header.Key.Contains(candidate, StringComparison.Ordinal))
                    {
                        return header.Value;
                    }
                }
            }

            // 3) Busca por palavras-chave em cabeçalhos reais
            foreach (var candidate in normalizedCandidates)
            {
                foreach (var rawHeader in rawHeaders)
                {
                    if (!string.IsNullOrEmpty(candidate) && NormalizeHeader(rawHeader).Contains(candidate, StringComparison.Ordinal))
                    {
                        return Array.IndexOf(rawHeaders, rawHeader);
                    }
                }
            }

            var supported = string.Join(", ", candidates);
            var actual = string.Join(", ", rawHeaders.Select(NormalizeHeader));
            throw new InvalidOperationException($"Não foi possível encontrar as colunas necessárias no arquivo CSV. Buscando: {supported}. Colunas encontradas: {actual}");
        }

        private static string NormalizeHeader(string header)
        {
            if (string.IsNullOrWhiteSpace(header))
            {
                return string.Empty;
            }

            var normalized = header.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();
            foreach (var c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            return builder.ToString();
        }

        private static string? NormalizeModalidade(string text)
        {
            var normalized = text.Trim().ToLowerInvariant();
            if (normalized.Contains("pix"))
            {
                return "PIX";
            }

            if (normalized.Contains("credito") || normalized.Contains("crédito") || normalized.Contains("cred"))
            {
                return "Crédito";
            }

            if (normalized.Contains("debito") || normalized.Contains("débito") || normalized.Contains("deb"))
            {
                return "Débito";
            }

            if (normalized.Contains("voucher"))
            {
                return "Voucher";
            }

            return null;
        }

        private static decimal? GetDecimalValue(string token)
        {
            var cleaned = token.Replace("R$", string.Empty, StringComparison.InvariantCultureIgnoreCase)
                .Replace("\"", string.Empty)
                .Trim();

            if (string.IsNullOrEmpty(cleaned))
            {
                return null;
            }

            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.GetCultureInfo("pt-BR"), out var result))
            {
                return result;
            }

            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            var alternative = cleaned.Replace(".", string.Empty).Replace(",", ".");
            if (decimal.TryParse(alternative, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            return null;
        }

        private static ComparisonResult CreateComparison(Dictionary<string, decimal> totals1, Dictionary<string, decimal> totals2)
        {
            var rows = totals1.Keys.OrderBy(x => x).Select(key => new ModalidadeComparison(
                key,
                totals1.GetValueOrDefault(key),
                totals2.GetValueOrDefault(key),
                totals1.GetValueOrDefault(key) - totals2.GetValueOrDefault(key)))
                .ToList();

            return new ComparisonResult(rows);
        }
    }
}
