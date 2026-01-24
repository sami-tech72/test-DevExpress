namespace DevExpress.WebApi.Exporting;

public sealed record ExportResult(byte[] Content, string ContentType, string FileName);
