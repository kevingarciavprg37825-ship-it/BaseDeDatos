/*
 * Created by SharpDevelop.
 * User: CC2_PC10
 * Date: 01/12/2026
 * Time: 07:35 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace BachedeDatos
{
	partial class Consultor
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.lblclave = new System.Windows.Forms.Label();
			this.txtclave = new System.Windows.Forms.TextBox();
			this.lblnombre = new System.Windows.Forms.Label();
			this.txtnombre = new System.Windows.Forms.TextBox();
			this.lblprecio = new System.Windows.Forms.Label();
			this.txtprecio = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// lblclave
			// 
			this.lblclave.Location = new System.Drawing.Point(12, 9);
			this.lblclave.Name = "lblclave";
			this.lblclave.Size = new System.Drawing.Size(136, 48);
			this.lblclave.TabIndex = 0;
			this.lblclave.Text = "clave:";
//			this.lblclave.Click += new System.EventHandler(this.Label1Click);
			// 
			// txtclave
			// 
			this.txtclave.Location = new System.Drawing.Point(177, 12);
			this.txtclave.Name = "txtclave";
			this.txtclave.Size = new System.Drawing.Size(176, 20);
			this.txtclave.TabIndex = 1;
//			this.txtclave.TextChanged += new System.EventHandler(this.TextBox1TextChanged);
			// 
			// lblnombre
			// 
			this.lblnombre.Location = new System.Drawing.Point(15, 57);
			this.lblnombre.Name = "lblnombre";
			this.lblnombre.Size = new System.Drawing.Size(132, 38);
			this.lblnombre.TabIndex = 2;
			this.lblnombre.Text = "nombre:";
//			this.lblnombre.Click += new System.EventHandler(this.LblnombreClick);
			// 
			// txtnombre
			// 
			this.txtnombre.Location = new System.Drawing.Point(177, 57);
			this.txtnombre.Name = "txtnombre";
			this.txtnombre.Size = new System.Drawing.Size(176, 20);
			this.txtnombre.TabIndex = 3;
//			this.txtnombre.TextChanged += new System.EventHandler(this.TextBox2TextChanged);
			// 
			// lblprecio
			// 
			this.lblprecio.Location = new System.Drawing.Point(15, 109);
			this.lblprecio.Name = "lblprecio";
			this.lblprecio.Size = new System.Drawing.Size(134, 39);
			this.lblprecio.TabIndex = 4;
			this.lblprecio.Text = "precio:";
			// 
			// txtprecio
			// 
			this.txtprecio.Location = new System.Drawing.Point(177, 109);
			this.txtprecio.Name = "txtprecio";
			this.txtprecio.Size = new System.Drawing.Size(176, 20);
			this.txtprecio.TabIndex = 5;
//			this.txtprecio.TextChanged += new System.EventHandler(this.TextBox3TextChanged);
			// 
			// Consultor
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Orchid;
			this.ClientSize = new System.Drawing.Size(379, 178);
			this.Controls.Add(this.txtprecio);
			this.Controls.Add(this.lblprecio);
			this.Controls.Add(this.txtnombre);
			this.Controls.Add(this.lblnombre);
			this.Controls.Add(this.txtclave);
			this.Controls.Add(this.lblclave);
			this.Name = "Consultor";
			this.Text = "Consultor";
//			this.Load += new System.EventHandler(this.ConsultorLoad);
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox txtprecio;
		private System.Windows.Forms.Label lblprecio;
		private System.Windows.Forms.TextBox txtnombre;
		private System.Windows.Forms.Label lblnombre;
		private System.Windows.Forms.TextBox txtclave;
		private System.Windows.Forms.Label lblclave;
	}
}
