namespace VerificadorTriangulos;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblLadoA = new Label();
        lblLadoB = new Label();
        lblLadoC = new Label();
        txtLadoA = new TextBox();
        txtLadoB = new TextBox();
        txtLadoC = new TextBox();
        btnVerificar = new Button();
        btnLimpiar = new Button();
        lblResultado = new Label();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitulo.Location = new Point(62, 31);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(313, 32);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Verificador de Triangulos";
        // 
        // lblLadoA
        // 
        lblLadoA.AutoSize = true;
        lblLadoA.Font = new Font("Segoe UI", 11F);
        lblLadoA.Location = new Point(68, 101);
        lblLadoA.Name = "lblLadoA";
        lblLadoA.Size = new Size(60, 20);
        lblLadoA.TabIndex = 1;
        lblLadoA.Text = "Lado A:";
        // 
        // lblLadoB
        // 
        lblLadoB.AutoSize = true;
        lblLadoB.Font = new Font("Segoe UI", 11F);
        lblLadoB.Location = new Point(68, 150);
        lblLadoB.Name = "lblLadoB";
        lblLadoB.Size = new Size(59, 20);
        lblLadoB.TabIndex = 3;
        lblLadoB.Text = "Lado B:";
        // 
        // lblLadoC
        // 
        lblLadoC.AutoSize = true;
        lblLadoC.Font = new Font("Segoe UI", 11F);
        lblLadoC.Location = new Point(68, 199);
        lblLadoC.Name = "lblLadoC";
        lblLadoC.Size = new Size(60, 20);
        lblLadoC.TabIndex = 5;
        lblLadoC.Text = "Lado C:";
        // 
        // txtLadoA
        // 
        txtLadoA.Font = new Font("Segoe UI", 11F);
        txtLadoA.Location = new Point(159, 98);
        txtLadoA.Name = "txtLadoA";
        txtLadoA.Size = new Size(210, 27);
        txtLadoA.TabIndex = 2;
        // 
        // txtLadoB
        // 
        txtLadoB.Font = new Font("Segoe UI", 11F);
        txtLadoB.Location = new Point(159, 147);
        txtLadoB.Name = "txtLadoB";
        txtLadoB.Size = new Size(210, 27);
        txtLadoB.TabIndex = 4;
        // 
        // txtLadoC
        // 
        txtLadoC.Font = new Font("Segoe UI", 11F);
        txtLadoC.Location = new Point(159, 196);
        txtLadoC.Name = "txtLadoC";
        txtLadoC.Size = new Size(210, 27);
        txtLadoC.TabIndex = 6;
        // 
        // btnVerificar
        // 
        btnVerificar.BackColor = Color.FromArgb(31, 117, 254);
        btnVerificar.FlatStyle = FlatStyle.Flat;
        btnVerificar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnVerificar.ForeColor = Color.White;
        btnVerificar.Location = new Point(159, 248);
        btnVerificar.Name = "btnVerificar";
        btnVerificar.Size = new Size(126, 38);
        btnVerificar.TabIndex = 7;
        btnVerificar.Text = "Verificar";
        btnVerificar.UseVisualStyleBackColor = false;
        btnVerificar.Click += btnVerificar_Click;
        // 
        // btnLimpiar
        // 
        btnLimpiar.Font = new Font("Segoe UI", 11F);
        btnLimpiar.Location = new Point(291, 248);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(78, 38);
        btnLimpiar.TabIndex = 8;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = true;
        btnLimpiar.Click += btnLimpiar_Click;
        // 
        // lblResultado
        // 
        lblResultado.BackColor = Color.White;
        lblResultado.BorderStyle = BorderStyle.FixedSingle;
        lblResultado.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblResultado.Location = new Point(68, 315);
        lblResultado.Name = "lblResultado";
        lblResultado.Size = new Size(301, 68);
        lblResultado.TabIndex = 9;
        lblResultado.Text = "Ingrese los lados y presione Verificar";
        lblResultado.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // Form1
        // 
        AcceptButton = btnVerificar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(242, 246, 250);
        ClientSize = new Size(444, 421);
        Controls.Add(lblResultado);
        Controls.Add(btnLimpiar);
        Controls.Add(btnVerificar);
        Controls.Add(txtLadoC);
        Controls.Add(txtLadoB);
        Controls.Add(txtLadoA);
        Controls.Add(lblLadoC);
        Controls.Add(lblLadoB);
        Controls.Add(lblLadoA);
        Controls.Add(lblTitulo);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Verificador de Triangulos";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTitulo;
    private Label lblLadoA;
    private Label lblLadoB;
    private Label lblLadoC;
    private TextBox txtLadoA;
    private TextBox txtLadoB;
    private TextBox txtLadoC;
    private Button btnVerificar;
    private Button btnLimpiar;
    private Label lblResultado;
}
