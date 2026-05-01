namespace TaxPdfExtractor.Models;

public class ExtractionOptions
{
    public bool ExportAll        { get; set; } = true;
    public bool ExportByCustomer { get; set; } = false;
    public bool ExportMerged     { get; set; } = false;
}
