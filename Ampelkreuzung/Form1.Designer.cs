using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Ampelkreuzung
{
    partial class Form1
    {
        private IContainer components = null;
        private PictureBox pbx_malbereich;
        private Button btn_taster;
        private Label lbl_status;
        private Timer tmr_game;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                if (theBitmap != null)
                {
                    theBitmap.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            pbx_malbereich = new PictureBox();
            btn_taster = new Button();
            lbl_status = new Label();
            tmr_game = new Timer(components);
            ((ISupportInitialize)pbx_malbereich).BeginInit();
            SuspendLayout();

            // pbx_malbereich
            pbx_malbereich.Location = new Point(0, 0);
            pbx_malbereich.Name = "pbx_malbereich";
            pbx_malbereich.Size = new Size(800, 500);
            pbx_malbereich.TabIndex = 0;
            pbx_malbereich.TabStop = false;
            pbx_malbereich.Paint += pbx_malbereich_Paint;

            // btn_taster
            btn_taster.Location = new Point(12, 512);
            btn_taster.Name = "btn_taster";
            btn_taster.Size = new Size(85, 25);
            btn_taster.TabIndex = 1;
            btn_taster.Text = "button1";
            btn_taster.UseVisualStyleBackColor = true;
            btn_taster.Click += btn_taster_Click;

            // lbl_status
            lbl_status.AutoSize = true;
            lbl_status.Location = new Point(110, 517);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(38, 15);
            lbl_status.TabIndex = 2;
            lbl_status.Text = "label1";

            // tmr_game
            tmr_game.Enabled = true;
            tmr_game.Interval = 30;
            tmr_game.Tick += tmr_game_Tick;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 548);
            Controls.Add(lbl_status);
            Controls.Add(btn_taster);
            Controls.Add(pbx_malbereich);
            Name = "Form1";
            Text = "Form1";
            ((ISupportInitialize)pbx_malbereich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
