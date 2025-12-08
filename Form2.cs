using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace File_Processing_Progect
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Exist_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GotoNormalBookTracker_Click(object sender, EventArgs e)
        {
            Form1 NormalBookTracker = new Form1();
            NormalBookTracker.Show();
        }

        private void GotoReligiousBookTracker_Click(object sender, EventArgs e)
        {
            Form3 ReligiousBookTracker = new Form3();
            ReligiousBookTracker.Show();
        }

       
            private void HelpSearch_Click(object sender, EventArgs e)
        {
            string SearchName = textBox1.Text.Trim();  
            if (SearchName == "")
            {
                MessageBox.Show("Please enter a book name.");
                return;
            }

            bool Normal = false;
            bool Religious = false;

          
            if (File.Exists("normalBooks"))
            {
                FileStream fs = new FileStream("normalBooks", FileMode.Open, FileAccess.Read);
                StreamReader sr = new StreamReader(fs);

                string Line;

                while ((Line = sr.ReadLine()) != null)
                {
                    if (Line.StartsWith(SearchName + ","))
                    {
                        Normal = true;
                        break;
                    }
                }

                sr.Close();
                fs.Close();
            }

            // Search in Religious Books File
            
            if (File.Exists("religiousBooks"))
            {
                FileStream fsRel = new FileStream("religiousBooks", FileMode.Open, FileAccess.Read);
                StreamReader srRel = new StreamReader(fsRel);

                string Line2;

                while ((Line2 = srRel.ReadLine()) != null)
                {
                    if (Line2.StartsWith(SearchName + ","))
                    {
                        Religious = true;
                        break;
                    }
                }

                srRel.Close();
                fsRel.Close();
            }

            // 📌 Show Results
         
            if (Normal == true && Religious == false)
            {
                MessageBox.Show("This book exists in: Normal Book Tracker");
            }
            else if (Normal == false && Religious == true)
            {
                MessageBox.Show("This book exists in: Religious Book Tracker");
            }
            else if (Normal == true && Religious == true)
            {
                MessageBox.Show("This book exists in BOTH trackers!");
            }
            else
            {
                MessageBox.Show("Book not found in any tracker.");
            }
        }

    }
}
     

