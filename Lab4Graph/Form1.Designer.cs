namespace Lab6Graph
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
            pictureBox3D = new PictureBox();
            btnLoad3D = new Button();
            btnScalePlus = new Button();
            btnScaleMinus = new Button();
            btnRotX = new Button();
            btnRotY = new Button();
            btnRotZ = new Button();
            cmbProjection = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox3D).BeginInit();
            SuspendLayout();
            // 
            // pictureBox3D
            // 
            pictureBox3D.Location = new Point(1, 86);
            pictureBox3D.Name = "pictureBox3D";
            pictureBox3D.Size = new Size(797, 362);
            pictureBox3D.TabIndex = 0;
            pictureBox3D.TabStop = false;
            // 
            // btnLoad3D
            // 
            btnLoad3D.Location = new Point(127, 30);
            btnLoad3D.Name = "btnLoad3D";
            btnLoad3D.Size = new Size(94, 29);
            btnLoad3D.TabIndex = 1;
            btnLoad3D.Text = "Load";
            btnLoad3D.UseVisualStyleBackColor = true;
            btnLoad3D.Click += btnLoad3D_Click;
            // 
            // btnScalePlus
            // 
            btnScalePlus.Location = new Point(12, 12);
            btnScalePlus.Name = "btnScalePlus";
            btnScalePlus.Size = new Size(94, 29);
            btnScalePlus.TabIndex = 2;
            btnScalePlus.Text = "+ Масштаб";
            btnScalePlus.UseVisualStyleBackColor = true;
            btnScalePlus.Click += btnScalePlus_Click;
            // 
            // btnScaleMinus
            // 
            btnScaleMinus.Location = new Point(12, 52);
            btnScaleMinus.Name = "btnScaleMinus";
            btnScaleMinus.Size = new Size(94, 29);
            btnScaleMinus.TabIndex = 3;
            btnScaleMinus.Text = "- Масштаб";
            btnScaleMinus.UseVisualStyleBackColor = true;
            btnScaleMinus.Click += btnScaleMinus_Click;
            // 
            // btnRotX
            // 
            btnRotX.Location = new Point(458, 12);
            btnRotX.Name = "btnRotX";
            btnRotX.Size = new Size(94, 29);
            btnRotX.TabIndex = 4;
            btnRotX.Text = "Поворот X";
            btnRotX.UseVisualStyleBackColor = true;
            btnRotX.Click += btnRotX_Click;
            // 
            // btnRotY
            // 
            btnRotY.Location = new Point(577, 12);
            btnRotY.Name = "btnRotY";
            btnRotY.Size = new Size(94, 29);
            btnRotY.TabIndex = 5;
            btnRotY.Text = "Поворот Y";
            btnRotY.UseVisualStyleBackColor = true;
            btnRotY.Click += btnRotY_Click;
            // 
            // btnRotZ
            // 
            btnRotZ.Location = new Point(694, 12);
            btnRotZ.Name = "btnRotZ";
            btnRotZ.Size = new Size(94, 29);
            btnRotZ.TabIndex = 6;
            btnRotZ.Text = "Поворот Z";
            btnRotZ.UseVisualStyleBackColor = true;
            btnRotZ.Click += btnRotZ_Click;
            // 
            // cmbProjection
            // 
            cmbProjection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProjection.FormattingEnabled = true;
            cmbProjection.Items.AddRange(new object[] { "Ортогональна (Паралельна)", "Перспектива (Спостерігач в центрі)", "Перспектива (Площина в центрі)" });
            cmbProjection.Location = new Point(458, 52);
            cmbProjection.Name = "cmbProjection";
            cmbProjection.Size = new Size(151, 28);
            cmbProjection.TabIndex = 7;
            cmbProjection.SelectedIndexChanged += cmbProjection_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbProjection);
            Controls.Add(btnRotZ);
            Controls.Add(btnRotY);
            Controls.Add(btnRotX);
            Controls.Add(btnScaleMinus);
            Controls.Add(btnScalePlus);
            Controls.Add(btnLoad3D);
            Controls.Add(pictureBox3D);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox3D).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox3D;
        private Button btnLoad3D;
        private Button btnScalePlus;
        private Button btnScaleMinus;
        private Button btnRotX;
        private Button btnRotY;
        private Button btnRotZ;
        private ComboBox cmbProjection;
    }
}
