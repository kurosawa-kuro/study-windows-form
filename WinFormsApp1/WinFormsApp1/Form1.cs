using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        }

        private void btnLoadFiles_Click_1(object sender, EventArgs e)
        {
            string targetFolder = @"C:\Users\owner\Downloads\Video";

            if (!Directory.Exists(targetFolder))
            {
                MessageBox.Show("指定フォルダが存在しません。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] videoExtensions = new string[]
            {
                ".mp4", ".mov", ".avi", ".mkv", ".wmv", ".flv", ".webm", ".ts"
            };

            string[] files = Directory.GetFiles(targetFolder)
                                      .Where(f => videoExtensions.Contains(Path.GetExtension(f).ToLower()))
                                      .ToArray();

            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            dataGridView1.Columns.Add("FileName", "ファイル名");
            dataGridView1.Columns.Add("FileSize", "サイズ (KB)");

            var renameCol = new DataGridViewButtonColumn();
            renameCol.Name = "ActionRename";
            renameCol.HeaderText = "リネーム";
            renameCol.Text = "リネーム";
            renameCol.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(renameCol);

            var qqqCol = new DataGridViewButtonColumn();
            qqqCol.Name = "ActionMoveToQqq";
            qqqCol.HeaderText = "qqq移動";
            qqqCol.Text = "qqqへ移動";
            qqqCol.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(qqqCol);

            var deleteCol = new DataGridViewButtonColumn();
            deleteCol.Name = "ActionMoveToDelete";
            deleteCol.HeaderText = "削除候補";
            deleteCol.Text = "削除候補へ";
            deleteCol.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(deleteCol);

            foreach (var filePath in files)
            {
                FileInfo fi = new FileInfo(filePath);
                dataGridView1.Rows.Add(fi.FullName, (fi.Length / 1024.0).ToString("F2"));
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var grid = (DataGridView)sender;
            string fullPath = grid.Rows[e.RowIndex].Cells[0].Value.ToString();

            if (!File.Exists(fullPath))
            {
                MessageBox.Show("ファイルが見つかりません：" + fullPath);
                return;
            }

            string fileName = Path.GetFileName(fullPath);
            string dir = Path.GetDirectoryName(fullPath);
            string name = Path.GetFileNameWithoutExtension(fullPath);
            string ext = Path.GetExtension(fullPath);

            if (grid.Columns[e.ColumnIndex].Name == "ActionRename")
            {
                if (name.EndsWith(" ggg"))
                {
                    MessageBox.Show("すでにリネーム済みです。");
                    return;
                }

                string newName = name + " ggg" + ext;
                string newPath = Path.Combine(dir, newName);

                try
                {
                    File.Move(fullPath, newPath);
                    // 成功時は表示なし
                }
                catch (Exception ex)
                {
                    MessageBox.Show("リネーム失敗：" + ex.Message);
                }
            }
            else if (grid.Columns[e.ColumnIndex].Name == "ActionMoveToQqq")
            {
                string targetDir = @"C:\Users\owner\Downloads\Video\qqq";
                string destPath = Path.Combine(targetDir, fileName);

                try
                {
                    Directory.CreateDirectory(targetDir);
                    File.Move(fullPath, destPath);
                    // 成功時は表示なし
                }
                catch (Exception ex)
                {
                    MessageBox.Show("qqq移動失敗：" + ex.Message);
                }
            }
            else if (grid.Columns[e.ColumnIndex].Name == "ActionMoveToDelete")
            {
                string targetDir = @"C:\Users\owner\Downloads\Video_Local\delete";
                string destPath = Path.Combine(targetDir, fileName);

                try
                {
                    Directory.CreateDirectory(targetDir);
                    File.Move(fullPath, destPath);
                    // 成功時は表示なし
                }
                catch (Exception ex)
                {
                    MessageBox.Show("削除候補移動失敗：" + ex.Message);
                }
            }

            // 最新状態に更新
            btnLoadFiles_Click_1(null, null);
        }
    }
}
