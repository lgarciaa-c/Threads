namespace Threads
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
            pcbColor = new PictureBox();
            btnIniciar = new Button();
            ((System.ComponentModel.ISupportInitialize)pcbColor).BeginInit();
            SuspendLayout();
            // 
            // pcbColor
            // 
            pcbColor.Location = new Point(39, 24);
            pcbColor.Name = "pcbColor";
            pcbColor.Size = new Size(221, 333);
            pcbColor.TabIndex = 0;
            pcbColor.TabStop = false;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(106, 386);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(75, 23);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "button1";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnIniciar);
            Controls.Add(pcbColor);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pcbColor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pcbColor;
        private Button btnIniciar;
    }
}
