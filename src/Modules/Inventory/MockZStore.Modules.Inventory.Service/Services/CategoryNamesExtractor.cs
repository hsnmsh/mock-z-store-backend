using ExcelDataReader;
using MockZStore.BuildingBlocks.Abstractions.Services;
using System.Text;

namespace MockZStore.Modules.Inventory.Service.Services
{
    public class CategoryNamesExtractor : IExcelDataExtractor<string>
    {
        public async Task<IReadOnlyList<string>> ExtractAsync(Stream excelStream, CancellationToken cancellationToken = default)
        {
            var categories = new List<string>();
            var enc = CodePagesEncodingProvider.Instance.GetEncoding(1252);
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var reader = ExcelReaderFactory.CreateReader(excelStream);

            bool headerProcessed = false;
            int categoryColumnIndex = -1;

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
                            "category Names",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            categoryColumnIndex = i;
                            break;
                        }
                    }

                    if (categoryColumnIndex == -1)
                    {
                        throw new Exception("Column 'category Names' not found");
                    }
                        

                    headerProcessed = true;
                    continue;
                }

                var value = reader.GetValue(categoryColumnIndex)
                    ?.ToString()
                    ?.Trim();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    categories.Add(value);
                }
            }

            return categories;
        }
    }
}
