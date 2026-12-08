namespace HotelComplexApp;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pbLogo = new PictureBox();
        lblTitle = new Label();
        lblHint = new Label();
        lblLogin = new Label();
        txtLogin = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShow = new CheckBox();
        btnLogin = new Button();
        btnExit = new Button();
        mainLayout = new TableLayoutPanel();
        buttonLayout = new FlowLayoutPanel();
        ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
        mainLayout.SuspendLayout();
        buttonLayout.SuspendLayout();
        SuspendLayout();
        // 
        // pbLogo
        // 
        pbLogo.BackColor = Color.Transparent;
        pbLogo.Dock = DockStyle.Fill;
        pbLogo.Location = new Point(29, 20);
        pbLogo.Margin = new Padding(0, 0, 0, 13);
        pbLogo.Name = "pbLogo";
        pbLogo.Size = new Size(371, 160);
        pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
        pbLogo.TabIndex = 0;
        pbLogo.TabStop = false;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Calibri", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(32, 193);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(365, 60);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Вход в систему";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHint
        // 
        lblHint.Font = new Font("Calibri", 9.5F);
        lblHint.ForeColor = Color.LightGray;
        lblHint.Location = new Point(32, 253);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(365, 40);
        lblHint.TabIndex = 2;
        lblHint.Text = "Введите имя пользователя и пароль";
        lblHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblLogin
        // 
        lblLogin.AutoSize = true;
        lblLogin.Font = new Font("Calibri", 9.5F);
        lblLogin.ForeColor = Color.White;
        lblLogin.Location = new Point(29, 307);
        lblLogin.Margin = new Padding(0, 7, 0, 3);
        lblLogin.Name = "lblLogin";
        lblLogin.Size = new Size(135, 19);
        lblLogin.TabIndex = 3;
        lblLogin.Text = "Имя пользователя";
        // 
        // txtLogin
        // 
        txtLogin.BackColor = Color.FromArgb(45, 45, 45);
        txtLogin.BorderStyle = BorderStyle.FixedSingle;
        txtLogin.Dock = DockStyle.Fill;
        txtLogin.Font = new Font("Calibri", 11F);
        txtLogin.ForeColor = Color.White;
        txtLogin.Location = new Point(29, 329);
        txtLogin.Margin = new Padding(0, 0, 0, 13);
        txtLogin.Name = "txtLogin";
        txtLogin.Size = new Size(371, 30);
        txtLogin.TabIndex = 4;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Calibri", 9.5F);
        lblPassword.ForeColor = Color.White;
        lblPassword.Location = new Point(29, 383);
        lblPassword.Margin = new Padding(0, 7, 0, 3);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(59, 19);
        lblPassword.TabIndex = 5;
        lblPassword.Text = "Пароль";
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Color.FromArgb(45, 45, 45);
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Dock = DockStyle.Fill;
        txtPassword.Font = new Font("Calibri", 11F);
        txtPassword.ForeColor = Color.White;
        txtPassword.Location = new Point(29, 405);
        txtPassword.Margin = new Padding(0, 0, 0, 13);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(371, 30);
        txtPassword.TabIndex = 6;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // chkShow
        // 
        chkShow.AutoSize = true;
        chkShow.Font = new Font("Calibri", 9F);
        chkShow.ForeColor = Color.LightGray;
        chkShow.Location = new Point(29, 459);
        chkShow.Margin = new Padding(0, 7, 0, 13);
        chkShow.Name = "chkShow";
        chkShow.Size = new Size(136, 22);
        chkShow.TabIndex = 7;
        chkShow.Text = "Показать пароль";
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(30, 120, 70);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Calibri", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(0, 0);
        btnLogin.Margin = new Padding(0, 0, 23, 0);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(160, 40);
        btnLogin.TabIndex = 0;
        btnLogin.Text = "Войти";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(60, 60, 60);
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Calibri", 10F);
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(183, 0);
        btnExit.Margin = new Padding(0);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(160, 40);
        btnExit.TabIndex = 1;
        btnExit.Text = "Отмена";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        // 
        // mainLayout
        // 
        mainLayout.BackColor = Color.Transparent;
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(pbLogo, 0, 0);
        mainLayout.Controls.Add(lblTitle, 0, 1);
        mainLayout.Controls.Add(lblHint, 0, 2);
        mainLayout.Controls.Add(lblLogin, 0, 3);
        mainLayout.Controls.Add(txtLogin, 0, 4);
        mainLayout.Controls.Add(lblPassword, 0, 5);
        mainLayout.Controls.Add(txtPassword, 0, 6);
        mainLayout.Controls.Add(chkShow, 0, 7);
        mainLayout.Controls.Add(buttonLayout, 0, 8);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 0);
        mainLayout.Margin = new Padding(3, 4, 3, 4);
        mainLayout.Name = "mainLayout";
        mainLayout.Padding = new Padding(29, 20, 29, 0);
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 173F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
        mainLayout.RowStyles.Add(new RowStyle());
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
        mainLayout.Size = new Size(429, 573);
        mainLayout.TabIndex = 0;
        // 
        // buttonLayout
        // 
        buttonLayout.BackColor = Color.Transparent;
        buttonLayout.Controls.Add(btnLogin);
        buttonLayout.Controls.Add(btnExit);
        buttonLayout.Dock = DockStyle.Fill;
        buttonLayout.Location = new Point(29, 508);
        buttonLayout.Margin = new Padding(0);
        buttonLayout.Name = "buttonLayout";
        buttonLayout.Size = new Size(371, 67);
        buttonLayout.TabIndex = 8;
        buttonLayout.WrapContents = false;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(30, 30, 30);
        CancelButton = btnExit;
        ClientSize = new Size(429, 573);
        Controls.Add(mainLayout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Margin = new Padding(3, 4, 3, 4);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Вход в систему";
        ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        buttonLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    private PictureBox pbLogo;
    private Label lblTitle;
    private Label lblHint;
    private Label lblLogin;
    private TextBox txtLogin;
    private Label lblPassword;
    private TextBox txtPassword;
    private CheckBox chkShow;
    private Button btnLogin;
    private Button btnExit;
    private TableLayoutPanel mainLayout;
    private FlowLayoutPanel buttonLayout;
}