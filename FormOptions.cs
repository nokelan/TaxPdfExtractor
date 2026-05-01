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
            ExportAll        = current.ExportAll,
            ExportByCustomer = current.ExportByCustomer,
            ExportMerged     = current.ExportMerged
        };
        chkExportAll.Checked        = Options.ExportAll;
        chkExportByCustomer.Checked = Options.ExportByCustomer;
        chkExportMerged.Checked     = Options.ExportMerged;
    }

    private bool AnyChecked() =>
        chkExportAll.Checked || chkExportByCustomer.Checked || chkExportMerged.Checked;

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
        Options.ExportAll        = chkExportAll.Checked;
        Options.ExportByCustomer = chkExportByCustomer.Checked;
        Options.ExportMerged     = chkExportMerged.Checked;
    }
}
