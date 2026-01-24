namespace DevExpress.WebApi.Exporting;

public sealed record ExportTable(
    string Title,
    IReadOnlyList<string> Columns,
    IReadOnlyList<IReadOnlyList<string>> Rows);
