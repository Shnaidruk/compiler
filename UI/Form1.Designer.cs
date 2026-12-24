namespace UI;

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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        txtSourse = new System.Windows.Forms.TextBox();
        txtPoliz = new System.Windows.Forms.TextBox();
        txtInput = new System.Windows.Forms.TextBox();
        txtOutput = new System.Windows.Forms.TextBox();
        gridTokens = new System.Windows.Forms.DataGridView();
        gridIdn = new System.Windows.Forms.DataGridView();
        gridCon = new System.Windows.Forms.DataGridView();
        gridParse = new System.Windows.Forms.DataGridView();
        gridPoliz = new System.Windows.Forms.DataGridView();
        gridRun = new System.Windows.Forms.DataGridView();
        btnAnalyze = new System.Windows.Forms.Button();
        btnLoad = new System.Windows.Forms.Button();
        btnParse = new System.Windows.Forms.Button();
        btnPoliz = new System.Windows.Forms.Button();
        btnRun = new System.Windows.Forms.Button();
        btnRunAll = new System.Windows.Forms.Button();
        lstErrors = new System.Windows.Forms.ListBox();
        grpInput = new System.Windows.Forms.GroupBox();
        grpLex = new System.Windows.Forms.GroupBox();
        grpSyntax = new System.Windows.Forms.GroupBox();
        grpPoliz = new System.Windows.Forms.GroupBox();
        grpRun = new System.Windows.Forms.GroupBox();
        grpErrors = new System.Windows.Forms.GroupBox();
        ((System.ComponentModel.ISupportInitialize)gridTokens).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridIdn).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridCon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridParse).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridPoliz).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridRun).BeginInit();
        grpInput.SuspendLayout();
        grpLex.SuspendLayout();
        grpSyntax.SuspendLayout();
        grpPoliz.SuspendLayout();
        grpRun.SuspendLayout();
        grpErrors.SuspendLayout();
        SuspendLayout();
        // 
        // txtSourse
        // 
        txtSourse.Location = new System.Drawing.Point(11, 22);
        txtSourse.Multiline = true;
        txtSourse.Name = "txtSourse";
        txtSourse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtSourse.Size = new System.Drawing.Size(320, 242);
        txtSourse.TabIndex = 0;
        // 
        // txtPoliz
        // 
        txtPoliz.Font = new System.Drawing.Font("Consolas", 10F);
        txtPoliz.Location = new System.Drawing.Point(10, 22);
        txtPoliz.Multiline = true;
        txtPoliz.Name = "txtPoliz";
        txtPoliz.ReadOnly = true;
        txtPoliz.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtPoliz.Size = new System.Drawing.Size(653, 85);
        txtPoliz.TabIndex = 0;
        // 
        // txtInput
        // 
        txtInput.Font = new System.Drawing.Font("Consolas", 10F);
        txtInput.Location = new System.Drawing.Point(10, 22);
        txtInput.Multiline = true;
        txtInput.Name = "txtInput";
        txtInput.PlaceholderText = "Вхідні дані: по одному числу в рядку";
        txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtInput.Size = new System.Drawing.Size(314, 197);
        txtInput.TabIndex = 0;
        // 
        // txtOutput
        // 
        txtOutput.Font = new System.Drawing.Font("Consolas", 10F);
        txtOutput.Location = new System.Drawing.Point(10, 237);
        txtOutput.Multiline = true;
        txtOutput.Name = "txtOutput";
        txtOutput.ReadOnly = true;
        txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtOutput.Size = new System.Drawing.Size(314, 167);
        txtOutput.TabIndex = 1;
        // 
        // gridTokens
        // 
        gridTokens.AllowUserToAddRows = false;
        gridTokens.AllowUserToDeleteRows = false;
        gridTokens.AllowUserToResizeColumns = false;
        gridTokens.AllowUserToResizeRows = false;
        gridTokens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridTokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridTokens.Location = new System.Drawing.Point(15, 22);
        gridTokens.Name = "gridTokens";
        gridTokens.ReadOnly = true;
        gridTokens.Size = new System.Drawing.Size(417, 255);
        gridTokens.TabIndex = 2;
        gridTokens.Text = "dataGridView1";
        // 
        // gridIdn
        // 
        gridIdn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridIdn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridIdn.Location = new System.Drawing.Point(240, 300);
        gridIdn.Name = "gridIdn";
        gridIdn.Size = new System.Drawing.Size(192, 126);
        gridIdn.TabIndex = 3;
        gridIdn.Text = "dataGridView2";
        // 
        // gridCon
        // 
        gridCon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridCon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridCon.Location = new System.Drawing.Point(15, 300);
        gridCon.Name = "gridCon";
        gridCon.Size = new System.Drawing.Size(196, 126);
        gridCon.TabIndex = 4;
        gridCon.Text = "dataGridView3";
        // 
        // gridParse
        // 
        gridParse.AllowUserToAddRows = false;
        gridParse.AllowUserToDeleteRows = false;
        gridParse.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
        gridParse.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridParse.Location = new System.Drawing.Point(10, 22);
        gridParse.Name = "gridParse";
        gridParse.ReadOnly = true;
        gridParse.RowHeadersVisible = false;
        gridParse.Size = new System.Drawing.Size(373, 452);
        gridParse.TabIndex = 0;
        // 
        // gridPoliz
        // 
        gridPoliz.AllowUserToAddRows = false;
        gridPoliz.AllowUserToDeleteRows = false;
        gridPoliz.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
        gridPoliz.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridPoliz.Location = new System.Drawing.Point(10, 113);
        gridPoliz.Name = "gridPoliz";
        gridPoliz.ReadOnly = true;
        gridPoliz.RowHeadersVisible = false;
        gridPoliz.Size = new System.Drawing.Size(659, 361);
        gridPoliz.TabIndex = 1;
        // 
        // gridRun
        // 
        gridRun.AllowUserToAddRows = false;
        gridRun.AllowUserToDeleteRows = false;
        gridRun.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
        gridRun.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRun.Location = new System.Drawing.Point(340, 22);
        gridRun.Name = "gridRun";
        gridRun.ReadOnly = true;
        gridRun.RowHeadersVisible = false;
        gridRun.Size = new System.Drawing.Size(724, 382);
        gridRun.TabIndex = 2;
        // 
        // btnAnalyze
        // 
        btnAnalyze.Location = new System.Drawing.Point(337, 62);
        btnAnalyze.Name = "btnAnalyze";
        btnAnalyze.Size = new System.Drawing.Size(95, 34);
        btnAnalyze.TabIndex = 5;
        btnAnalyze.Text = "1. Scanner";
        btnAnalyze.UseVisualStyleBackColor = true;
        btnAnalyze.Click += btnAnalyze_Click;
        // 
        // btnLoad
        // 
        btnLoad.Location = new System.Drawing.Point(337, 22);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new System.Drawing.Size(95, 34);
        btnLoad.TabIndex = 6;
        btnLoad.Text = "Load from File";
        btnLoad.UseVisualStyleBackColor = true;
        btnLoad.Click += btnLoad_Click;
        // 
        // btnParse
        // 
        btnParse.Location = new System.Drawing.Point(337, 102);
        btnParse.Name = "btnParse";
        btnParse.Size = new System.Drawing.Size(95, 34);
        btnParse.TabIndex = 3;
        btnParse.Text = "2. Parser";
        btnParse.UseVisualStyleBackColor = true;
        btnParse.Click += btnParse_Click;
        // 
        // btnPoliz
        // 
        btnPoliz.Location = new System.Drawing.Point(337, 142);
        btnPoliz.Name = "btnPoliz";
        btnPoliz.Size = new System.Drawing.Size(95, 34);
        btnPoliz.TabIndex = 4;
        btnPoliz.Text = "3. POLIZ";
        btnPoliz.UseVisualStyleBackColor = true;
        btnPoliz.Click += btnPoliz_Click;
        // 
        // btnRun
        // 
        btnRun.Location = new System.Drawing.Point(337, 182);
        btnRun.Name = "btnRun";
        btnRun.Size = new System.Drawing.Size(95, 32);
        btnRun.TabIndex = 5;
        btnRun.Text = "4. Run";
        btnRun.UseVisualStyleBackColor = true;
        btnRun.Click += btnRun_Click;
        // 
        // btnRunAll
        // 
        btnRunAll.Location = new System.Drawing.Point(337, 230);
        btnRunAll.Name = "btnRunAll";
        btnRunAll.Size = new System.Drawing.Size(95, 34);
        btnRunAll.TabIndex = 6;
        btnRunAll.Text = "Run All";
        btnRunAll.UseVisualStyleBackColor = true;
        btnRunAll.Click += btnRunAll_Click;
        // 
        // lstErrors
        // 
        lstErrors.FormattingEnabled = true;
        lstErrors.Location = new System.Drawing.Point(6, 22);
        lstErrors.Name = "lstErrors";
        lstErrors.Size = new System.Drawing.Size(419, 139);
        lstErrors.TabIndex = 7;
        // 
        // grpInput
        // 
        grpInput.Controls.Add(txtSourse);
        grpInput.Controls.Add(btnLoad);
        grpInput.Controls.Add(btnAnalyze);
        grpInput.Controls.Add(btnParse);
        grpInput.Controls.Add(btnPoliz);
        grpInput.Controls.Add(btnRun);
        grpInput.Controls.Add(btnRunAll);
        grpInput.Location = new System.Drawing.Point(12, 12);
        grpInput.Name = "grpInput";
        grpInput.Size = new System.Drawing.Size(438, 280);
        grpInput.TabIndex = 0;
        grpInput.TabStop = false;
        grpInput.Text = "Програма";
        // 
        // grpLex
        // 
        grpLex.Controls.Add(gridTokens);
        grpLex.Controls.Add(gridIdn);
        grpLex.Controls.Add(gridCon);
        grpLex.Location = new System.Drawing.Point(12, 298);
        grpLex.Name = "grpLex";
        grpLex.Size = new System.Drawing.Size(438, 432);
        grpLex.TabIndex = 1;
        grpLex.TabStop = false;
        grpLex.Text = "Лексичний аналіз";
        // 
        // grpSyntax
        // 
        grpSyntax.Controls.Add(gridParse);
        grpSyntax.Location = new System.Drawing.Point(456, 12);
        grpSyntax.Name = "grpSyntax";
        grpSyntax.Size = new System.Drawing.Size(389, 487);
        grpSyntax.TabIndex = 2;
        grpSyntax.TabStop = false;
        grpSyntax.Text = "Синтаксичний аналіз (МПА)";
        // 
        // grpPoliz
        // 
        grpPoliz.Controls.Add(txtPoliz);
        grpPoliz.Controls.Add(gridPoliz);
        grpPoliz.Location = new System.Drawing.Point(851, 12);
        grpPoliz.Name = "grpPoliz";
        grpPoliz.Size = new System.Drawing.Size(675, 487);
        grpPoliz.TabIndex = 3;
        grpPoliz.TabStop = false;
        grpPoliz.Text = "ПОЛІЗ";
        // 
        // grpRun
        // 
        grpRun.Controls.Add(txtInput);
        grpRun.Controls.Add(txtOutput);
        grpRun.Controls.Add(gridRun);
        grpRun.Location = new System.Drawing.Point(456, 505);
        grpRun.Name = "grpRun";
        grpRun.Size = new System.Drawing.Size(1070, 410);
        grpRun.TabIndex = 4;
        grpRun.TabStop = false;
        grpRun.Text = "Виконання";
        // 
        // grpErrors
        // 
        grpErrors.Controls.Add(lstErrors);
        grpErrors.Location = new System.Drawing.Point(12, 736);
        grpErrors.Name = "grpErrors";
        grpErrors.Size = new System.Drawing.Size(438, 179);
        grpErrors.TabIndex = 10;
        grpErrors.TabStop = false;
        grpErrors.Text = "Помилки та повідомлення";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1550, 925);
        Controls.Add(grpPoliz);
        Controls.Add(grpErrors);
        Controls.Add(grpSyntax);
        Controls.Add(grpLex);
        Controls.Add(grpInput);
        Controls.Add(grpRun);
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)gridTokens).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridIdn).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridCon).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridParse).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridPoliz).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridRun).EndInit();
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpLex.ResumeLayout(false);
        grpSyntax.ResumeLayout(false);
        grpPoliz.ResumeLayout(false);
        grpPoliz.PerformLayout();
        grpRun.ResumeLayout(false);
        grpRun.PerformLayout();
        grpErrors.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.ListBox lstErrors;
    
    private System.Windows.Forms.Button btnAnalyze;
    private System.Windows.Forms.Button btnLoad;
    private System.Windows.Forms.Button btnParse;
    private System.Windows.Forms.Button btnPoliz;
    private System.Windows.Forms.Button btnRun;
    private System.Windows.Forms.Button btnRunAll;

    private System.Windows.Forms.TextBox txtSourse;
    private System.Windows.Forms.TextBox txtPoliz;
    private System.Windows.Forms.TextBox txtInput;
    private System.Windows.Forms.TextBox txtOutput;
    
    private System.Windows.Forms.GroupBox grpInput;
    private System.Windows.Forms.GroupBox grpLex;
    private System.Windows.Forms.GroupBox grpSyntax;
    private System.Windows.Forms.GroupBox grpPoliz;
    private System.Windows.Forms.GroupBox grpRun;
    private System.Windows.Forms.GroupBox grpErrors;
    
    private System.Windows.Forms.DataGridView gridParse;
    private System.Windows.Forms.DataGridView gridTokens;
    private System.Windows.Forms.DataGridView gridIdn;
    private System.Windows.Forms.DataGridView gridCon;
    private System.Windows.Forms.DataGridView gridPoliz;
    private System.Windows.Forms.DataGridView gridRun;
    

    #endregion
}