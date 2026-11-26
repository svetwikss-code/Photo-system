namespace WinFormsApp4
{
    partial class Form1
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
            btnSelectPhoto = new Button();
            txtFilePath = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnSelectPhoto
            // 
            btnSelectPhoto.Location = new Point(60, 33);
            btnSelectPhoto.Name = "btnSelectPhoto";
            btnSelectPhoto.Size = new Size(152, 45);
            btnSelectPhoto.TabIndex = 0;
            btnSelectPhoto.Text = "Обрати фото";
            btnSelectPhoto.UseVisualStyleBackColor = true;
            btnSelectPhoto.Click += pictureBox1_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(20, 100);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(222, 23);
            txtFilePath.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(60, 158);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(330, 207);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(txtFilePath);
            Controls.Add(btnSelectPhoto);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSelectPhoto;
        private TextBox txtFilePath;
        private PictureBox pictureBox1;
    }
}
