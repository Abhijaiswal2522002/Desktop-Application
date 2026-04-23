namespace Desktop_application
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtNote.Text))
            {
                lstNotes.Items.Add(txtNote.Text);
                txtNote.Clear();
            }
            else
            {
                MessageBox.Show("Please Enter Note");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lstNotes.SelectedItem != null)
            {
                lstNotes.Items.Remove(lstNotes.SelectedItem);

            }
            else
            {
                MessageBox.Show("Selected the note first");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            File.WriteAllLines("notes.txt", lstNotes.Items.Cast<string>());
            MessageBox.Show("Notes Saved");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (File.Exists("notes.txt")) 
            {
                lstNotes.Items.Clear();
                lstNotes.Items.AddRange(File.ReadAllLines("notes.txt"));
            }
            else
            {
                MessageBox.Show("No Saved Nots Found");
            }

        }

        private void txtNote_TextChanged(object sender, EventArgs e)
        {
            // optional (leave empty for now)
        }

        private void lstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotes.SelectedItem != null)
            {
                txtNote.Text = lstNotes.SelectedItem.ToString();
            }
        }
    }
}
