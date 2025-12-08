namespace File_Processing_Progect
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            label1 = new Label();
            GotoNormalBookTracker = new Button();
            Exist = new Button();
            HelpSearch = new Button();
            textBox1 = new TextBox();
            GotoReligiousBookTracker = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.InactiveCaption;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(212, 49);
            label1.Name = "label1";
            label1.Size = new Size(602, 45);
            label1.TabIndex = 0;
            label1.Text = "Reading Progress Management System";
            // 
            // GotoNormalBookTracker
            // 
            GotoNormalBookTracker.BackColor = SystemColors.GradientActiveCaption;
            GotoNormalBookTracker.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            GotoNormalBookTracker.Location = new Point(582, 270);
            GotoNormalBookTracker.Name = "GotoNormalBookTracker";
            GotoNormalBookTracker.Size = new Size(327, 106);
            GotoNormalBookTracker.TabIndex = 1;
            GotoNormalBookTracker.Text = "Go to Normal Book Tracker";
            GotoNormalBookTracker.UseVisualStyleBackColor = false;
            GotoNormalBookTracker.Click += GotoNormalBookTracker_Click;
            // 
            // Exist
            // 
            Exist.BackColor = SystemColors.GradientActiveCaption;
            Exist.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Exist.Location = new Point(901, 428);
            Exist.Name = "Exist";
            Exist.Size = new Size(112, 50);
            Exist.TabIndex = 2;
            Exist.Text = "Exist";
            Exist.UseVisualStyleBackColor = false;
            Exist.Click += Exist_Click;
            // 
            // HelpSearch
            // 
            HelpSearch.BackColor = SystemColors.GradientActiveCaption;
            HelpSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            HelpSearch.Location = new Point(96, 167);
            HelpSearch.Name = "HelpSearch";
            HelpSearch.Size = new Size(149, 48);
            HelpSearch.TabIndex = 3;
            HelpSearch.Text = "Help Search";
            HelpSearch.UseVisualStyleBackColor = false;
            HelpSearch.Click += HelpSearch_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(328, 184);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(463, 31);
            textBox1.TabIndex = 4;
            // 
            // GotoReligiousBookTracker
            // 
            GotoReligiousBookTracker.BackColor = SystemColors.GradientActiveCaption;
            GotoReligiousBookTracker.Font = new Font("Segoe UI Black", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            GotoReligiousBookTracker.Location = new Point(46, 270);
            GotoReligiousBookTracker.Name = "GotoReligiousBookTracker";
            GotoReligiousBookTracker.Size = new Size(282, 95);
            GotoReligiousBookTracker.TabIndex = 5;
            GotoReligiousBookTracker.Text = "Go to Religious Book Tracker";
            GotoReligiousBookTracker.UseVisualStyleBackColor = false;
            GotoReligiousBookTracker.Click += GotoReligiousBookTracker_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1102, 494);
            Controls.Add(GotoReligiousBookTracker);
            Controls.Add(textBox1);
            Controls.Add(HelpSearch);
            Controls.Add(Exist);
            Controls.Add(GotoNormalBookTracker);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Name = "Form2";
            Text = "Main Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button GotoNormalBookTracker;
        private Button Exist;
        private Button HelpSearch;
        private TextBox textBox1;
        private Button GotoReligiousBookTracker;
    }
}