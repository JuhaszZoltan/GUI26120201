namespace GUI26120201
{
    public partial class FrmListBox : Form
    {
        public FrmListBox()
        {
            InitializeComponent();
            btnNewItem.Click += BtnNewItem_Click;
            btnDeleteSelected.Click += BtnDeleteSelected_Click;
            btnDeleteAll.Click += BtnDeleteAll_Click;
        }

        private void BtnDeleteAll_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                caption: "figyelmeztetés",
                text: "ez a funkció MINDEN tételt törölni fog véglegesen!\nBiztosan ezt szeretnéd?",
                buttons: MessageBoxButtons.YesNoCancel,
                icon: MessageBoxIcon.Warning);

            if (result == DialogResult.Yes) lsxItems.Items.Clear();
        }

        private void BtnDeleteSelected_Click(object? sender, EventArgs e)
        {
            lsxItems.Items.Remove(lsxItems.SelectedItem);
        }

        private void BtnNewItem_Click(object? sender, EventArgs e)
        {
            lsxItems.Items.Add(txtInput.Text);
        }
    }
}
