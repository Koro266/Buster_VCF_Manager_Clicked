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
			ListViewItem listViewItem1 = new ListViewItem( new ListViewItem.ListViewSubItem[] { new ListViewItem.ListViewSubItem( null, "123", Color.FromArgb(     192,     0,     0 ), SystemColors.Window, new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point ) ), new ListViewItem.ListViewSubItem( null, "24 Corlett Rd ...", Color.FromArgb(     192,     0,     0 ), SystemColors.Window, new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point ) ) }, -1 );
			grp_Person = new GroupBox();
			label2 = new Label();
			tbx_ActiveAddress = new TextBox();
			lbx_Address = new ListBox();
			tbx_PkPerson = new TextBox();
			tbx_PersonName = new TextBox();
			grp_Address = new GroupBox();
			lvw_AttachedAddresses = new ListView();
			hdr_PrimaryKey = new ColumnHeader();
			hdr_Address = new ColumnHeader();
			btn_Close = new Button();
			tbx_Messages = new TextBox();
			mnu_Strip = new MenuStrip();
			mnu_FindAddress = new ToolStripMenuItem();
			mnu_ConnectPersonXAddress = new ToolStripMenuItem();
			mnu_DisconnectPersonXAddress = new ToolStripMenuItem();
			_Tool_Tips = new ToolTip( components );
			grp_Person.SuspendLayout();
			grp_Address.SuspendLayout();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// grp_Person
			// 
			grp_Person.Controls.Add( label2 );
			grp_Person.Controls.Add( tbx_ActiveAddress );
			grp_Person.Controls.Add( lbx_Address );
			grp_Person.Controls.Add( tbx_PkPerson );
			grp_Person.Controls.Add( tbx_PersonName );
			grp_Person.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Person.Location = new Point( 16, 27 );
			grp_Person.Name = "grp_Person";
			grp_Person.Size = new Size( 677, 111 );
			grp_Person.TabIndex = 0;
			grp_Person.TabStop = false;
			grp_Person.Text = "Person";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point( 24, 56 );
			label2.Name = "label2";
			label2.Size = new Size( 90, 15 );
			label2.TabIndex = 146;
			label2.Text = "Active Address";
			// 
			// tbx_ActiveAddress
			// 
			tbx_ActiveAddress.Location = new Point( 24, 74 );
			tbx_ActiveAddress.Name = "tbx_ActiveAddress";
			tbx_ActiveAddress.Size = new Size( 639, 23 );
			tbx_ActiveAddress.TabIndex = 145;
			_Tool_Tips.SetToolTip( tbx_ActiveAddress, "PK Address" );
			// 
			// lbx_Address
			// 
			lbx_Address.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbx_Address.FormattingEnabled = true;
			lbx_Address.ItemHeight = 15;
			lbx_Address.Location = new Point( 516, 22 );
			lbx_Address.Name = "lbx_Address";
			lbx_Address.Size = new Size( 107, 19 );
			lbx_Address.TabIndex = 1;
			_Tool_Tips.SetToolTip( lbx_Address, "Fully-qualified Address." );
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
			// grp_Address
			// 
			grp_Address.Controls.Add( lvw_AttachedAddresses );
			grp_Address.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Address.Location = new Point( 16, 144 );
			grp_Address.Name = "grp_Address";
			grp_Address.Size = new Size( 677, 136 );
			grp_Address.TabIndex = 1;
			grp_Address.TabStop = false;
			grp_Address.Text = "Connected Addresses";
			// 
			// lvw_AttachedAddresses
			// 
			lvw_AttachedAddresses.Columns.AddRange( new ColumnHeader[] { hdr_PrimaryKey, hdr_Address } );
			lvw_AttachedAddresses.FullRowSelect = true;
			lvw_AttachedAddresses.GridLines = true;
			lvw_AttachedAddresses.HeaderStyle = ColumnHeaderStyle.Nonclickable;
			lvw_AttachedAddresses.Items.AddRange( new ListViewItem[] { listViewItem1 } );
			lvw_AttachedAddresses.Location = new Point( 24, 22 );
			lvw_AttachedAddresses.MultiSelect = false;
			lvw_AttachedAddresses.Name = "lvw_AttachedAddresses";
			lvw_AttachedAddresses.Size = new Size( 639, 97 );
			lvw_AttachedAddresses.TabIndex = 4;
			lvw_AttachedAddresses.UseCompatibleStateImageBehavior = false;
			lvw_AttachedAddresses.View = View.Details;
			lvw_AttachedAddresses.SelectedIndexChanged +=  lvw_AttachedAddresses_SelectedIndexChanged ;
			// 
			// hdr_PrimaryKey
			// 
			hdr_PrimaryKey.Text = "PK";
			hdr_PrimaryKey.Width = 50;
			// 
			// hdr_Address
			// 
			hdr_Address.Text = "Consolidated Address";
			hdr_Address.Width = 555;
			// 
			// btn_Close
			// 
			btn_Close.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Close.ForeColor = Color.Maroon;
			btn_Close.Location = new Point( 546, 289 );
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
			tbx_Messages.Location = new Point( 40, 289 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 461, 23 );
			tbx_Messages.TabIndex = 142;
			tbx_Messages.TabStop = false;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_FindAddress, mnu_ConnectPersonXAddress, mnu_DisconnectPersonXAddress } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.ShowItemToolTips = true;
			mnu_Strip.Size = new Size( 702, 24 );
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
			// Person_X_Address
			// 
			AcceptButton = btn_Close;
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_Close;
			ClientSize = new Size( 702, 335 );
			Controls.Add( tbx_Messages );
			Controls.Add( btn_Close );
			Controls.Add( grp_Address );
			Controls.Add( grp_Person );
			Controls.Add( mnu_Strip );
			MainMenuStrip = mnu_Strip;
			Name = "Person_X_Address";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Person_X_Address";
			grp_Person.ResumeLayout( false );
			grp_Person.PerformLayout();
			grp_Address.ResumeLayout( false );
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
		private TextBox tbx_Messages;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_FindAddress;
		private ToolStripMenuItem mnu_ConnectPersonXAddress;
		private ToolStripMenuItem mnu_DisconnectPersonXAddress;
		private ToolTip _Tool_Tips;
		private ListView lvw_AttachedAddresses;
		private Label label2;
		private TextBox tbx_ActiveAddress;
		private ColumnHeader hdr_PrimaryKey;
		private ColumnHeader hdr_Address;
	}
}