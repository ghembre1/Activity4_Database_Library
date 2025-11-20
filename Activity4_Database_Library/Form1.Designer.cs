namespace Activity4_Database_Library
{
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
            label1 = new Label();
            label2 = new Label();
            txtBookTitle = new TextBox();
            txtBookAuthor = new TextBox();
            btnGetRecords = new Button();
            btnCreateRecord = new Button();
            listboxOutput = new ListBox();
            label3 = new Label();
            label4 = new Label();
            txtBoxGenre = new TextBox();
            txtBoxPages = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 28);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "Book Title";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(49, 60);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 1;
            label2.Text = "Book Author";
            // 
            // txtBookTitle
            // 
            txtBookTitle.Location = new Point(145, 20);
            txtBookTitle.Name = "txtBookTitle";
            txtBookTitle.Size = new Size(100, 23);
            txtBookTitle.TabIndex = 2;
            // 
            // txtBookAuthor
            // 
            txtBookAuthor.Location = new Point(145, 57);
            txtBookAuthor.Name = "txtBookAuthor";
            txtBookAuthor.Size = new Size(100, 23);
            txtBookAuthor.TabIndex = 3;
            // 
            // btnGetRecords
            // 
            btnGetRecords.Location = new Point(672, 383);
            btnGetRecords.Name = "btnGetRecords";
            btnGetRecords.Size = new Size(72, 58);
            btnGetRecords.TabIndex = 4;
            btnGetRecords.Text = "Get Records";
            btnGetRecords.UseVisualStyleBackColor = true;
            btnGetRecords.Click += btnGetRecords_Click;
            // 
            // btnCreateRecord
            // 
            btnCreateRecord.Location = new Point(145, 201);
            btnCreateRecord.Name = "btnCreateRecord";
            btnCreateRecord.Size = new Size(83, 46);
            btnCreateRecord.TabIndex = 5;
            btnCreateRecord.Text = "Create Records";
            btnCreateRecord.UseVisualStyleBackColor = true;
            btnCreateRecord.Click += btnCreateRecord_Click;
            // 
            // listboxOutput
            // 
            listboxOutput.FormattingEnabled = true;
            listboxOutput.ItemHeight = 15;
            listboxOutput.Location = new Point(507, 28);
            listboxOutput.Name = "listboxOutput";
            listboxOutput.Size = new Size(352, 349);
            listboxOutput.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(85, 100);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 7;
            label3.Text = "Genre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(85, 141);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 8;
            label4.Text = "Pages";
            // 
            // txtBoxGenre
            // 
            txtBoxGenre.Location = new Point(145, 97);
            txtBoxGenre.Name = "txtBoxGenre";
            txtBoxGenre.Size = new Size(100, 23);
            txtBoxGenre.TabIndex = 9;
            // 
            // txtBoxPages
            // 
            txtBoxPages.Location = new Point(145, 138);
            txtBoxPages.Name = "txtBoxPages";
            txtBoxPages.Size = new Size(100, 23);
            txtBoxPages.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(871, 480);
            Controls.Add(txtBoxPages);
            Controls.Add(txtBoxGenre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(listboxOutput);
            Controls.Add(btnCreateRecord);
            Controls.Add(btnGetRecords);
            Controls.Add(txtBookAuthor);
            Controls.Add(txtBookTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtBookTitle;
        private TextBox txtBookAuthor;
        private Button btnGetRecords;
        private Button btnCreateRecord;
        private ListBox listboxOutput;
        private Label label3;
        private Label label4;
        private TextBox txtBoxGenre;
        private TextBox txtBoxPages;
    }
}
