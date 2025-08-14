namespace ProyectoFinalCiudadRutas
{
    partial class FrmRutas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cboFrom;
        private System.Windows.Forms.ComboBox cboTo;
        private System.Windows.Forms.Button btnDijkstra;
        private System.Windows.Forms.Button btnFloyd;
        private System.Windows.Forms.Button btnWarshall;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cboFrom = new System.Windows.Forms.ComboBox();
            this.cboTo = new System.Windows.Forms.ComboBox();
            this.btnDijkstra = new System.Windows.Forms.Button();
            this.btnFloyd = new System.Windows.Forms.Button();
            this.btnWarshall = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cboFrom
            // 
            this.cboFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFrom.FormattingEnabled = true;
            this.cboFrom.Location = new System.Drawing.Point(40, 38);
            this.cboFrom.Margin = new System.Windows.Forms.Padding(4);
            this.cboFrom.Name = "cboFrom";
            this.cboFrom.Size = new System.Drawing.Size(399, 33);
            this.cboFrom.TabIndex = 0;
            // 
            // cboTo
            // 
            this.cboTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTo.FormattingEnabled = true;
            this.cboTo.Location = new System.Drawing.Point(40, 92);
            this.cboTo.Margin = new System.Windows.Forms.Padding(4);
            this.cboTo.Name = "cboTo";
            this.cboTo.Size = new System.Drawing.Size(399, 33);
            this.cboTo.TabIndex = 1;
            // 
            // btnDijkstra
            // 
            this.btnDijkstra.Location = new System.Drawing.Point(40, 150);
            this.btnDijkstra.Margin = new System.Windows.Forms.Padding(4);
            this.btnDijkstra.Name = "btnDijkstra";
            this.btnDijkstra.Size = new System.Drawing.Size(200, 50);
            this.btnDijkstra.TabIndex = 2;
            this.btnDijkstra.Text = "Ruta más corta";
            this.btnDijkstra.UseVisualStyleBackColor = true;
            this.btnDijkstra.Click += new System.EventHandler(this.BtnDijkstra_Click);
            // 
            // btnFloyd
            // 
            this.btnFloyd.Location = new System.Drawing.Point(40, 225);
            this.btnFloyd.Margin = new System.Windows.Forms.Padding(4);
            this.btnFloyd.Name = "btnFloyd";
            this.btnFloyd.Size = new System.Drawing.Size(200, 50);
            this.btnFloyd.TabIndex = 3;
            this.btnFloyd.Text = "Todas las rutas";
            this.btnFloyd.UseVisualStyleBackColor = true;
            this.btnFloyd.Click += new System.EventHandler(this.BtnFloyd_Click);
            // 
            // btnWarshall
            // 
            this.btnWarshall.Location = new System.Drawing.Point(40, 300);
            this.btnWarshall.Margin = new System.Windows.Forms.Padding(4);
            this.btnWarshall.Name = "btnWarshall";
            this.btnWarshall.Size = new System.Drawing.Size(200, 50);
            this.btnWarshall.TabIndex = 4;
            this.btnWarshall.Text = "¿Hay camino?";
            this.btnWarshall.UseVisualStyleBackColor = true;
            this.btnWarshall.Click += new System.EventHandler(this.BtnWarshall_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ProyectoFinalCiudadRutas.Properties.Resources.mapa1;
            this.pictureBox1.Location = new System.Drawing.Point(582, 56);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1053, 1417);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // FrmRutas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1700, 1497);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.cboFrom);
            this.Controls.Add(this.cboTo);
            this.Controls.Add(this.btnDijkstra);
            this.Controls.Add(this.btnFloyd);
            this.Controls.Add(this.btnWarshall);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmRutas";
            this.Text = "Sistema de Rutas Inteligentes";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
