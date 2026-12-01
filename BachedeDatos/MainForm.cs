/*
 * Created by SharpDevelop.
 * User: CC2_PC10
 * Date: 01/12/2026
 * Time: 07:32 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BachedeDatos
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			string usuario, contraseña;
			usuario="Admin";
			contraseña="1234";
			if(textBox1.Text==usuario && textBox2.Text==contraseña)
			{
				MenuPrincipal m =new MenuPrincipal();
				m.Show();
				this.Hide();
			}
			else
			{
				MessageBox.Show("USUARIO O CONTRASEÑA INCORRECTA");
			}
		}
	}
}
