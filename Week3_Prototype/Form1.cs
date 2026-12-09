 namespace Week3_Prototype;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        btnAdd.Click += btnAdd_Click;
        btnRemove.Click += btnRemove_Click;
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var name = txtName.Text.Trim();
        if (string.IsNullOrWhiteSpace(name) || name.Any(char.IsControl))
        {
            lblStatus.Text = "Enter a valid name before adding it.";
            txtName.Focus();
            return;
        }

        if (name.Length > 60)
        {
            lblStatus.Text = "Names must be 60 characters or fewer.";
            txtName.Focus();
            return;
        }

        lstQueue.Items.Add(name);
        txtName.Clear();
        lblStatus.Text = $"Added “{name}” to the queue.";
        txtName.Focus();
    }

    private void btnRemove_Click(object? sender, EventArgs e)
    {
        if (lstQueue.SelectedIndex < 0)
        {
            lblStatus.Text = "Select a name in the queue before removing it.";
            lstQueue.Focus();
            return;
        }

        var name = lstQueue.SelectedItem?.ToString() ?? string.Empty;
        var confirmation = MessageBox.Show(
            this,
            $"Remove “{name}” from the queue?",
            "Confirm removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            lblStatus.Text = "Removal canceled. The queue is unchanged.";
            return;
        }

        lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
        lblStatus.Text = $"Removed “{name}” from the queue.";
    }
}
