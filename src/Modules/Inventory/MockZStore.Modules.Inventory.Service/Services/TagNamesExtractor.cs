using ExcelDataReader;
using MockZStore.BuildingBlocks.Abstractions.Services;
using System.Text;

namespace MockZStore.Modules.Inventory.Service.Services
{
    public class TagNamesExtractor : IExcelDataExtractor<string>
    {
        public async Task<IReadOnlyList<string>> ExtractAsync(Stream excelStream, CancellationToken cancellationToken = default)
        {
            var tags = new List<string>();
            var enc = CodePagesEncodingProvider.Instance.GetEncoding(1252);
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var reader = ExcelReaderFactory.CreateReader(excelStream);

            bool headerProcessed = false;
            int tagColumnIndex = -1;

            while (reader.Read())
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!headerProcessed)
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var columnName = reader.GetValue(i)
                            ?.ToString()
                            ?.Trim();

                        if (string.Equals(
                            columnName,
                            "tag Names",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            tagColumnIndex = i;
                            break;
                        }
                    }

                    if (tagColumnIndex == -1)
                    {
                        throw new Exception("Column 'tag Names' not found");
                    }

                    headerProcessed = true;
                    continue;
                }

                var value = reader.GetValue(tagColumnIndex)
                    ?.ToString()
                    ?.Trim();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    tags.Add(value);
                }
            }

            return tags;
        }
    }
}
