using System;
using System.IO;
using System.Windows.Forms;

class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();

        Form form = new Form();
        form.Width = 500;
        form.Height = 400;

        ListBox files = new ListBox();
        files.Dock = DockStyle.Fill;
        form.Controls.Add(files);

        Button button = new Button();
        button.Text = "Open Folder.";
        button.Dock = DockStyle.Top;
        form.Controls.Add(button);

        button.Click += (s, e) =>
        {
            using FolderBrowserDialog dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                files.Items.Clear();
                files.Items.AddRange(Directory.GetFiles(dialog.SelectedPath));
            }
        };

        Application.Run(form);
    }
}
