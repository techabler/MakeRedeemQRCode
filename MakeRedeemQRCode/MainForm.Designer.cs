namespace MakeRedeemQRCode
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtRedeemCode = new TextBox();
            btnMakeQR = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            picQRCode = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).BeginInit();
            SuspendLayout();
            // 
            // txtRedeemCode
            // 
            txtRedeemCode.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtRedeemCode.BorderStyle = BorderStyle.FixedSingle;
            txtRedeemCode.Location = new Point(5, 4);
            txtRedeemCode.Name = "txtRedeemCode";
            txtRedeemCode.Size = new Size(172, 23);
            txtRedeemCode.TabIndex = 0;
            // 
            // btnMakeQR
            // 
            btnMakeQR.FlatStyle = FlatStyle.Flat;
            btnMakeQR.Location = new Point(183, 0);
            btnMakeQR.Name = "btnMakeQR";
            btnMakeQR.Size = new Size(75, 29);
            btnMakeQR.TabIndex = 1;
            btnMakeQR.Text = "Make QR";
            btnMakeQR.UseVisualStyleBackColor = true;
            btnMakeQR.Click += btnMakeQR_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtRedeemCode);
            panel1.Controls.Add(btnMakeQR);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(261, 38);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Controls.Add(picQRCode);
            panel2.Location = new Point(17, 51);
            panel2.Name = "panel2";
            panel2.Size = new Size(253, 219);
            panel2.TabIndex = 3;
            // 
            // picQRCode
            // 
            picQRCode.BackColor = SystemColors.ButtonHighlight;
            picQRCode.Dock = DockStyle.Fill;
            picQRCode.Location = new Point(0, 0);
            picQRCode.Name = "picQRCode";
            picQRCode.Size = new Size(253, 219);
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
            picQRCode.TabIndex = 0;
            picQRCode.TabStop = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(287, 289);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "MainForm";
            Text = "Make QR for Redeem";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picQRCode).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtRedeemCode;
        private Button btnMakeQR;
        private Panel panel1;
        private Panel panel2;
        private PictureBox picQRCode;
    }
}
