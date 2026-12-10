namespace CeviriUygulamasi;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblKaynak = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedef = new Label();
        cmbHedef = new ComboBox();
        lblMetin = new Label();
        lblCeviri = new Label();
        tlpMetinler = new TableLayoutPanel();
        txtKaynak = new TextBox();
        txtHedef = new TextBox();
        lblKarakter = new Label();
        btnTemizle = new Button();
        btnKopyala = new Button();
        btnCevir = new Button();
        stsDurum = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgIstek = new ToolStripProgressBar();
        ipucu = new ToolTip(components);
        tlpMetinler.SuspendLayout();
        stsDurum.SuspendLayout();
        SuspendLayout();
        //
        // lblKaynak
        //
        lblKaynak.AutoSize = true;
        lblKaynak.Location = new Point(12, 18);
        lblKaynak.Name = "lblKaynak";
        lblKaynak.Text = "Kaynak dil:";
        //
        // cmbKaynak
        //
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Location = new Point(85, 14);
        cmbKaynak.Name = "cmbKaynak";
        cmbKaynak.Size = new Size(250, 23);
        cmbKaynak.TabIndex = 0;
        //
        // btnDegistir
        //
        btnDegistir.Location = new Point(345, 12);
        btnDegistir.Name = "btnDegistir";
        btnDegistir.Size = new Size(44, 27);
        btnDegistir.TabIndex = 1;
        btnDegistir.Text = "⇄";
        ipucu.SetToolTip(btnDegistir, "Kaynak ve hedef dili (ve metinleri) yer değiştir");
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedef
        //
        lblHedef.AutoSize = true;
        lblHedef.Location = new Point(400, 18);
        lblHedef.Name = "lblHedef";
        lblHedef.Text = "Hedef dil:";
        //
        // cmbHedef
        //
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Location = new Point(468, 14);
        cmbHedef.Name = "cmbHedef";
        cmbHedef.Size = new Size(250, 23);
        cmbHedef.TabIndex = 2;
        //
        // lblMetin
        //
        lblMetin.AutoSize = true;
        lblMetin.Location = new Point(12, 52);
        lblMetin.Name = "lblMetin";
        lblMetin.Text = "Çevrilecek metin:";
        //
        // lblCeviri
        //
        lblCeviri.Anchor = AnchorStyles.Top;
        lblCeviri.AutoSize = true;
        lblCeviri.Location = new Point(443, 52);
        lblCeviri.Name = "lblCeviri";
        lblCeviri.Text = "Çeviri:";
        //
        // tlpMetinler
        //
        tlpMetinler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tlpMetinler.ColumnCount = 2;
        tlpMetinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpMetinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpMetinler.Controls.Add(txtKaynak, 0, 0);
        tlpMetinler.Controls.Add(txtHedef, 1, 0);
        tlpMetinler.Location = new Point(9, 70);
        tlpMetinler.Name = "tlpMetinler";
        tlpMetinler.RowCount = 1;
        tlpMetinler.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMetinler.Size = new Size(862, 200);
        tlpMetinler.TabIndex = 3;
        //
        // txtKaynak
        //
        txtKaynak.Dock = DockStyle.Fill;
        txtKaynak.Font = new Font("Segoe UI", 11F);
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.TabIndex = 0;
        txtKaynak.PlaceholderText = "Çevrilecek metni buraya yazın (Ctrl+Enter ile çevirin)";
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        txtKaynak.KeyDown += txtKaynak_KeyDown;
        //
        // txtHedef
        //
        txtHedef.BackColor = SystemColors.Window;
        txtHedef.Dock = DockStyle.Fill;
        txtHedef.Font = new Font("Segoe UI", 11F);
        txtHedef.Multiline = true;
        txtHedef.Name = "txtHedef";
        txtHedef.ReadOnly = true;
        txtHedef.ScrollBars = ScrollBars.Vertical;
        txtHedef.TabIndex = 1;
        //
        // lblKarakter
        //
        lblKarakter.AutoSize = true;
        lblKarakter.ForeColor = SystemColors.GrayText;
        lblKarakter.Location = new Point(12, 284);
        lblKarakter.Name = "lblKarakter";
        lblKarakter.Text = "0 / 500";
        //
        // btnTemizle
        //
        btnTemizle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTemizle.Location = new Point(516, 278);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(110, 32);
        btnTemizle.TabIndex = 6;
        btnTemizle.Text = "Temizle";
        btnTemizle.Click += btnTemizle_Click;
        //
        // btnKopyala
        //
        btnKopyala.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnKopyala.Location = new Point(632, 278);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(110, 32);
        btnKopyala.TabIndex = 5;
        btnKopyala.Text = "Çeviriyi Kopyala";
        btnKopyala.Click += btnKopyala_Click;
        //
        // btnCevir
        //
        btnCevir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCevir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCevir.Location = new Point(748, 278);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(120, 32);
        btnCevir.TabIndex = 4;
        btnCevir.Text = "Çevir";
        btnCevir.Click += btnCevir_Click;
        //
        // stsDurum
        //
        stsDurum.Items.AddRange(new ToolStripItem[] { lblDurum, prgIstek });
        stsDurum.Name = "stsDurum";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // prgIstek
        //
        prgIstek.MarqueeAnimationSpeed = 30;
        prgIstek.Name = "prgIstek";
        prgIstek.Size = new Size(120, 16);
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.Visible = false;
        //
        // AnaForm
        //
        AcceptButton = null;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(880, 350);
        Controls.Add(lblKaynak);
        Controls.Add(cmbKaynak);
        Controls.Add(btnDegistir);
        Controls.Add(lblHedef);
        Controls.Add(cmbHedef);
        Controls.Add(lblMetin);
        Controls.Add(lblCeviri);
        Controls.Add(tlpMetinler);
        Controls.Add(lblKarakter);
        Controls.Add(btnTemizle);
        Controls.Add(btnKopyala);
        Controls.Add(btnCevir);
        Controls.Add(stsDurum);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(760, 380);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çok Dilli Sözlük ve Çeviri";
        FormClosing += AnaForm_FormClosing;
        tlpMetinler.ResumeLayout(false);
        tlpMetinler.PerformLayout();
        stsDurum.ResumeLayout(false);
        stsDurum.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblKaynak;
    private ComboBox cmbKaynak;
    private Button btnDegistir;
    private Label lblHedef;
    private ComboBox cmbHedef;
    private Label lblMetin;
    private Label lblCeviri;
    private TableLayoutPanel tlpMetinler;
    private TextBox txtKaynak;
    private TextBox txtHedef;
    private Label lblKarakter;
    private Button btnTemizle;
    private Button btnKopyala;
    private Button btnCevir;
    private StatusStrip stsDurum;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar prgIstek;
    private ToolTip ipucu;
}
