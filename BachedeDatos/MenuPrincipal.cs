/*
 * Created by SharpDevelop.
 * User: CC2_PC10
 * Date: 01/12/2026
 * Time: 07:34 a. m.
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BachedeDatos
{
	/// <summary>
	/// Description of MenuPrincipal.
	/// </summary>
	public partial class MenuPrincipal : Form
	{
		public MenuPrincipal()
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
			Registro R=new Registro();
			R.Show();
			this.Hide();
		}
	}
}
