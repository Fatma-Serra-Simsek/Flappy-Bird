namespace KusOyunu
{
    partial class FlappyBird
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlappyBird));
            this.skorText = new System.Windows.Forms.Label();
            this.time = new System.Windows.Forms.Timer(this.components);
            this.zemin = new System.Windows.Forms.PictureBox();
            this.altBoru4 = new System.Windows.Forms.PictureBox();
            this.altBoru5 = new System.Windows.Forms.PictureBox();
            this.altBoru3 = new System.Windows.Forms.PictureBox();
            this.üstBoru4 = new System.Windows.Forms.PictureBox();
            this.üstBoru5 = new System.Windows.Forms.PictureBox();
            this.üstBoru3 = new System.Windows.Forms.PictureBox();
            this.üstBoru2 = new System.Windows.Forms.PictureBox();
            this.üstBoru = new System.Windows.Forms.PictureBox();
            this.altBoru = new System.Windows.Forms.PictureBox();
            this.bird = new System.Windows.Forms.PictureBox();
            this.altBoru2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.zemin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bird)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru2)).BeginInit();
            this.SuspendLayout();
            // 
            // skorText
            // 
            this.skorText.AutoSize = true;
            this.skorText.Location = new System.Drawing.Point(0, 0);
            this.skorText.Name = "skorText";
            this.skorText.Size = new System.Drawing.Size(56, 16);
            this.skorText.TabIndex = 4;
            this.skorText.Text = "Score: 0";
            // 
            // time
            // 
            this.time.Enabled = true;
            this.time.Interval = 20;
            this.time.Tick += new System.EventHandler(this.time_Tick);
            // 
            // zemin
            // 
            this.zemin.BackColor = System.Drawing.Color.Transparent;
            this.zemin.Image = ((System.Drawing.Image)(resources.GetObject("zemin.Image")));
            this.zemin.Location = new System.Drawing.Point(-1, 404);
            this.zemin.Name = "zemin";
            this.zemin.Size = new System.Drawing.Size(1212, 300);
            this.zemin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.zemin.TabIndex = 2;
            this.zemin.TabStop = false;
            // 
            // altBoru4
            // 
            this.altBoru4.BackColor = System.Drawing.Color.Transparent;
            this.altBoru4.Image = global::KusOyunu.Properties.Resources.pipe;
            this.altBoru4.Location = new System.Drawing.Point(908, 315);
            this.altBoru4.Name = "altBoru4";
            this.altBoru4.Size = new System.Drawing.Size(60, 200);
            this.altBoru4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.altBoru4.TabIndex = 13;
            this.altBoru4.TabStop = false;
            // 
            // altBoru5
            // 
            this.altBoru5.BackColor = System.Drawing.Color.Transparent;
            this.altBoru5.Image = global::KusOyunu.Properties.Resources.pipe;
            this.altBoru5.Location = new System.Drawing.Point(1111, 235);
            this.altBoru5.Name = "altBoru5";
            this.altBoru5.Size = new System.Drawing.Size(60, 200);
            this.altBoru5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.altBoru5.TabIndex = 12;
            this.altBoru5.TabStop = false;
            // 
            // altBoru3
            // 
            this.altBoru3.BackColor = System.Drawing.Color.Transparent;
            this.altBoru3.Image = global::KusOyunu.Properties.Resources.pipe;
            this.altBoru3.Location = new System.Drawing.Point(695, 275);
            this.altBoru3.Name = "altBoru3";
            this.altBoru3.Size = new System.Drawing.Size(60, 200);
            this.altBoru3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.altBoru3.TabIndex = 11;
            this.altBoru3.TabStop = false;
            // 
            // üstBoru4
            // 
            this.üstBoru4.BackColor = System.Drawing.Color.Transparent;
            this.üstBoru4.Image = global::KusOyunu.Properties.Resources.pipedown;
            this.üstBoru4.Location = new System.Drawing.Point(908, 0);
            this.üstBoru4.Name = "üstBoru4";
            this.üstBoru4.Size = new System.Drawing.Size(60, 233);
            this.üstBoru4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.üstBoru4.TabIndex = 9;
            this.üstBoru4.TabStop = false;
            // 
            // üstBoru5
            // 
            this.üstBoru5.BackColor = System.Drawing.Color.Transparent;
            this.üstBoru5.Image = global::KusOyunu.Properties.Resources.pipedown;
            this.üstBoru5.Location = new System.Drawing.Point(1111, -83);
            this.üstBoru5.Name = "üstBoru5";
            this.üstBoru5.Size = new System.Drawing.Size(60, 200);
            this.üstBoru5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.üstBoru5.TabIndex = 8;
            this.üstBoru5.TabStop = false;
            // 
            // üstBoru3
            // 
            this.üstBoru3.BackColor = System.Drawing.Color.Transparent;
            this.üstBoru3.Image = global::KusOyunu.Properties.Resources.pipedown;
            this.üstBoru3.Location = new System.Drawing.Point(695, -40);
            this.üstBoru3.Name = "üstBoru3";
            this.üstBoru3.Size = new System.Drawing.Size(60, 217);
            this.üstBoru3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.üstBoru3.TabIndex = 6;
            this.üstBoru3.TabStop = false;
            // 
            // üstBoru2
            // 
            this.üstBoru2.BackColor = System.Drawing.Color.Transparent;
            this.üstBoru2.Image = global::KusOyunu.Properties.Resources.pipedown;
            this.üstBoru2.Location = new System.Drawing.Point(470, -40);
            this.üstBoru2.Name = "üstBoru2";
            this.üstBoru2.Size = new System.Drawing.Size(60, 157);
            this.üstBoru2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.üstBoru2.TabIndex = 5;
            this.üstBoru2.TabStop = false;
            // 
            // üstBoru
            // 
            this.üstBoru.BackColor = System.Drawing.Color.Transparent;
            this.üstBoru.Image = ((System.Drawing.Image)(resources.GetObject("üstBoru.Image")));
            this.üstBoru.Location = new System.Drawing.Point(238, -38);
            this.üstBoru.Name = "üstBoru";
            this.üstBoru.Size = new System.Drawing.Size(60, 200);
            this.üstBoru.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.üstBoru.TabIndex = 3;
            this.üstBoru.TabStop = false;
            // 
            // altBoru
            // 
            this.altBoru.BackColor = System.Drawing.Color.Transparent;
            this.altBoru.Image = ((System.Drawing.Image)(resources.GetObject("altBoru.Image")));
            this.altBoru.Location = new System.Drawing.Point(238, 247);
            this.altBoru.Name = "altBoru";
            this.altBoru.Size = new System.Drawing.Size(60, 200);
            this.altBoru.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.altBoru.TabIndex = 1;
            this.altBoru.TabStop = false;
            // 
            // bird
            // 
            this.bird.BackColor = System.Drawing.Color.Transparent;
            this.bird.Image = ((System.Drawing.Image)(resources.GetObject("bird.Image")));
            this.bird.Location = new System.Drawing.Point(68, 181);
            this.bird.Name = "bird";
            this.bird.Size = new System.Drawing.Size(60, 60);
            this.bird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bird.TabIndex = 0;
            this.bird.TabStop = false;
            // 
            // altBoru2
            // 
            this.altBoru2.BackColor = System.Drawing.Color.Transparent;
            this.altBoru2.Image = global::KusOyunu.Properties.Resources.pipe;
            this.altBoru2.Location = new System.Drawing.Point(470, 221);
            this.altBoru2.Name = "altBoru2";
            this.altBoru2.Size = new System.Drawing.Size(60, 200);
            this.altBoru2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.altBoru2.TabIndex = 10;
            this.altBoru2.TabStop = false;
            // 
            // FlappyBird
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1206, 433);
            this.Controls.Add(this.zemin);
            this.Controls.Add(this.altBoru4);
            this.Controls.Add(this.altBoru5);
            this.Controls.Add(this.altBoru3);
            this.Controls.Add(this.üstBoru4);
            this.Controls.Add(this.üstBoru5);
            this.Controls.Add(this.üstBoru3);
            this.Controls.Add(this.üstBoru2);
            this.Controls.Add(this.skorText);
            this.Controls.Add(this.üstBoru);
            this.Controls.Add(this.altBoru);
            this.Controls.Add(this.bird);
            this.Controls.Add(this.altBoru2);
            this.Name = "FlappyBird";
            this.Text = "Flappy Bird";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gamekeyisdown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.gamekeyisup);
            ((System.ComponentModel.ISupportInitialize)(this.zemin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.üstBoru)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bird)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.altBoru2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox bird;
        private System.Windows.Forms.PictureBox altBoru;
        private System.Windows.Forms.PictureBox zemin;
        private System.Windows.Forms.PictureBox üstBoru;
        private System.Windows.Forms.Label skorText;
        private System.Windows.Forms.Timer time;
        private System.Windows.Forms.PictureBox üstBoru2;
        private System.Windows.Forms.PictureBox üstBoru3;
        private System.Windows.Forms.PictureBox üstBoru5;
        private System.Windows.Forms.PictureBox üstBoru4;
        private System.Windows.Forms.PictureBox altBoru2;
        private System.Windows.Forms.PictureBox altBoru3;
        private System.Windows.Forms.PictureBox altBoru5;
        private System.Windows.Forms.PictureBox altBoru4;
    }
}