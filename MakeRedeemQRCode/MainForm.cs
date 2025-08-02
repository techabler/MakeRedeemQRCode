using QRCoder;
using System;

namespace MakeRedeemQRCode
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnMakeQR_Click(object sender, EventArgs e)
        {
            string redeemCode = txtRedeemCode.Text.Trim();

            if (redeemCode != "")
            {
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(redeemCode, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrCodeImage = qrCode.GetGraphic(20);

                // 현재 시간 기반 파일명 생성 (예: redeem_20250802_231500.png)
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string fileName = $"redeem_{timestamp}.png";

                // 저장
                qrCodeImage.Save(fileName, System.Drawing.Imaging.ImageFormat.Png);

                picQRCode.Image = qrCodeImage;
            }
        }
    }
}
