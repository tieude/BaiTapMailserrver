using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;

namespace Form1
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private string _selectedFilePath = string.Empty;

        private Label lblRecipient = null!;
        private TextBox txtRecipient = null!;
        private Label lblSubject = null!;
        private TextBox txtSubject = null!;
        private Label lblBody = null!;
        private TextBox txtBody = null!;
        private Label lblFileName = null!;
        private Button btnChonFile = null!;
        private Button btnBoChonFile = null!;
        private Button btnGui = null!;
        private Label lblStatus = null!;

        public Form1()
        {
            InitializeComponent();
            SetupCustomUI();
        }

        private int ScalePx(int px)
        {
            float scale = this.DeviceDpi / 96f;
            return (int)Math.Round(px * scale);
        }

        private void SetupCustomUI()
        {
            this.Text = "Gửi Email qua Python Mail Server";
            this.ClientSize = new Size(ScalePx(600), ScalePx(540));
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            int margin = ScalePx(24);
            int contentWidth = ScalePx(552);
            int y = ScalePx(18);

            lblRecipient = new Label
            {
                Text = "Email người nhận:",
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(24)),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            y += ScalePx(26);

            txtRecipient = new TextBox
            {
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(32)),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                PlaceholderText = "Nhập email người nhận (để trống nếu dùng RECEIVER_EMAIL trong .env)"
            };
            y += ScalePx(42);

            lblSubject = new Label
            {
                Text = "Tiêu đề:",
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(24)),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            y += ScalePx(26);

            txtSubject = new TextBox
            {
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(32)),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                PlaceholderText = "Nhập tiêu đề email (tùy chọn)"
            };
            y += ScalePx(42);

            lblBody = new Label
            {
                Text = "Nội dung cần gửi:",
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(24)),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };
            y += ScalePx(26);

            txtBody = new TextBox
            {
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(130)),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                AcceptsReturn = true,
                WordWrap = true,
                PlaceholderText = "Nhập nội dung văn bản cần gửi..."
            };
            y += ScalePx(142);

            lblFileName = new Label
            {
                Text = "File đính kèm: Không có (chỉ gửi nội dung)",
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(24)),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(51, 65, 85),
                AutoEllipsis = true
            };
            y += ScalePx(30);

            int chooseBtnWidth = ScalePx(200);
            int clearBtnWidth = ScalePx(120);
            int gap = ScalePx(12);
            int btnHeight = ScalePx(42);

            btnChonFile = new Button
            {
                Text = "Chọn file đính kèm",
                Location = new Point(margin, y),
                Size = new Size(chooseBtnWidth, btnHeight),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = Color.FromArgb(15, 23, 42),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnChonFile.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnChonFile.Click += BtnChonFile_Click;

            btnBoChonFile = new Button
            {
                Text = "Bỏ chọn",
                Location = new Point(margin + chooseBtnWidth + gap, y),
                Size = new Size(clearBtnWidth, btnHeight),
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = Color.FromArgb(185, 28, 28),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnBoChonFile.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnBoChonFile.Click += BtnBoChonFile_Click;

            int sendBtnX = margin + chooseBtnWidth + gap + clearBtnWidth + gap;
            int sendBtnWidth = contentWidth - (chooseBtnWidth + clearBtnWidth + gap * 2);

            btnGui = new Button
            {
                Text = "Gửi Email",
                Location = new Point(sendBtnX, y),
                Size = new Size(sendBtnWidth, btnHeight),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGui.FlatAppearance.BorderSize = 0;
            btnGui.Click += BtnGui_Click;
            y += ScalePx(54);

            lblStatus = new Label
            {
                Text = "Trạng thái: Sẵn sàng",
                Location = new Point(margin, y),
                Size = new Size(contentWidth, ScalePx(60)),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic)
            };

            this.Controls.Add(lblRecipient);
            this.Controls.Add(txtRecipient);
            this.Controls.Add(lblSubject);
            this.Controls.Add(txtSubject);
            this.Controls.Add(lblBody);
            this.Controls.Add(txtBody);
            this.Controls.Add(lblFileName);
            this.Controls.Add(btnChonFile);
            this.Controls.Add(btnBoChonFile);
            this.Controls.Add(btnGui);
            this.Controls.Add(lblStatus);
        }

        private void SetControlsEnabled(bool enabled)
        {
            txtRecipient.Enabled = enabled;
            txtSubject.Enabled = enabled;
            txtBody.Enabled = enabled;
            btnChonFile.Enabled = enabled;
            btnBoChonFile.Enabled = enabled && !string.IsNullOrEmpty(_selectedFilePath);
            btnGui.Enabled = enabled;
        }

        private void BtnChonFile_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file đính kèm để gửi";
                ofd.Filter = "Tất cả các file (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedFilePath = ofd.FileName;
                    long sizeKb = Math.Max(1, new FileInfo(_selectedFilePath).Length / 1024);
                    lblFileName.Text = $"File đính kèm: {Path.GetFileName(_selectedFilePath)} ({sizeKb:N0} KB)";
                    btnBoChonFile.Enabled = true;
                    lblStatus.Text = "Trạng thái: Đã chọn file đính kèm.";
                }
            }
        }

        private void BtnBoChonFile_Click(object? sender, EventArgs e)
        {
            _selectedFilePath = string.Empty;
            lblFileName.Text = "File đính kèm: Không có (chỉ gửi nội dung)";
            btnBoChonFile.Enabled = false;
            lblStatus.Text = "Trạng thái: Đã bỏ chọn file đính kèm.";
        }

        private async void BtnGui_Click(object? sender, EventArgs e)
        {
            string recipientEmail = txtRecipient.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = txtBody.Text.Trim();
            bool hasFile = !string.IsNullOrEmpty(_selectedFilePath) && File.Exists(_selectedFilePath);

            if (!string.IsNullOrEmpty(recipientEmail) && (!recipientEmail.Contains("@") || !recipientEmail.Contains(".")))
            {
                MessageBox.Show("Địa chỉ email người nhận không hợp lệ!", "Thông tin chưa đúng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRecipient.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(body) && !hasFile)
            {
                MessageBox.Show("Vui lòng nhập nội dung email hoặc chọn file đính kèm trước khi gửi!", "Thiếu nội dung", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBody.Focus();
                return;
            }

            SetControlsEnabled(false);
            string targetLabel = string.IsNullOrEmpty(recipientEmail) ? "email mặc định (.env)" : recipientEmail;
            lblStatus.Text = $"Trạng thái: Đang gửi email tới {targetLabel}...";

            try
            {
                using (var formData = new MultipartFormDataContent())
                {
                    formData.Add(new StringContent(recipientEmail), "to_email");
                    formData.Add(new StringContent(subject), "subject");
                    formData.Add(new StringContent(body), "body");

                    if (hasFile)
                    {
                        byte[] fileBytes = await File.ReadAllBytesAsync(_selectedFilePath);
                        var fileContent = new ByteArrayContent(fileBytes);
                        formData.Add(fileContent, "file", Path.GetFileName(_selectedFilePath));
                    }

                    HttpResponseMessage response = await _httpClient.PostAsync("http://127.0.0.1:5000/send-mail", formData);
                    string responseText = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        lblStatus.Text = $"Trạng thái: Đã gửi thành công tới {targetLabel}!";
                        MessageBox.Show($"Đã gửi email tới {targetLabel} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblStatus.Text = "Trạng thái: Lỗi từ Python server.";
                        MessageBox.Show($"Server trả về lỗi ({(int)response.StatusCode}):\n{responseText}", "Lỗi gửi mail", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Trạng thái: Không kết nối được tới Python server.";
                MessageBox.Show("Không thể kết nối tới Python server (http://127.0.0.1:5000):\n" + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetControlsEnabled(true);
            }
        }
    }
}
