namespace lab11_seccounter {
    partial class Form1 {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.reset_BTN = new System.Windows.Forms.Button();
            this.stop_BTN = new System.Windows.Forms.Button();
            this.start_BTN = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Window;
            this.label1.Font = new System.Drawing.Font("Stencil", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(38, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(402, 76);
            this.label1.TabIndex = 0;
            this.label1.Text = "00:00:00:00";
            // 
            // reset_BTN
            // 
            this.reset_BTN.BackColor = System.Drawing.Color.PaleTurquoise;
            this.reset_BTN.Font = new System.Drawing.Font("Stencil", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset_BTN.Location = new System.Drawing.Point(346, 181);
            this.reset_BTN.Name = "reset_BTN";
            this.reset_BTN.Size = new System.Drawing.Size(122, 49);
            this.reset_BTN.TabIndex = 1;
            this.reset_BTN.Text = "reset";
            this.reset_BTN.UseVisualStyleBackColor = false;
            this.reset_BTN.Click += new System.EventHandler(this.reset_BTN_Click);
            // 
            // stop_BTN
            // 
            this.stop_BTN.BackColor = System.Drawing.Color.LightCoral;
            this.stop_BTN.Font = new System.Drawing.Font("Stencil", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stop_BTN.Location = new System.Drawing.Point(180, 181);
            this.stop_BTN.Name = "stop_BTN";
            this.stop_BTN.Size = new System.Drawing.Size(122, 49);
            this.stop_BTN.TabIndex = 2;
            this.stop_BTN.Text = "stop";
            this.stop_BTN.UseVisualStyleBackColor = false;
            this.stop_BTN.Click += new System.EventHandler(this.stop_BTN_Click);
            // 
            // start_BTN
            // 
            this.start_BTN.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.start_BTN.Font = new System.Drawing.Font("Stencil", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.start_BTN.Location = new System.Drawing.Point(20, 181);
            this.start_BTN.Name = "start_BTN";
            this.start_BTN.Size = new System.Drawing.Size(122, 49);
            this.start_BTN.TabIndex = 3;
            this.start_BTN.Text = "start";
            this.start_BTN.UseVisualStyleBackColor = false;
            this.start_BTN.Click += new System.EventHandler(this.start_BTN_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(484, 261);
            this.Controls.Add(this.start_BTN);
            this.Controls.Add(this.stop_BTN);
            this.Controls.Add(this.reset_BTN);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button reset_BTN;
        private System.Windows.Forms.Button stop_BTN;
        private System.Windows.Forms.Button start_BTN;
        private System.Windows.Forms.Timer timer1;
    }
}

