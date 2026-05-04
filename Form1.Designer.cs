using DngCommon;

namespace TaxPdfExtractor;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components      = new System.ComponentModel.Container();
        this.cboFolder       = new DngComboBox();
        this.btnSelectFolder = new DngButton();
        this.btnExtract      = new DngButton();
        this.btnOptions      = new DngButton();
        this.progressBar     = new DngProgressBar();
        this.lstLog          = new DngListBox();
        this.lblTitle        = new Label();

        SuspendLayout();

        // lblTitle
        lblTitle.Text     = "PDF 엑셀 변환";
        lblTitle.Font     = new Font("맑은 고딕", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(12, 12);
        lblTitle.Size     = new Size(760, 32);

        // cboFolder
        cboFolder.Location         = new Point(12, 56);
        cboFolder.Size             = new Size(640, 27);
        cboFolder.Font             = new Font("맑은 고딕", 10F);
        cboFolder.DropDownStyle    = ComboBoxStyle.DropDown;
        cboFolder.MaxDropDownItems = 5;

        // btnSelectFolder
        btnSelectFolder.Text       = "폴더 선택";
        btnSelectFolder.Location   = new Point(660, 55);
        btnSelectFolder.Size       = new Size(120, 29);
        btnSelectFolder.Font       = new Font("맑은 고딕", 9F);
        btnSelectFolder.ColorStyle = ButtonStyle.Secondary;
        btnSelectFolder.Click     += new EventHandler(btnSelectFolder_Click);

        // btnExtract
        btnExtract.Text       = "엑셀 추출 시작";
        btnExtract.Location   = new Point(12, 92);
        btnExtract.Size       = new Size(652, 40);
        btnExtract.Font       = new Font("맑은 고딕", 11F, FontStyle.Bold);
        btnExtract.ColorStyle = ButtonStyle.Primary;
        btnExtract.Click     += new EventHandler(btnExtract_Click);

        // btnOptions
        btnOptions.Text       = "⚙ 옵션";
        btnOptions.Location   = new Point(672, 92);
        btnOptions.Size       = new Size(108, 40);
        btnOptions.Font       = new Font("맑은 고딕", 10F);
        btnOptions.ColorStyle = ButtonStyle.Dark;
        btnOptions.Click     += new EventHandler(btnOptions_Click);

        // progressBar
        progressBar.Location = new Point(12, 140);
        progressBar.Size     = new Size(768, 16);
        progressBar.Minimum  = 0;
        progressBar.Value    = 0;

        // lstLog
        lstLog.Location            = new Point(12, 164);
        lstLog.Size                = new Size(768, 264);
        lstLog.Font                = new Font("Consolas", 9F);
        lstLog.HorizontalScrollbar = true;

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(800, 445);
        Text                = "PDF 엑셀 변환";
        Font                = new Font("맑은 고딕", 9F);
        StartPosition       = FormStartPosition.CenterScreen;
        Controls.AddRange(new Control[] { lblTitle, cboFolder, btnSelectFolder, btnExtract, btnOptions, progressBar, lstLog });

        ResumeLayout(false);
        PerformLayout();
    }

    private DngComboBox  cboFolder;
    private DngButton    btnSelectFolder;
    private DngButton    btnExtract;
    private DngButton    btnOptions;
    private DngProgressBar progressBar;
    private DngListBox   lstLog;
    private Label        lblTitle;
}
