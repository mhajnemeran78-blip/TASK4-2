namespace MainForm.cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void addAnimalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddForm frm = new AddForm();

            frm.ShowDialog();
        }

        private void viewSystemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewForm frm = new ViewForm();

            frm.MdiParent = this;

            frm.Show();
        }
    }
}
