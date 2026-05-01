namespace TaxPdfExtractor;

partial class FormOptions
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components              = new System.ComponentModel.Container();
        this.lblTitle                = new Label();
        this.grpExport               = new GroupBox();
        this.chkExportAll            = new CheckBox();
        this.lblExportAllDesc        = new Label();
        this.chkExportByCustomer     = new CheckBox();
        this.lblExportByCustomerDesc = new Label();
        this.chkExportMerged         = new CheckBox();
        this.lblExportMergedDesc     = new Label();
        this.btnOk                   = new Button();
        this.btnCancel               = new Button();

        SuspendLayout();
        grpExport.SuspendLayout();

        // lblTitle
        lblTitle.Text     = "추출 옵션";
        lblTitle.Font     = new Font("맑은 고딕", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(12, 12);
        lblTitle.Size     = new Size(356, 28);
        lblTitle.AutoSize = false;

        // grpExport
        grpExport.Text     = "엑셀 생성 방식";
        grpExport.Font     = new Font("맑은 고딕", 9F, FontStyle.Bold);
        grpExport.Location = new Point(12, 48);
        grpExport.Size     = new Size(356, 220);

        // chkExportAll
        chkExportAll.Text     = "전체 추출  (문서 유형별 파일)";
        chkExportAll.Font     = new Font("맑은 고딕", 10F, FontStyle.Bold);
        chkExportAll.Location = new Point(12, 28);
        chkExportAll.Size     = new Size(330, 24);
        chkExportAll.CheckedChanged += new EventHandler(chkExportAll_CheckedChanged);

        // lblExportAllDesc
        lblExportAllDesc.Text      = "신고납부계산서.xlsx, 주식계산명세서.xlsx 등\n문서 유형마다 별도 파일로 저장";
        lblExportAllDesc.Font      = new Font("맑은 고딕", 8.5F);
        lblExportAllDesc.ForeColor = Color.Gray;
        lblExportAllDesc.Location  = new Point(30, 52);
        lblExportAllDesc.Size      = new Size(310, 34);

        // chkExportByCustomer
        chkExportByCustomer.Text     = "고객명별  (고객당 1파일, 시트 구분)";
        chkExportByCustomer.Font     = new Font("맑은 고딕", 10F, FontStyle.Bold);
        chkExportByCustomer.Location = new Point(12, 94);
        chkExportByCustomer.Size     = new Size(330, 24);
        chkExportByCustomer.CheckedChanged += new EventHandler(chkExportByCustomer_CheckedChanged);

        // lblExportByCustomerDesc
        lblExportByCustomerDesc.Text      = "고재기.xlsx, 김재원.xlsx 등 고객별 파일로 저장\n(파일 내 시트: 신고납부, 주식계산 등)";
        lblExportByCustomerDesc.Font      = new Font("맑은 고딕", 8.5F);
        lblExportByCustomerDesc.ForeColor = Color.Gray;
        lblExportByCustomerDesc.Location  = new Point(30, 118);
        lblExportByCustomerDesc.Size      = new Size(310, 34);

        // chkExportMerged
        chkExportMerged.Text     = "통합 1파일  (시트=PDF종류, 행=전체 고객)";
        chkExportMerged.Font     = new Font("맑은 고딕", 10F, FontStyle.Bold);
        chkExportMerged.Location = new Point(12, 160);
        chkExportMerged.Size     = new Size(330, 24);
        chkExportMerged.CheckedChanged += new EventHandler(chkExportMerged_CheckedChanged);

        // lblExportMergedDesc
        lblExportMergedDesc.Text      = "통합_20260426.xlsx 파일 1개 생성\n신고납부계산서 시트에 김봉수·김재록·김재원… 전체 고객 포함";
        lblExportMergedDesc.Font      = new Font("맑은 고딕", 8.5F);
        lblExportMergedDesc.ForeColor = Color.Gray;
        lblExportMergedDesc.Location  = new Point(30, 184);
        lblExportMergedDesc.Size      = new Size(310, 34);

        grpExport.Controls.AddRange(new Control[] {
            chkExportAll, lblExportAllDesc,
            chkExportByCustomer, lblExportByCustomerDesc,
            chkExportMerged, lblExportMergedDesc
        });

        // btnOk
        btnOk.Text        = "확인";
        btnOk.Font        = new Font("맑은 고딕", 10F, FontStyle.Bold);
        btnOk.Location    = new Point(196, 284);
        btnOk.Size        = new Size(80, 30);
        btnOk.BackColor   = Color.FromArgb(21, 101, 192);
        btnOk.ForeColor   = Color.White;
        btnOk.FlatStyle   = FlatStyle.Flat;
        btnOk.DialogResult = DialogResult.OK;
        btnOk.Click       += new EventHandler(btnOk_Click);

        // btnCancel
        btnCancel.Text        = "취소";
        btnCancel.Font        = new Font("맑은 고딕", 10F);
        btnCancel.Location    = new Point(288, 284);
        btnCancel.Size        = new Size(80, 30);
        btnCancel.DialogResult = DialogResult.Cancel;

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(380, 328);
        Text                = "추출 옵션";
        Font                = new Font("맑은 고딕", 9F);
        StartPosition       = FormStartPosition.CenterParent;
        FormBorderStyle     = FormBorderStyle.FixedDialog;
        MaximizeBox         = false;
        MinimizeBox         = false;
        AcceptButton        = btnOk;
        CancelButton        = btnCancel;
        Controls.AddRange(new Control[] { lblTitle, grpExport, btnOk, btnCancel });

        grpExport.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private Label     lblTitle;
    private GroupBox  grpExport;
    private CheckBox  chkExportAll;
    private Label     lblExportAllDesc;
    private CheckBox  chkExportByCustomer;
    private Label     lblExportByCustomerDesc;
    private CheckBox  chkExportMerged;
    private Label     lblExportMergedDesc;
    private Button    btnOk;
    private Button    btnCancel;
}
