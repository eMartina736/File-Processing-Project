using System.Windows.Forms.Design;

namespace File_Processing_Progect
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string Filename;
        FileStream myfile;
        StreamReader sr;
        StreamWriter sw;
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void OpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog book = new OpenFileDialog();
            DialogResult result = book.ShowDialog();
            if (result == DialogResult.Cancel)
                return;
            Filename = book.FileName;
            myfile = new FileStream(Filename, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            sr = new StreamReader(myfile);
            sw = new StreamWriter(myfile);
            MessageBox.Show("File is opened");

            ReadBooks.Enabled = true;
            AddNewBook.Enabled = true;
            Search.Enabled = true;
            SqueezeFile.Enabled = true;
            DeleteRecord.Enabled = true;
            CloseFile.Enabled = true;
            ClearForm.Enabled = true;
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearForm_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox2.Text = textBox3.Text = null;
        }

        private void CloseFile_Click(object sender, EventArgs e)
        {
            sr.Close();
            sw.Close();
            myfile.Close();
            MessageBox.Show("File is Closed");
            ReadBooks.Enabled = false;
            AddNewBook.Enabled = false;
            Search.Enabled = false;
            SqueezeFile.Enabled = false;
            DeleteRecord.Enabled = false;
            CloseFile.Enabled = false;
            ClearForm.Enabled = false;
        }

        private void AddNewBook_Click(object sender, EventArgs e)
        {
            myfile.Seek(0, SeekOrigin.End);
            sr.DiscardBufferedData();
            string record = textBox1.Text + "," + textBox2.Text + "," + textBox3.Text;
            sw.WriteLine(record);
            sw.Flush();
            MessageBox.Show("New Book Added");
        }

        private void ReadBooks_Click(object sender, EventArgs e)
        {
            myfile.Seek(0, SeekOrigin.Begin);
            {
                string record = sr.ReadLine();
                string[] field;
                if (record != null)
                {
                    if (record[0] == '*')
                    {
                        return;
                    }
                    field = record.Split(',');
                    textBox1.Text = field[0];
                    textBox2.Text = field[1];
                    textBox3.Text = field[2];

                }
                else
                {
                    MessageBox.Show("File is empty");
                    ClearForm_Click(sender, e);
                }

            }
        }

        private void DeleteRecord_Click(object sender, EventArgs e)
        {
            myfile.Seek(0, SeekOrigin.Begin);
            myfile.Flush();
            sw.Flush();
            string record;
            string[] field;
            int counter = 0;
            while ((record = sr.ReadLine()) != null)
            {
                field = record.Split(',');
                if (field[0] == textBox1.Text)
                {
                    myfile.Seek(counter, SeekOrigin.Begin);
                    sw.WriteLine("*");
                    sw.Flush();
                    myfile.Flush();
                    MessageBox.Show("Record Deleted");

                }
                counter += record.Length + 2;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Search_Click(object sender, EventArgs e)
        {
            myfile.Seek(0, SeekOrigin.Begin);

            string record;
            string[] field;
            while ((record = sr.ReadLine()) != null)
            {
                field = record.Split(',');
                if (field[0] == textBox1.Text)
                {
                    textBox2.Text = field[1];
                    textBox3.Text = field[2];
                    return;
                }
            }
            MessageBox.Show("Record not found");
        }

        private void SqueezeFile_Click(object sender, EventArgs e)
        {
            string Line;
            myfile.Seek(0, SeekOrigin.Begin);
            FileStream SQF = new FileStream(Filename, FileMode.Create, FileAccess.Write);
            StreamWriter sqf = new StreamWriter(SQF);
            while ((Line = sr.ReadLine()) != null)
            {
                if (Line[0] != '*')
                {
                    sqf.WriteLine(Line);
                    sqf.Flush();
                }
            }
            sqf.Close();
            SQF.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

