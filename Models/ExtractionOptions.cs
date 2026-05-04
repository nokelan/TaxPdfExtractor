namespace TaxPdfExtractor.Models;

public class ExtractionOptions
{
    public bool ExportAll        { get; set; } = true;
    public bool ExportByCustomer { get; set; } = false;
    public bool ExportMerged     { get; set; } = false;
    public bool ExportToss       { get; set; } = false;

    public HashSet<DocumentType> EnabledDocumentTypes { get; set; } = new()
    {
        DocumentType.SingoNapbu,
        DocumentType.GyesanJusiks,
        DocumentType.Jeopsujung,
        DocumentType.Napbuseo,
        DocumentType.JibangseeSingo,
        DocumentType.JibangseeNapbuseo
    };
}
