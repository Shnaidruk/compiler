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
        ((System.ComponentModel.ISupportInitialize)gridTokens).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridIdn).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridCon).BeginInit();
        SuspendLayout();
        // 
        // txtSourse
        // 
        txtSourse.Location = new System.Drawing.Point(44, 33);
        txtSourse.Multiline = true;
        txtSourse.Name = "txtSourse";
        txtSourse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtSourse.Size = new System.Drawing.Size(440, 116);
        txtSourse.TabIndex = 0;
        // 
        // gridTokens
        // 
        gridTokens.AllowUserToAddRows = false;
        gridTokens.AllowUserToDeleteRows = false;
        gridTokens.AllowUserToResizeColumns = false;
        gridTokens.AllowUserToResizeRows = false;
        gridTokens.Anchor = System.Windows.Forms.AnchorStyles.Left;
        gridTokens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridTokens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridTokens.Location = new System.Drawing.Point(44, 221);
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
        gridIdn.Location = new System.Drawing.Point(422, 374);
        gridIdn.Name = "gridIdn";
        gridIdn.Size = new System.Drawing.Size(201, 147);
        gridIdn.TabIndex = 3;
        gridIdn.Text = "dataGridView2";
        // 
        // gridCon
        // 
        gridCon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
        gridCon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridCon.Location = new System.Drawing.Point(422, 221);
        gridCon.Name = "gridCon";
        gridCon.Size = new System.Drawing.Size(201, 126);
        gridCon.TabIndex = 4;
        gridCon.Text = "dataGridView3";
        // 
        // btnAnalyze
        // 
        btnAnalyze.Location = new System.Drawing.Point(515, 33);
        btnAnalyze.Name = "btnAnalyze";
        btnAnalyze.Size = new System.Drawing.Size(108, 48);
        btnAnalyze.TabIndex = 5;
        btnAnalyze.Text = "Analyze";
        btnAnalyze.UseVisualStyleBackColor = true;
        btnAnalyze.Click += btnAnalyze_Click;
        // 
        // btnLoad
        // 
        btnLoad.Location = new System.Drawing.Point(515, 101);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new System.Drawing.Size(108, 48);
        btnLoad.TabIndex = 6;
        btnLoad.Text = "Load from File";
        btnLoad.UseVisualStyleBackColor = true;
        btnLoad.Click += btnLoad_Click;
        // 
        // lstErrors
        // 
        lstErrors.FormattingEnabled = true;
        lstErrors.Location = new System.Drawing.Point(44, 164);
        lstErrors.Name = "lstErrors";
        lstErrors.Size = new System.Drawing.Size(579, 34);
        lstErrors.TabIndex = 7;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(654, 559);
        Controls.Add(lstErrors);
        Controls.Add(btnLoad);
        Controls.Add(btnAnalyze);
        Controls.Add(gridCon);
        Controls.Add(gridIdn);
        Controls.Add(gridTokens);
        Controls.Add(txtSourse);
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)gridTokens).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridIdn).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridCon).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ListBox lstErrors;
    private System.Windows.Forms.DataGridView gridTokens;
    private System.Windows.Forms.DataGridView gridIdn;
    private System.Windows.Forms.DataGridView gridCon;
    private System.Windows.Forms.Button btnAnalyze;
    private System.Windows.Forms.Button btnLoad;

    private System.Windows.Forms.TextBox txtSourse;

    #endregion
}