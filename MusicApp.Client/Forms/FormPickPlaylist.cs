using System.Collections.Generic;
using System.Windows.Forms;
using MusicApp.Data.Models;

namespace MusicApp.Client
{
    public class FormPickPlaylist : Form
    {
        public int SelectedPlaylistId { get; private set; } = -1;
        private ListBox lst;

        public FormPickPlaylist(IEnumerable<Playlist> playlists)
        {
            Text = "Выберите плейлист";
            Size = new System.Drawing.Size(300, 280);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            lst = new ListBox { Dock = DockStyle.Fill };
            lst.DataSource = new List<Playlist>(playlists);
            lst.DisplayMember = "Name";
            lst.ValueMember = "Id";
            lst.DoubleClick += (s, e) => Pick();

            var btnOk = new Button
            {
                Text = "Выбрать",
                Dock = DockStyle.Bottom,
                Height = 34,
                BackColor = System.Drawing.Color.FromArgb(198, 239, 206)
            };
            btnOk.Click += (s, e) => Pick();

            Controls.Add(lst);
            Controls.Add(btnOk);
        }

        private void Pick()
        {
            if (lst.SelectedValue == null) return;
            SelectedPlaylistId = (int)lst.SelectedValue;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}