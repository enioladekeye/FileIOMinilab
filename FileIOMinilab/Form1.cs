using System.IO;

namespace FileIOMinilab
{
    
    public partial class Form1 : Form
    {
        public string FileName;

        public Form1()
        {
            InitializeComponent();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            File.WriteAllText( FileName + ".txt", txtMessage.Text);
            MessageBox.Show("File Saved"); //optional 
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (File.Exists(FileName + ".txt"))
            {
                txtMessage.Text = File.ReadAllText(FileName + ".txt");
            }
            else
            {
                MessageBox.Show("File does not exist."); //optional
            }


        }

        private void fileName_TextChanged(object sender, EventArgs e)
        {
                        FileName = fileName.Text;
        }
    }
}
