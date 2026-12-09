namespace Week3_Prototype;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitle = new Label();
        lblIntro = new Label();
        lblName = new Label();
        txtName = new TextBox();
        btnAdd = new Button();
        lblQueue = new Label();
        lstQueue = new ListBox();
        btnRemove = new Button();
        lblStatus = new Label();
        SuspendLayout();
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(31, 55, 80);
        lblTitle.Location = new Point(28, 22);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(165, 32);
        lblTitle.TabIndex = 4;
        lblTitle.Text = "Name queue";
        //
        // lblIntro
        //
        lblIntro.AutoSize = true;
        lblIntro.Location = new Point(30, 62);
        lblIntro.Name = "lblIntro";
        lblIntro.Size = new Size(285, 15);
        lblIntro.TabIndex = 5;
        lblIntro.Text = "Add a name, then select an entry to remove it.";
        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.Location = new Point(28, 108);
        lblName.Name = "lblName";
        lblName.Size = new Size(142, 15);
        lblName.TabIndex = 6;
        lblName.Text = "Name (up to 60 characters)";
        //
        // txtName
        //
        txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        txtName.Location = new Point(28, 130);
        txtName.MaxLength = 61;
        txtName.Name = "txtName";
        txtName.Size = new Size(492, 27);
        txtName.TabIndex = 0;
        txtName.AccessibleName = "Name to add";
        //
        // btnAdd
        //
        btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdd.Location = new Point(536, 128);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(150, 32);
        btnAdd.TabIndex = 1;
        btnAdd.Text = "Add to queue";
        btnAdd.UseVisualStyleBackColor = true;
        //
        // lblQueue
        //
        lblQueue.AutoSize = true;
        lblQueue.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblQueue.Location = new Point(28, 184);
        lblQueue.Name = "lblQueue";
        lblQueue.Size = new Size(87, 19);
        lblQueue.TabIndex = 7;
        lblQueue.Text = "Queue entries";
        //
        // lstQueue
        //
        lstQueue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstQueue.FormattingEnabled = true;
        lstQueue.ItemHeight = 15;
        lstQueue.Location = new Point(28, 211);
        lstQueue.Name = "lstQueue";
        lstQueue.Size = new Size(658, 184);
        lstQueue.TabIndex = 2;
        lstQueue.AccessibleName = "Queue entries";
        //
        // btnRemove
        //
        btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRemove.Location = new Point(28, 416);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(170, 34);
        btnRemove.TabIndex = 3;
        btnRemove.Text = "Remove selected";
        btnRemove.UseVisualStyleBackColor = true;
        //
        // lblStatus
        //
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.Location = new Point(218, 421);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(468, 24);
        lblStatus.TabIndex = 8;
        lblStatus.Text = "Ready. Add a name to begin.";
        lblStatus.AccessibleName = "Action status";
        //
        // Form1
        //
        AcceptButton = btnAdd;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 480);
        Controls.Add(lblStatus);
        Controls.Add(btnRemove);
        Controls.Add(lstQueue);
        Controls.Add(lblQueue);
        Controls.Add(btnAdd);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Controls.Add(lblIntro);
        Controls.Add(lblTitle);
        MinimumSize = new Size(620, 430);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Week3 Prototype - Name Queue";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitle = null!;
    private Label lblIntro = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Button btnAdd = null!;
    private Label lblQueue = null!;
    private ListBox lstQueue = null!;
    private Button btnRemove = null!;
    private Label lblStatus = null!;
}
