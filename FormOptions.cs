using TaxPdfExtractor.Models;

namespace TaxPdfExtractor;

public partial class FormOptions : Form
{
    public ExtractionOptions Options { get; private set; }

    public FormOptions(ExtractionOptions current)
    {
        InitializeComponent();
        Options = new ExtractionOptions
        {
            ExportAll            = current.ExportAll,
            ExportByCustomer     = current.ExportByCustomer,
            ExportMerged         = current.ExportMerged,
            ExportToss           = current.ExportToss,
            EnabledDocumentTypes = new HashSet<DocumentType>(current.EnabledDocumentTypes)
        };
        chkExportAll.Checked        = Options.ExportAll;
        chkExportByCustomer.Checked = Options.ExportByCustomer;
        chkExportMerged.Checked     = Options.ExportMerged;
        chkExportToss.Checked       = Options.ExportToss;

        chkDocSingoNapbu.Checked        = Options.EnabledDocumentTypes.Contains(DocumentType.SingoNapbu);
        chkDocGyesanJusiks.Checked      = Options.EnabledDocumentTypes.Contains(DocumentType.GyesanJusiks);
        chkDocJeopsujung.Checked        = Options.EnabledDocumentTypes.Contains(DocumentType.Jeopsujung);
        chkDocNapbuseo.Checked          = Options.EnabledDocumentTypes.Contains(DocumentType.Napbuseo);
        chkDocJibangseeSingo.Checked    = Options.EnabledDocumentTypes.Contains(DocumentType.JibangseeSingo);
        chkDocJibangseeNapbuseo.Checked = Options.EnabledDocumentTypes.Contains(DocumentType.JibangseeNapbuseo);
    }

    private bool AnyChecked() =>
        chkExportAll.Checked || chkExportByCustomer.Checked || chkExportMerged.Checked;

    private bool AnyDocTypeChecked() =>
        chkDocSingoNapbu.Checked || chkDocGyesanJusiks.Checked ||
        chkDocJeopsujung.Checked || chkDocNapbuseo.Checked ||
        chkDocJibangseeSingo.Checked || chkDocJibangseeNapbuseo.Checked;

    private void chkExportAll_CheckedChanged(object sender, EventArgs e)
    {
        if (!AnyChecked()) chkExportAll.Checked = true;
    }

    private void chkExportByCustomer_CheckedChanged(object sender, EventArgs e)
    {
        if (!AnyChecked()) chkExportByCustomer.Checked = true;
    }

    private void chkExportMerged_CheckedChanged(object sender, EventArgs e)
    {
        if (!AnyChecked()) chkExportMerged.Checked = true;
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
        if (!AnyDocTypeChecked())
        {
            MessageBox.Show("문서 종류를 하나 이상 선택해야 합니다.", "알림",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.None;
            return;
        }

        Options.ExportAll        = chkExportAll.Checked;
        Options.ExportByCustomer = chkExportByCustomer.Checked;
        Options.ExportMerged     = chkExportMerged.Checked;
        Options.ExportToss       = chkExportToss.Checked;

        Options.EnabledDocumentTypes = new HashSet<DocumentType>();
        if (chkDocSingoNapbu.Checked)        Options.EnabledDocumentTypes.Add(DocumentType.SingoNapbu);
        if (chkDocGyesanJusiks.Checked)      Options.EnabledDocumentTypes.Add(DocumentType.GyesanJusiks);
        if (chkDocJeopsujung.Checked)        Options.EnabledDocumentTypes.Add(DocumentType.Jeopsujung);
        if (chkDocNapbuseo.Checked)          Options.EnabledDocumentTypes.Add(DocumentType.Napbuseo);
        if (chkDocJibangseeSingo.Checked)    Options.EnabledDocumentTypes.Add(DocumentType.JibangseeSingo);
        if (chkDocJibangseeNapbuseo.Checked) Options.EnabledDocumentTypes.Add(DocumentType.JibangseeNapbuseo);
    }
}
