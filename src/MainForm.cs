using System.Security.Cryptography;

namespace KrixHash;

public partial class MainForm : Form
{
    private string? _filePath1;
    private string? _filePath2;
    private string? _hash1;
    private string? _hash2;

    public MainForm()
    {
        InitializeComponent();
        SetupDropZone(panel1, labelPath1, labelHash1, (path, hash) => { _filePath1 = path; _hash1 = hash; });
        SetupDropZone(panel2, labelPath2, labelHash2, (path, hash) => { _filePath2 = path; _hash2 = hash; });
    }

    private void SetupDropZone(Panel panel, Label pathLabel, Label hashLabel,
        Action<string?, string?> setPathAndHash)
    {
        panel.AllowDrop = true;
        panel.BorderStyle = BorderStyle.FixedSingle;
        panel.BackColor = Color.FromArgb(250, 250, 252);
        panel.DragEnter += (s, e) =>
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                e.Effect = DragDropEffects.Copy;
        };
        panel.DragDrop += (s, e) =>
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] paths && paths.Length > 0)
            {
                var path = paths[0];
                if (!File.Exists(path))
                {
                    MessageBox.Show($"文件不存在：{path}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                pathLabel.Text = path;
                pathLabel.ForeColor = Color.DarkSlateGray;
                try
                {
                    var computedHash = ComputeSha256(path);
                    hashLabel.Text = computedHash;
                    hashLabel.ForeColor = Color.DarkGreen;
                    setPathAndHash(path, computedHash);
                }
                catch (Exception ex)
                {
                    hashLabel.Text = "计算失败";
                    hashLabel.ForeColor = Color.DarkRed;
                    setPathAndHash(null, null);
                    MessageBox.Show($"计算哈希失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                UpdateCompareResult();
            }
        };
    }

    private static string ComputeSha256(string filePath)
    {
        using var sha = SHA256.Create();
        using var stream = File.OpenRead(filePath);
        var bytes = sha.ComputeHash(stream);
        return BitConverter.ToString(bytes).Replace("-", "", StringComparison.Ordinal).ToLowerInvariant();
    }

    private void UpdateCompareResult()
    {
        if (_hash1 == null || _hash2 == null)
        {
            labelResult.Text = "请将两个文件分别拖入上方区域";
            labelResult.ForeColor = Color.Gray;
            return;
        }
        if (string.Equals(_hash1, _hash2, StringComparison.OrdinalIgnoreCase))
        {
            labelResult.Text = "✓ 两个文件哈希一致";
            labelResult.ForeColor = Color.DarkGreen;
        }
        else
        {
            labelResult.Text = "✗ 两个文件哈希不一致";
            labelResult.ForeColor = Color.DarkRed;
        }
    }

    private void buttonClear_Click(object sender, EventArgs e)
    {
        _filePath1 = _filePath2 = _hash1 = _hash2 = null;
        labelPath1.Text = "将文件拖放到此处";
        labelPath2.Text = "将文件拖放到此处";
        labelHash1.Text = "";
        labelHash2.Text = "";
        labelPath1.ForeColor = labelPath2.ForeColor = Color.Gray;
        labelResult.Text = "请将两个文件分别拖入上方区域";
        labelResult.ForeColor = Color.Gray;
    }
}
