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
			ListViewItem listViewItem7 = new ListViewItem( "1" );
			ListViewItem listViewItem8 = new ListViewItem( "2" );
			ListViewItem listViewItem9 = new ListViewItem( "3" );
			grp_Person = new GroupBox();
			lvw_ExistingDevices = new ListView();
			hdr_Number = new ColumnHeader();
			hdr_Order = new ColumnHeader();
			hdr_Label = new ColumnHeader();
			lbl_Persons_Devices = new Label();
			tbx_PkPerson = new TextBox();
			tbx_PersonName = new TextBox();
			lbx_Persons_Devices = new ListBox();
			grp_Address = new GroupBox();
			tbx_PkDevice = new TextBox();
			btn_FindDevice = new Button();
			btn_Disconnect = new Button();
			btn_Close = new Button();
			tbx_Messages = new TextBox();
			mnu_Strip = new MenuStrip();
			mnu_FindDevice = new ToolStripMenuItem();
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
			grp_Person.Controls.Add( lvw_ExistingDevices );
			grp_Person.Controls.Add( lbl_Persons_Devices );
			grp_Person.Controls.Add( tbx_PkPerson );
			grp_Person.Controls.Add( tbx_PersonName );
			grp_Person.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Person.Location = new Point( 28, 25 );
			grp_Person.Name = "grp_Person";
			grp_Person.Size = new Size( 356, 198 );
			grp_Person.TabIndex = 0;
			grp_Person.TabStop = false;
			grp_Person.Text = "Person";
			// 
			// lvw_ExistingDevices
			// 
			lvw_ExistingDevices.Columns.AddRange( new ColumnHeader[] { hdr_Number, hdr_Order, hdr_Label } );
			lvw_ExistingDevices.GridLines = true;
			lvw_ExistingDevices.Items.AddRange( new ListViewItem[] { listViewItem7, listViewItem8, listViewItem9 } );
			lvw_ExistingDevices.Location = new Point( 24, 80 );
			lvw_ExistingDevices.Name = "lvw_ExistingDevices";
			lvw_ExistingDevices.Size = new Size( 319, 98 );
			lvw_ExistingDevices.TabIndex = 5;
			lvw_ExistingDevices.UseCompatibleStateImageBehavior = false;
			// 
			// hdr_Number
			// 
			hdr_Number.Text = "Number";
			// 
			// hdr_Order
			// 
			hdr_Order.Text = "Order";
			// 
			// hdr_Label
			// 
			hdr_Label.Text = "Label";
			// 
			// lbl_Persons_Devices
			// 
			lbl_Persons_Devices.AutoSize = true;
			lbl_Persons_Devices.Location = new Point( 23, 56 );
			lbl_Persons_Devices.Name = "lbl_Persons_Devices";
			lbl_Persons_Devices.Size = new Size( 145, 15 );
			lbl_Persons_Devices.TabIndex = 4;
			lbl_Persons_Devices.Text = "Person's Existing Devices";
			// 
			// tbx_PkPerson
			// 
			tbx_PkPerson.Location = new Point( 24, 22 );
			tbx_PkPerson.Name = "tbx_PkPerson";
			tbx_PkPerson.Size = new Size( 50, 23 );
			tbx_PkPerson.TabIndex = 3;
			// 
			// tbx_PersonName
			// 
			tbx_PersonName.Location = new Point( 79, 22 );
			tbx_PersonName.Name = "tbx_PersonName";
			tbx_PersonName.Size = new Size( 264, 23 );
			tbx_PersonName.TabIndex = 1;
			// 
			// lbx_Persons_Devices
			// 
			lbx_Persons_Devices.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbx_Persons_Devices.FormattingEnabled = true;
			lbx_Persons_Devices.ItemHeight = 15;
			lbx_Persons_Devices.Location = new Point( 79, 51 );
			lbx_Persons_Devices.Name = "lbx_Persons_Devices";
			lbx_Persons_Devices.Size = new Size( 264, 154 );
			lbx_Persons_Devices.TabIndex = 1;
			// 
			// grp_Address
			// 
			grp_Address.Controls.Add( tbx_PkDevice );
			grp_Address.Controls.Add( btn_FindDevice );
			grp_Address.Controls.Add( lbx_Persons_Devices );
			grp_Address.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Address.Location = new Point( 28, 229 );
			grp_Address.Name = "grp_Address";
			grp_Address.Size = new Size( 356, 226 );
			grp_Address.TabIndex = 1;
			grp_Address.TabStop = false;
			grp_Address.Text = "Device";
			// 
			// tbx_PkDevice
			// 
			tbx_PkDevice.Location = new Point( 23, 51 );
			tbx_PkDevice.Name = "tbx_PkDevice";
			tbx_PkDevice.Size = new Size( 50, 23 );
			tbx_PkDevice.TabIndex = 2;
			// 
			// btn_FindDevice
			// 
			btn_FindDevice.ForeColor = Color.FromArgb(     192,     0,     0 );
			btn_FindDevice.Location = new Point( 23, 22 );
			btn_FindDevice.Name = "btn_FindDevice";
			btn_FindDevice.Size = new Size( 109, 23 );
			btn_FindDevice.TabIndex = 0;
			btn_FindDevice.Text = "Find Device";
			btn_FindDevice.UseVisualStyleBackColor = true;
			btn_FindDevice.Click +=  btn_FindAddress_Click ;
			// 
			// btn_Disconnect
			// 
			btn_Disconnect.Font = new Font( "Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Disconnect.ForeColor = Color.FromArgb(     192,     0,     0 );
			btn_Disconnect.Location = new Point( 898, -84 );
			btn_Disconnect.Name = "btn_Disconnect";
			btn_Disconnect.Size = new Size( 121, 32 );
			btn_Disconnect.TabIndex = 1;
			btn_Disconnect.Text = "Disconnect";
			btn_Disconnect.UseVisualStyleBackColor = true;
			// 
			// btn_Close
			// 
			btn_Close.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Close.ForeColor = Color.Maroon;
			btn_Close.Location = new Point( 1153, 506 );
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
			tbx_Messages.Location = new Point( 51, 575 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 356, 23 );
			tbx_Messages.TabIndex = 142;
			tbx_Messages.TabStop = false;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_FindDevice, mnu_ConnectPersonXAddress, mnu_DisconnectPersonXAddress } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.ShowItemToolTips = true;
			mnu_Strip.Size = new Size( 442, 24 );
			mnu_Strip.TabIndex = 144;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_FindDevice
			// 
			mnu_FindDevice.AutoToolTip = true;
			mnu_FindDevice.Name = "mnu_FindDevice";
			mnu_FindDevice.Size = new Size( 80, 20 );
			mnu_FindDevice.Text = "Find Device";
			mnu_FindDevice.ToolTipText = "Retrieve device from database.";
			// 
			// mnu_ConnectPersonXAddress
			// 
			mnu_ConnectPersonXAddress.Name = "mnu_ConnectPersonXAddress";
			mnu_ConnectPersonXAddress.Size = new Size( 64, 20 );
			mnu_ConnectPersonXAddress.Text = "Connect";
			mnu_ConnectPersonXAddress.ToolTipText = "Connect displayed Person to displayed Address.";
			// 
			// mnu_DisconnectPersonXAddress
			// 
			mnu_DisconnectPersonXAddress.Enabled = false;
			mnu_DisconnectPersonXAddress.Name = "mnu_DisconnectPersonXAddress";
			mnu_DisconnectPersonXAddress.Size = new Size( 78, 20 );
			mnu_DisconnectPersonXAddress.Text = "Disconnect";
			mnu_DisconnectPersonXAddress.ToolTipText = "Disconnect displayed Person from displayed Address.";
			// 
			// Person_X_Device
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_Close;
			ClientSize = new Size( 442, 628 );
			Controls.Add( mnu_Strip );
			Controls.Add( tbx_Messages );
			Controls.Add( btn_Disconnect );
			Controls.Add( btn_Close );
			Controls.Add( grp_Address );
			Controls.Add( grp_Person );
			Name = "Person_X_Device";
			Text = "Mike";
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
		private Button btn_FindDevice;
		private Button btn_Disconnect;
		private Button btn_Close;
		private TextBox tbx_PersonName;
		private ListBox lbx_Persons_Devices;
		private TextBox tbx_PkPerson;
		private TextBox tbx_PkDevice;
		private TextBox tbx_Messages;
		private Label lbl_Persons_Devices;
		private ListView lvw_ExistingDevices;
		private ColumnHeader hdr_Order;
		private ColumnHeader hdr_Label;
		public ColumnHeader hdr_Number;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_FindDevice;
		private ToolStripMenuItem mnu_ConnectPersonXAddress;
		private ToolStripMenuItem mnu_DisconnectPersonXAddress;
		private ToolTip _Tool_Tips;
	}
}