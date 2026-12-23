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
        gridTokens = new System.Windows.Forms.DataGridView();
        gridIdn = new System.Windows.Forms.DataGridView();
        gridCon = new System.Windows.Forms.DataGridView();
        btnAnalyze = new System.Windows.Forms.Button();
        btnLoad = new System.Windows.Forms.Button();
        lstErrors = new System.Windows.Forms.ListBox();
        grpInput = new System.Windows.Forms.GroupBox();
        btnParse = new System.Windows.Forms.Button();
        btnRunAll = new System.Windows.Forms.Button();
        grpLex = new System.Windows.Forms.GroupBox();
        grpSyntax = new System.Windows.Forms.GroupBox();
        gridParse = new System.Windows.Forms.DataGridView();
        grpErrors = new System.Windows.Forms.GroupBox();
        ((System.ComponentModel.ISupportInitialize)gridTokens).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridIdn).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridCon).BeginInit();
        grpInput.SuspendLayout();
        grpLex.SuspendLayout();
        grpSyntax.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridParse).BeginInit();
        grpErrors.SuspendLayout();
        SuspendLayout();
        // 
        // txtSourse
        // 
        txtSourse.Location = new System.Drawing.Point(44, 33);
        txtSourse.Multiline = true;
        txtSourse.Name = "txtSourse";
        txtSourse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtSourse.Size = new System.Drawing.Size(440, 191);
        txtSourse.TabIndex = 0;
        // 
        // gridTokens
        // 
        gridTokens.AllowUserToAddRows = false;
        gridTokens.AllowUserToDeleteRows = false;
        gridTokens.AllowUserToResizeColumns = false;
        gridTokens.AllowUserToResizeRows = false;
        gridTokens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridTokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridTokens.Location = new System.Drawing.Point(44, 38);
        gridTokens.Name = "gridTokens";
        gridTokens.ReadOnly = true;
        gridTokens.Size = new System.Drawing.Size(354, 300);
        gridTokens.TabIndex = 2;
        gridTokens.Text = "dataGridView1";
        // 
        // gridIdn
        // 
        gridIdn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridIdn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridIdn.Location = new System.Drawing.Point(432, 191);
        gridIdn.Name = "gridIdn";
        gridIdn.Size = new System.Drawing.Size(201, 147);
        gridIdn.TabIndex = 3;
        gridIdn.Text = "dataGridView2";
        // 
        // gridCon
        // 
        gridCon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridCon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridCon.Location = new System.Drawing.Point(432, 38);
        gridCon.Name = "gridCon";
        gridCon.Size = new System.Drawing.Size(201, 126);
        gridCon.TabIndex = 4;
        gridCon.Text = "dataGridView3";
        // 
        // btnAnalyze
        // 
        btnAnalyze.Location = new System.Drawing.Point(515, 82);
        btnAnalyze.Name = "btnAnalyze";
        btnAnalyze.Size = new System.Drawing.Size(108, 34);
        btnAnalyze.TabIndex = 5;
        btnAnalyze.Text = "1. Scanner";
        btnAnalyze.UseVisualStyleBackColor = true;
        btnAnalyze.Click += btnAnalyze_Click;
        // 
        // btnLoad
        // 
        btnLoad.Location = new System.Drawing.Point(515, 33);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new System.Drawing.Size(108, 34);
        btnLoad.TabIndex = 6;
        btnLoad.Text = "Load from File";
        btnLoad.UseVisualStyleBackColor = true;
        btnLoad.Click += btnLoad_Click;
        // 
        // lstErrors
        // 
        lstErrors.FormattingEnabled = true;
        lstErrors.Location = new System.Drawing.Point(6, 22);
        lstErrors.Name = "lstErrors";
        lstErrors.Size = new System.Drawing.Size(644, 94);
        lstErrors.TabIndex = 7;
        // 
        // grpInput
        // 
        grpInput.Controls.Add(txtSourse);
        grpInput.Controls.Add(btnLoad);
        grpInput.Controls.Add(btnAnalyze);
        grpInput.Controls.Add(btnParse);
        grpInput.Controls.Add(btnRunAll);
        grpInput.Location = new System.Drawing.Point(12, 12);
        grpInput.Name = "grpInput";
        grpInput.Size = new System.Drawing.Size(656, 254);
        grpInput.TabIndex = 0;
        grpInput.TabStop = false;
        grpInput.Text = "Програма";
        // 
        // btnParse
        // 
        btnParse.Location = new System.Drawing.Point(515, 133);
        btnParse.Name = "btnParse";
        btnParse.Size = new System.Drawing.Size(108, 34);
        btnParse.TabIndex = 3;
        btnParse.Text = "2. Parser";
        btnParse.UseVisualStyleBackColor = true;
        btnParse.Click += btnParse_Click;
        // 
        // btnRunAll
        // 
        btnRunAll.Location = new System.Drawing.Point(515, 190);
        btnRunAll.Name = "btnRunAll";
        btnRunAll.Size = new System.Drawing.Size(108, 34);
        btnRunAll.TabIndex = 6;
        btnRunAll.Text = "Run All";
        btnRunAll.UseVisualStyleBackColor = true;
        btnRunAll.Click += btnRunAll_Click;
        // 
        // grpLex
        // 
        grpLex.Controls.Add(gridTokens);
        grpLex.Controls.Add(gridIdn);
        grpLex.Controls.Add(gridCon);
        grpLex.Location = new System.Drawing.Point(12, 272);
        grpLex.Name = "grpLex";
        grpLex.Size = new System.Drawing.Size(656, 387);
        grpLex.TabIndex = 1;
        grpLex.TabStop = false;
        grpLex.Text = "Лексичний аналіз";
        // 
        // grpSyntax
        // 
        grpSyntax.Controls.Add(gridParse);
        grpSyntax.Location = new System.Drawing.Point(674, 12);
        grpSyntax.Name = "grpSyntax";
        grpSyntax.Size = new System.Drawing.Size(457, 802);
        grpSyntax.TabIndex = 2;
        grpSyntax.TabStop = false;
        grpSyntax.Text = "Синтаксичний аналіз (МПА)";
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
        gridParse.Size = new System.Drawing.Size(437, 774);
        gridParse.TabIndex = 0;
        // 
        // grpErrors
        // 
        grpErrors.Controls.Add(lstErrors);
        grpErrors.Location = new System.Drawing.Point(12, 684);
        grpErrors.Name = "grpErrors";
        grpErrors.Size = new System.Drawing.Size(656, 130);
        grpErrors.TabIndex = 10;
        grpErrors.TabStop = false;
        grpErrors.Text = "Помилки та повідомлення";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1139, 828);
        Controls.Add(grpErrors);
        Controls.Add(grpSyntax);
        Controls.Add(grpLex);
        Controls.Add(grpInput);
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)gridTokens).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridIdn).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridCon).EndInit();
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpLex.ResumeLayout(false);
        grpSyntax.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridParse).EndInit();
        grpErrors.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.ListBox lstErrors;
    private System.Windows.Forms.DataGridView gridTokens;
    private System.Windows.Forms.DataGridView gridIdn;
    private System.Windows.Forms.DataGridView gridCon;
    private System.Windows.Forms.Button btnAnalyze;
    private System.Windows.Forms.Button btnLoad;

    private System.Windows.Forms.TextBox txtSourse;
    
    private System.Windows.Forms.GroupBox grpInput;
    private System.Windows.Forms.GroupBox grpLex;
    private System.Windows.Forms.GroupBox grpSyntax;
    private System.Windows.Forms.Button btnParse;
    private System.Windows.Forms.Button btnRunAll;
    private System.Windows.Forms.DataGridView gridParse;
    private System.Windows.Forms.GroupBox grpErrors;

    #endregion
}