namespace CONTACTS.INTERFACE.CONNECTORS
{
	partial class Person_X_Address
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose( bool disposing )
		{
			if ( disposing && ( components != null ) )
			{
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			grp_Person = new GroupBox();
			tbx_PkPerson = new TextBox();
			tbx_PersonName = new TextBox();
			lbx_Address = new ListBox();
			grp_Address = new GroupBox();
			tbx_PkAddress = new TextBox();
			btn_Close = new Button();
			tbx_Messages = new TextBox();
			mnu_Strip = new MenuStrip();
			mnu_FindAddress = new ToolStripMenuItem();
			mnu_ConnectPersonXAddress = new ToolStripMenuItem();
			mnu_DisconnectPersonXAddress = new ToolStripMenuItem();
			_Tool_Tips = new ToolTip( components );
			label1 = new Label();
			grp_Person.SuspendLayout();
			grp_Address.SuspendLayout();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// grp_Person
			// 
			grp_Person.Controls.Add( label1 );
			grp_Person.Controls.Add( tbx_PkPerson );
			grp_Person.Controls.Add( tbx_PersonName );
			grp_Person.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Person.Location = new Point( 16, 27 );
			grp_Person.Name = "grp_Person";
			grp_Person.Size = new Size( 356, 81 );
			grp_Person.TabIndex = 0;
			grp_Person.TabStop = false;
			grp_Person.Text = "Person";
			// 
			// tbx_PkPerson
			// 
			tbx_PkPerson.Location = new Point( 24, 22 );
			tbx_PkPerson.Name = "tbx_PkPerson";
			tbx_PkPerson.Size = new Size( 50, 23 );
			tbx_PkPerson.TabIndex = 3;
			_Tool_Tips.SetToolTip( tbx_PkPerson, "Person PK" );
			// 
			// tbx_PersonName
			// 
			tbx_PersonName.Location = new Point( 79, 22 );
			tbx_PersonName.Name = "tbx_PersonName";
			tbx_PersonName.Size = new Size( 264, 23 );
			tbx_PersonName.TabIndex = 1;
			_Tool_Tips.SetToolTip( tbx_PersonName, "Person Name" );
			// 
			// lbx_Address
			// 
			lbx_Address.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbx_Address.FormattingEnabled = true;
			lbx_Address.ItemHeight = 15;
			lbx_Address.Location = new Point( 79, 22 );
			lbx_Address.Name = "lbx_Address";
			lbx_Address.Size = new Size( 264, 184 );
			lbx_Address.TabIndex = 1;
			_Tool_Tips.SetToolTip( lbx_Address, "Fully-qualified Address." );
			// 
			// grp_Address
			// 
			grp_Address.Controls.Add( lbx_Address );
			grp_Address.Controls.Add( tbx_PkAddress );
			grp_Address.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Address.Location = new Point( 16, 114 );
			grp_Address.Name = "grp_Address";
			grp_Address.Size = new Size( 356, 222 );
			grp_Address.TabIndex = 1;
			grp_Address.TabStop = false;
			grp_Address.Text = "Address";
			// 
			// tbx_PkAddress
			// 
			tbx_PkAddress.Location = new Point( 23, 22 );
			tbx_PkAddress.Name = "tbx_PkAddress";
			tbx_PkAddress.Size = new Size( 50, 23 );
			tbx_PkAddress.TabIndex = 2;
			_Tool_Tips.SetToolTip( tbx_PkAddress, "PK Address" );
			// 
			// btn_Close
			// 
			btn_Close.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Close.ForeColor = Color.Maroon;
			btn_Close.Location = new Point( 239, 375 );
			btn_Close.Name = "btn_Close";
			btn_Close.Size = new Size( 133, 34 );
			btn_Close.TabIndex = 8;
			btn_Close.Text = "Close";
			btn_Close.UseVisualStyleBackColor = true;
			btn_Close.Click +=  btn_Close_Click ;
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 16, 344 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 356, 23 );
			tbx_Messages.TabIndex = 142;
			tbx_Messages.TabStop = false;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_FindAddress, mnu_ConnectPersonXAddress, mnu_DisconnectPersonXAddress } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.ShowItemToolTips = true;
			mnu_Strip.Size = new Size( 385, 24 );
			mnu_Strip.TabIndex = 143;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_FindAddress
			// 
			mnu_FindAddress.AutoToolTip = true;
			mnu_FindAddress.Name = "mnu_FindAddress";
			mnu_FindAddress.Size = new Size( 87, 20 );
			mnu_FindAddress.Text = "Find Address";
			mnu_FindAddress.ToolTipText = "Retrieve address from database.";
			mnu_FindAddress.Click +=  mnu_FindAddress_Click ;
			// 
			// mnu_ConnectPersonXAddress
			// 
			mnu_ConnectPersonXAddress.Name = "mnu_ConnectPersonXAddress";
			mnu_ConnectPersonXAddress.Size = new Size( 64, 20 );
			mnu_ConnectPersonXAddress.Text = "Connect";
			mnu_ConnectPersonXAddress.ToolTipText = "Connect displayed Person to displayed Address.";
			mnu_ConnectPersonXAddress.Click +=  mnu_ConnectPersonXAddress_Click ;
			// 
			// mnu_DisconnectPersonXAddress
			// 
			mnu_DisconnectPersonXAddress.Enabled = false;
			mnu_DisconnectPersonXAddress.Name = "mnu_DisconnectPersonXAddress";
			mnu_DisconnectPersonXAddress.Size = new Size( 78, 20 );
			mnu_DisconnectPersonXAddress.Text = "Disconnect";
			mnu_DisconnectPersonXAddress.ToolTipText = "Disconnect displayed Person from displayed Address.";
			mnu_DisconnectPersonXAddress.Click +=  mnu_DisconnectPersonXAddress_Click ;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point( 83, 56 );
			label1.Name = "label1";
			label1.Size = new Size( 138, 15 );
			label1.TabIndex = 144;
			label1.Text = "Attached address count";
			// 
			// Person_X_Address
			// 
			AcceptButton = btn_Close;
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_Close;
			ClientSize = new Size( 385, 421 );
			Controls.Add( tbx_Messages );
			Controls.Add( btn_Close );
			Controls.Add( grp_Address );
			Controls.Add( grp_Person );
			Controls.Add( mnu_Strip );
			MainMenuStrip = mnu_Strip;
			Name = "Person_X_Address";
			Text = "Person_X_Address";
			grp_Person.ResumeLayout( false );
			grp_Person.PerformLayout();
			grp_Address.ResumeLayout( false );
			grp_Address.PerformLayout();
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			ResumeLayout( false );
			PerformLayout();
		}

		#endregion

		private GroupBox grp_Person;
		private GroupBox grp_Address;
		private Button btn_Close;
		private TextBox tbx_PersonName;
		private ListBox lbx_Address;
		private TextBox tbx_PkPerson;
		private TextBox tbx_PkAddress;
		private TextBox tbx_Messages;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_FindAddress;
		private ToolStripMenuItem mnu_ConnectPersonXAddress;
		private ToolStripMenuItem mnu_DisconnectPersonXAddress;
		private ToolTip _Tool_Tips;
		private Label label1;
	}
}