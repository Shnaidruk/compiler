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
        textBox1 = new System.Windows.Forms.TextBox();
        textBox2 = new System.Windows.Forms.TextBox();
        dataGridView1 = new System.Windows.Forms.DataGridView();
        dataGridView2 = new System.Windows.Forms.DataGridView();
        dataGridView3 = new System.Windows.Forms.DataGridView();
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
        SuspendLayout();
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(44, 33);
        textBox1.Multiline = true;
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(595, 81);
        textBox1.TabIndex = 0;
        textBox1.TextChanged += textBox1_TextChanged;
        // 
        // textBox2
        // 
        textBox2.Location = new System.Drawing.Point(44, 169);
        textBox2.Name = "textBox2";
        textBox2.Size = new System.Drawing.Size(721, 23);
        textBox2.TabIndex = 1;
        // 
        // dataGridView1
        // 
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Location = new System.Drawing.Point(45, 223);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.Size = new System.Drawing.Size(719, 45);
        dataGridView1.TabIndex = 2;
        dataGridView1.Text = "dataGridView1";
        // 
        // dataGridView2
        // 
        dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView2.Location = new System.Drawing.Point(46, 299);
        dataGridView2.Name = "dataGridView2";
        dataGridView2.Size = new System.Drawing.Size(717, 40);
        dataGridView2.TabIndex = 3;
        dataGridView2.Text = "dataGridView2";
        // 
        // dataGridView3
        // 
        dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView3.Location = new System.Drawing.Point(48, 373);
        dataGridView3.Name = "dataGridView3";
        dataGridView3.Size = new System.Drawing.Size(714, 38);
        dataGridView3.TabIndex = 4;
        dataGridView3.Text = "dataGridView3";
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(674, 38);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(90, 27);
        button1.TabIndex = 5;
        button1.Text = "button1";
        button1.UseVisualStyleBackColor = true;
        // 
        // button2
        // 
        button2.Location = new System.Drawing.Point(674, 87);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(90, 27);
        button2.TabIndex = 6;
        button2.Text = "button2";
        button2.UseVisualStyleBackColor = true;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(dataGridView3);
        Controls.Add(dataGridView2);
        Controls.Add(dataGridView1);
        Controls.Add(textBox2);
        Controls.Add(textBox1);
        Text = "Form1";
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.TextBox textBox2;
    private System.Windows.Forms.DataGridView dataGridView1;
    private System.Windows.Forms.DataGridView dataGridView2;
    private System.Windows.Forms.DataGridView dataGridView3;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;

    private System.Windows.Forms.TextBox textBox1;

    #endregion
}