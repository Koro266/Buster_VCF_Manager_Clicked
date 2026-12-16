namespace CONTACTS.INTERFACE.CONNECTORS
{
	partial class Person_X_Device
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
			ListViewItem listViewItem1 = new ListViewItem( new ListViewItem.ListViewSubItem[] { new ListViewItem.ListViewSubItem( null, "123", Color.FromArgb(     192,     0,     0 ), SystemColors.Window, new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point ) ), new ListViewItem.ListViewSubItem( null, "027 266 1200 ...", Color.FromArgb(     192,     0,     0 ), SystemColors.Window, new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point ) ) }, -1 );
			grp_Person = new GroupBox();
			label2 = new Label();
			tbx_ActiveDevice = new TextBox();
			tbx_PkPerson = new TextBox();
			tbx_PersonName = new TextBox();
			grp_Device = new GroupBox();
			lvw_AttachedDevices = new ListView();
			hdr_PrimaryKey = new ColumnHeader();
			hdr_Device = new ColumnHeader();
			btn_Close = new Button();
			tbx_Messages = new TextBox();
			mnu_Strip = new MenuStrip();
			mnu_FindDevice = new ToolStripMenuItem();
			findToolStripMenuItem = new ToolStripMenuItem();
			mnu_EditDevice = new ToolStripMenuItem();
			mnu_DeleteDevice = new ToolStripMenuItem();
			mnu_ConnectPersonXDevice = new ToolStripMenuItem();
			mnu_DisconnectPersonXDevice = new ToolStripMenuItem();
			_Tool_Tips = new ToolTip( components );
			grp_Person.SuspendLayout();
			grp_Device.SuspendLayout();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// grp_Person
			// 
			grp_Person.Controls.Add( label2 );
			grp_Person.Controls.Add( tbx_ActiveDevice );
			grp_Person.Controls.Add( tbx_PkPerson );
			grp_Person.Controls.Add( tbx_PersonName );
			grp_Person.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Person.Location = new Point( 9, 36 );
			grp_Person.Name = "grp_Person";
			grp_Person.Size = new Size( 362, 111 );
			grp_Person.TabIndex = 0;
			grp_Person.TabStop = false;
			grp_Person.Text = "Person";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point( 24, 56 );
			label2.Name = "label2";
			label2.Size = new Size( 85, 15 );
			label2.TabIndex = 146;
			label2.Text = "Active Device";
			// 
			// tbx_ActiveDevice
			// 
			tbx_ActiveDevice.Location = new Point( 24, 74 );
			tbx_ActiveDevice.Name = "tbx_ActiveDevice";
			tbx_ActiveDevice.Size = new Size( 319, 23 );
			tbx_ActiveDevice.TabIndex = 145;
			_Tool_Tips.SetToolTip( tbx_ActiveDevice, "Active Device" );
			// 
			// tbx_PkPerson
			// 
			tbx_PkPerson.Location = new Point( 24, 22 );
			tbx_PkPerson.Name = "tbx_PkPerson";
			tbx_PkPerson.ReadOnly = true;
			tbx_PkPerson.Size = new Size( 50, 23 );
			tbx_PkPerson.TabIndex = 3;
			_Tool_Tips.SetToolTip( tbx_PkPerson, "Person PK" );
			// 
			// tbx_PersonName
			// 
			tbx_PersonName.Location = new Point( 79, 22 );
			tbx_PersonName.Name = "tbx_PersonName";
			tbx_PersonName.ReadOnly = true;
			tbx_PersonName.Size = new Size( 264, 23 );
			tbx_PersonName.TabIndex = 1;
			_Tool_Tips.SetToolTip( tbx_PersonName, "Person Name" );
			// 
			// grp_Device
			// 
			grp_Device.Controls.Add( lvw_AttachedDevices );
			grp_Device.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Device.Location = new Point( 9, 153 );
			grp_Device.Name = "grp_Device";
			grp_Device.Size = new Size( 677, 136 );
			grp_Device.TabIndex = 1;
			grp_Device.TabStop = false;
			grp_Device.Text = "Connected Devices";
			// 
			// lvw_AttachedDevices
			// 
			lvw_AttachedDevices.Columns.AddRange( new ColumnHeader[] { hdr_PrimaryKey, hdr_Device } );
			lvw_AttachedDevices.FullRowSelect = true;
			lvw_AttachedDevices.GridLines = true;
			lvw_AttachedDevices.HeaderStyle = ColumnHeaderStyle.Nonclickable;
			lvw_AttachedDevices.Items.AddRange( new ListViewItem[] { listViewItem1 } );
			lvw_AttachedDevices.Location = new Point( 24, 22 );
			lvw_AttachedDevices.MultiSelect = false;
			lvw_AttachedDevices.Name = "lvw_AttachedDevices";
			lvw_AttachedDevices.Size = new Size( 639, 141 );
			lvw_AttachedDevices.TabIndex = 4;
			_Tool_Tips.SetToolTip( lvw_AttachedDevices, "All devices connected to person." );
			lvw_AttachedDevices.UseCompatibleStateImageBehavior = false;
			lvw_AttachedDevices.View = View.Details;
			lvw_AttachedDevices.SelectedIndexChanged +=  lvw_AttachedDevices_SelectedIndexChanged ;
			// 
			// hdr_PrimaryKey
			// 
			hdr_PrimaryKey.Text = "PK";
			hdr_PrimaryKey.Width = 50;
			// 
			// hdr_Device
			// 
			hdr_Device.Text = "Consolidated Device";
			hdr_Device.Width = 555;
			// 
			// btn_Close
			// 
			btn_Close.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Close.ForeColor = Color.Maroon;
			btn_Close.Location = new Point( 539, 322 );
			btn_Close.Name = "btn_Close";
			btn_Close.Size = new Size( 133, 33 );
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
			tbx_Messages.Location = new Point( 33, 322 );
			tbx_Messages.Multiline = true;
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 500, 33 );
			tbx_Messages.TabIndex = 142;
			tbx_Messages.TabStop = false;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_FindDevice, mnu_ConnectPersonXDevice, mnu_DisconnectPersonXDevice } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.ShowItemToolTips = true;
			mnu_Strip.Size = new Size( 705, 25 );
			mnu_Strip.TabIndex = 143;
			mnu_Strip.Text = "menuStrip";
			// 
			// mnu_FindDevice
			// 
			mnu_FindDevice.AutoToolTip = true;
			mnu_FindDevice.DropDownItems.AddRange( new ToolStripItem[] { findToolStripMenuItem, mnu_EditDevice, mnu_DeleteDevice } );
			mnu_FindDevice.Name = "mnu_FindDevice";
			mnu_FindDevice.Size = new Size( 61, 21 );
			mnu_FindDevice.Text = "Device";
			mnu_FindDevice.ToolTipText = "Retrieve device from database.";
			// 
			// findToolStripMenuItem
			// 
			findToolStripMenuItem.Name = "findToolStripMenuItem";
			findToolStripMenuItem.Size = new Size( 180, 22 );
			findToolStripMenuItem.Text = "Find";
			findToolStripMenuItem.Click +=  mnu_FindDevice_Click ;
			// 
			// mnu_EditDevice
			// 
			mnu_EditDevice.Name = "mnu_EditDevice";
			mnu_EditDevice.Size = new Size( 180, 22 );
			mnu_EditDevice.Text = "Edit";
			mnu_EditDevice.Click +=  mnu_EditDevice_Click ;
			// 
			// mnu_DeleteDevice
			// 
			mnu_DeleteDevice.Name = "mnu_DeleteDevice";
			mnu_DeleteDevice.Size = new Size( 180, 22 );
			mnu_DeleteDevice.Text = "Delete";
			mnu_DeleteDevice.Click +=  mnu_DeleteDevice_Click ;
			// 
			// mnu_ConnectPersonXDevice
			// 
			mnu_ConnectPersonXDevice.Name = "mnu_ConnectPersonXDevice";
			mnu_ConnectPersonXDevice.Size = new Size( 70, 21 );
			mnu_ConnectPersonXDevice.Text = "Connect";
			mnu_ConnectPersonXDevice.ToolTipText = "Connect displayed Person to Active Device.";
			mnu_ConnectPersonXDevice.Click +=  mnu_ConnectPersonXDevice_Click ;
			// 
			// mnu_DisconnectPersonXDevice
			// 
			mnu_DisconnectPersonXDevice.Name = "mnu_DisconnectPersonXDevice";
			mnu_DisconnectPersonXDevice.Size = new Size( 88, 21 );
			mnu_DisconnectPersonXDevice.Text = "Disconnect";
			mnu_DisconnectPersonXDevice.ToolTipText = "Disconnect displayed Person from Active Device.";
			mnu_DisconnectPersonXDevice.Click +=  mnu_DisconnectPersonXDevice_Click ;
			// 
			// Person_X_Device
			// 
			AcceptButton = btn_Close;
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_Close;
			ClientSize = new Size( 705, 368 );
			Controls.Add( tbx_Messages );
			Controls.Add( btn_Close );
			Controls.Add( grp_Device );
			Controls.Add( grp_Person );
			Controls.Add( mnu_Strip );
			MainMenuStrip = mnu_Strip;
			Name = "Person_X_Device";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Person_X_Device";
			grp_Person.ResumeLayout( false );
			grp_Person.PerformLayout();
			grp_Device.ResumeLayout( false );
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			ResumeLayout( false );
			PerformLayout();
		}

		#endregion

		private GroupBox grp_Person;
		private GroupBox grp_Device;
		private Button btn_Close;
		private TextBox tbx_PersonName;
		private TextBox tbx_PkPerson;
		private TextBox tbx_Messages;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_FindDevice;
		private ToolStripMenuItem mnu_ConnectPersonXDevice;
		private ToolStripMenuItem mnu_DisconnectPersonXDevice;
		private ToolTip _Tool_Tips;
		private ListView lvw_AttachedDevices;
		private Label label2;
		private TextBox tbx_ActiveDevice;
		private ColumnHeader hdr_PrimaryKey;
		private ColumnHeader hdr_Device;
		private ToolStripMenuItem findToolStripMenuItem;
		private ToolStripMenuItem mnu_EditDevice;
		private ToolStripMenuItem mnu_DeleteDevice;
	}
}