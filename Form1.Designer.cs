namespace File_Processing_Progect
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
            OpenFile = new Button();
            ReadBooks = new Button();
            AddNewBook = new Button();
            Exit = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            Search = new Button();
            BookName = new Label();
            TotalPages = new Label();
            LastPageRead = new Label();
            ClearForm = new Button();
            CloseFile = new Button();
            DeleteRecord = new Button();
            SqueezeFile = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(313, 32);
            label1.Name = "label1";
            label1.Size = new Size(449, 45);
            label1.TabIndex = 0;
            label1.Text = "Track Your Reading Journey ";
            label1.Click += label1_Click;
            // 
            // OpenFile
            // 
            OpenFile.BackColor = SystemColors.GradientActiveCaption;
            OpenFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            OpenFile.Location = new Point(48, 391);
            OpenFile.Name = "OpenFile";
            OpenFile.Size = new Size(112, 34);
            OpenFile.TabIndex = 4;
            OpenFile.Text = "Open File";
            OpenFile.UseVisualStyleBackColor = false;
            OpenFile.Click += OpenFile_Click;
            // 
            // ReadBooks
            // 
            ReadBooks.BackColor = SystemColors.GradientActiveCaption;
            ReadBooks.Enabled = false;
            ReadBooks.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ReadBooks.Location = new Point(219, 391);
            ReadBooks.Name = "ReadBooks";
            ReadBooks.Size = new Size(135, 34);
            ReadBooks.TabIndex = 5;
            ReadBooks.Text = "Read Books";
            ReadBooks.UseVisualStyleBackColor = false;
            ReadBooks.Click += ReadBooks_Click;
            // 
            // AddNewBook
            // 
            AddNewBook.BackColor = SystemColors.GradientActiveCaption;
            AddNewBook.Enabled = false;
            AddNewBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            AddNewBook.Location = new Point(428, 391);
            AddNewBook.Name = "AddNewBook";
            AddNewBook.Size = new Size(195, 34);
            AddNewBook.TabIndex = 6;
            AddNewBook.Text = "Add New Book";
            AddNewBook.UseVisualStyleBackColor = false;
            AddNewBook.Click += AddNewBook_Click;
            // 
            // Exit
            // 
            Exit.BackColor = SystemColors.GradientActiveCaption;
            Exit.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Exit.Location = new Point(873, 391);
            Exit.Name = "Exit";
            Exit.Size = new Size(112, 34);
            Exit.TabIndex = 7;
            Exit.Text = "Exist";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += Exit_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(260, 130);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(449, 34);
            textBox1.TabIndex = 8;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(260, 206);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(449, 31);
            textBox2.TabIndex = 9;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(260, 296);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(449, 31);
            textBox3.TabIndex = 10;
            // 
            // Search
            // 
            Search.BackColor = SystemColors.GradientActiveCaption;
            Search.Enabled = false;
            Search.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Search.Location = new Point(694, 391);
            Search.Name = "Search";
            Search.Size = new Size(112, 34);
            Search.TabIndex = 11;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = false;
            Search.Click += Search_Click;
            // 
            // BookName
            // 
            BookName.AutoSize = true;
            BookName.BackColor = SystemColors.GradientActiveCaption;
            BookName.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            BookName.Location = new Point(48, 133);
            BookName.Name = "BookName";
            BookName.Size = new Size(122, 28);
            BookName.TabIndex = 12;
            BookName.Text = "Book Name";
            // 
            // TotalPages
            // 
            TotalPages.AutoSize = true;
            TotalPages.BackColor = SystemColors.GradientActiveCaption;
            TotalPages.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            TotalPages.Location = new Point(48, 206);
            TotalPages.Name = "TotalPages";
            TotalPages.Size = new Size(124, 28);
            TotalPages.TabIndex = 13;
            TotalPages.Text = "Total Pages";
            // 
            // LastPageRead
            // 
            LastPageRead.AutoSize = true;
            LastPageRead.BackColor = SystemColors.GradientActiveCaption;
            LastPageRead.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LastPageRead.Location = new Point(46, 299);
            LastPageRead.Name = "LastPageRead";
            LastPageRead.Size = new Size(157, 28);
            LastPageRead.TabIndex = 14;
            LastPageRead.Text = "Last Page Read";
            // 
            // ClearForm
            // 
            ClearForm.BackColor = SystemColors.GradientActiveCaption;
            ClearForm.Enabled = false;
            ClearForm.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ClearForm.Location = new Point(835, 113);
            ClearForm.Name = "ClearForm";
            ClearForm.Size = new Size(150, 31);
            ClearForm.TabIndex = 17;
            ClearForm.Text = "Clear Form";
            ClearForm.UseVisualStyleBackColor = false;
            ClearForm.Click += ClearForm_Click;
            // 
            // CloseFile
            // 
            CloseFile.BackColor = SystemColors.GradientActiveCaption;
            CloseFile.Enabled = false;
            CloseFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            CloseFile.Location = new Point(835, 171);
            CloseFile.Name = "CloseFile";
            CloseFile.Size = new Size(150, 41);
            CloseFile.TabIndex = 18;
            CloseFile.Text = "Close File";
            CloseFile.UseVisualStyleBackColor = false;
            CloseFile.Click += CloseFile_Click;
            // 
            // DeleteRecord
            // 
            DeleteRecord.BackColor = SystemColors.GradientActiveCaption;
            DeleteRecord.Enabled = false;
            DeleteRecord.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            DeleteRecord.Location = new Point(825, 236);
            DeleteRecord.Name = "DeleteRecord";
            DeleteRecord.Size = new Size(160, 32);
            DeleteRecord.TabIndex = 19;
            DeleteRecord.Text = "Delete Record";
            DeleteRecord.UseVisualStyleBackColor = false;
            DeleteRecord.Click += DeleteRecord_Click;
            // 
            // SqueezeFile
            // 
            SqueezeFile.BackColor = SystemColors.GradientActiveCaption;
            SqueezeFile.Enabled = false;
            SqueezeFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            SqueezeFile.Location = new Point(835, 299);
            SqueezeFile.Name = "SqueezeFile";
            SqueezeFile.Size = new Size(150, 34);
            SqueezeFile.TabIndex = 20;
            SqueezeFile.Text = "Squeeze File";
            SqueezeFile.UseVisualStyleBackColor = false;
            SqueezeFile.Click += SqueezeFile_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1051, 478);
            Controls.Add(SqueezeFile);
            Controls.Add(DeleteRecord);
            Controls.Add(CloseFile);
            Controls.Add(ClearForm);
            Controls.Add(LastPageRead);
            Controls.Add(TotalPages);
            Controls.Add(BookName);
            Controls.Add(Search);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(Exit);
            Controls.Add(AddNewBook);
            Controls.Add(ReadBooks);
            Controls.Add(OpenFile);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button OpenFile;
        private Button ReadBooks;
        private Button AddNewBook;
        private Button Exit;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button Search;
        private Label BookName;
        private Label TotalPages;
        private Label LastPageRead;
        private Button ClearForm;
        private Button CloseFile;
        private Button DeleteRecord;
        private Button SqueezeFile;
    }
}
