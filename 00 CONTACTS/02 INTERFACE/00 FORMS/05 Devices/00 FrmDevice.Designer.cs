

namespace CONTACTS.INTERFACE.FORMS
{
	public partial class FrmDevice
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
			tbx_PickerNumber = new TextBox();
			tbx_DialNumber = new TextBox();
			tbx_TrailingDigits = new TextBox();
			tbx_LeadingDigits = new TextBox();
			tbx_ShortAreaCode = new TextBox();
			tbx_LongAreaCode = new TextBox();
			lbl_PickerNumber = new Label();
			lbl_DialNumber = new Label();
			lbl_TrailingDigits = new Label();
			lbl_LeadingDigits = new Label();
			lbl_ShortAreaCode = new Label();
			lbl_LongAreaCode = new Label();
			lbl_CountryId = new Label();
			btn_CloseForm = new Button();
			cbx_Countries = new ComboBox();
			lbx_MatchingDevices = new ListBox();
			tbx_Matches = new TextBox();
			tbx_Notes = new TextBox();
			lbl_Note = new Label();
			lbl_Search = new Label();
			grp_DeviceData = new GroupBox();
			label2 = new Label();
			tbx_Messages = new TextBox();
			label1 = new Label();
			chk_X_Person = new CheckBox();
			chk_Blocked = new CheckBox();
			chk_DefaultRow = new CheckBox();
			chk_X_Family = new CheckBox();
			chk_X_Group = new CheckBox();
			chk_Selected = new CheckBox();
			cbx_DeviceType = new ComboBox();
			lbl_DeviceLocation = new Label();
			lbl_DeviceType = new Label();
			cbx_DeviceLocation = new ComboBox();
			mnu_Strip = new MenuStrip();
			mnu_DbFunctions = new ToolStripMenuItem();
			mnu_NewDevice = new ToolStripMenuItem();
			mnu_InsertDevice = new ToolStripMenuItem();
			mnu_UpdateDevice = new ToolStripMenuItem();
			mnu_FindDevice = new ToolStripMenuItem();
			mnu_FirstDevice = new ToolStripMenuItem();
			mnu_NextDevice = new ToolStripMenuItem();
			mnu_PreviousDevice = new ToolStripMenuItem();
			mnu_LastDevice = new ToolStripMenuItem();
			tbx_FindPk = new ToolStripTextBox();
			tbx_PkDevice = new ToolStripTextBox();
			grp_DeviceData.SuspendLayout();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// tbx_PickerNumber
			// 
			tbx_PickerNumber.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PickerNumber.Location = new Point( 123, 370 );
			tbx_PickerNumber.Name = "tbx_PickerNumber";
			tbx_PickerNumber.Size = new Size( 309, 25 );
			tbx_PickerNumber.TabIndex = 12;
			tbx_PickerNumber.TabStop = false;
			// 
			// tbx_DialNumber
			// 
			tbx_DialNumber.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_DialNumber.Location = new Point( 123, 338 );
			tbx_DialNumber.Name = "tbx_DialNumber";
			tbx_DialNumber.Size = new Size( 309, 25 );
			tbx_DialNumber.TabIndex = 11;
			tbx_DialNumber.TabStop = false;
			// 
			// tbx_TrailingDigits
			// 
			tbx_TrailingDigits.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_TrailingDigits.Location = new Point( 130, 179 );
			tbx_TrailingDigits.Name = "tbx_TrailingDigits";
			tbx_TrailingDigits.Size = new Size( 91, 25 );
			tbx_TrailingDigits.TabIndex = 4;
			tbx_TrailingDigits.TextChanged +=  tbx_TrailingDigits_TextChanged ;
			// 
			// tbx_LeadingDigits
			// 
			tbx_LeadingDigits.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_LeadingDigits.Location = new Point( 130, 147 );
			tbx_LeadingDigits.Name = "tbx_LeadingDigits";
			tbx_LeadingDigits.Size = new Size( 91, 25 );
			tbx_LeadingDigits.TabIndex = 3;
			tbx_LeadingDigits.TextChanged +=  tbx_LeadingDigits_TextChanged ;
			// 
			// tbx_ShortAreaCode
			// 
			tbx_ShortAreaCode.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_ShortAreaCode.Location = new Point( 130, 115 );
			tbx_ShortAreaCode.Name = "tbx_ShortAreaCode";
			tbx_ShortAreaCode.Size = new Size( 91, 25 );
			tbx_ShortAreaCode.TabIndex = 2;
			tbx_ShortAreaCode.TextChanged +=  tbx_ShortAreaCode_TextChanged ;
			// 
			// tbx_LongAreaCode
			// 
			tbx_LongAreaCode.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_LongAreaCode.Location = new Point( 130, 83 );
			tbx_LongAreaCode.MaxLength = 80;
			tbx_LongAreaCode.Name = "tbx_LongAreaCode";
			tbx_LongAreaCode.Size = new Size( 91, 25 );
			tbx_LongAreaCode.TabIndex = 1;
			tbx_LongAreaCode.TextChanged +=  tbx_LongAreaCode_TextChanged ;
			// 
			// lbl_PickerNumber
			// 
			lbl_PickerNumber.AutoSize = true;
			lbl_PickerNumber.Font = new Font( "Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_PickerNumber.ForeColor = Color.Blue;
			lbl_PickerNumber.Location = new Point( 8, 373 );
			lbl_PickerNumber.Name = "lbl_PickerNumber";
			lbl_PickerNumber.Size = new Size( 113, 20 );
			lbl_PickerNumber.TabIndex = 63;
			lbl_PickerNumber.Text = "Picker Number";
			lbl_PickerNumber.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_DialNumber
			// 
			lbl_DialNumber.AutoSize = true;
			lbl_DialNumber.Font = new Font( "Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_DialNumber.ForeColor = Color.Blue;
			lbl_DialNumber.Location = new Point( 22, 341 );
			lbl_DialNumber.Name = "lbl_DialNumber";
			lbl_DialNumber.Size = new Size( 98, 20 );
			lbl_DialNumber.TabIndex = 62;
			lbl_DialNumber.Text = "Dial Number";
			lbl_DialNumber.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_TrailingDigits
			// 
			lbl_TrailingDigits.AutoSize = true;
			lbl_TrailingDigits.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_TrailingDigits.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_TrailingDigits.Location = new Point( 23, 182 );
			lbl_TrailingDigits.Name = "lbl_TrailingDigits";
			lbl_TrailingDigits.Size = new Size( 101, 19 );
			lbl_TrailingDigits.TabIndex = 58;
			lbl_TrailingDigits.Text = "Trailing Digits";
			lbl_TrailingDigits.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_LeadingDigits
			// 
			lbl_LeadingDigits.AutoSize = true;
			lbl_LeadingDigits.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_LeadingDigits.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_LeadingDigits.Location = new Point( 20, 150 );
			lbl_LeadingDigits.Name = "lbl_LeadingDigits";
			lbl_LeadingDigits.Size = new Size( 104, 19 );
			lbl_LeadingDigits.TabIndex = 56;
			lbl_LeadingDigits.Text = "Leading Digits";
			lbl_LeadingDigits.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_ShortAreaCode
			// 
			lbl_ShortAreaCode.AutoSize = true;
			lbl_ShortAreaCode.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_ShortAreaCode.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_ShortAreaCode.Location = new Point( 4, 118 );
			lbl_ShortAreaCode.Name = "lbl_ShortAreaCode";
			lbl_ShortAreaCode.Size = new Size( 120, 19 );
			lbl_ShortAreaCode.TabIndex = 54;
			lbl_ShortAreaCode.Text = "Short Area Code";
			lbl_ShortAreaCode.TextAlign = ContentAlignment.BottomLeft;
			// 
			// lbl_LongAreaCode
			// 
			lbl_LongAreaCode.AutoSize = true;
			lbl_LongAreaCode.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_LongAreaCode.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_LongAreaCode.Location = new Point( 7, 86 );
			lbl_LongAreaCode.Name = "lbl_LongAreaCode";
			lbl_LongAreaCode.Size = new Size( 117, 19 );
			lbl_LongAreaCode.TabIndex = 52;
			lbl_LongAreaCode.Text = "Long Area Code";
			lbl_LongAreaCode.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_CountryId
			// 
			lbl_CountryId.AutoSize = true;
			lbl_CountryId.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_CountryId.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_CountryId.Location = new Point( 70, 55 );
			lbl_CountryId.Name = "lbl_CountryId";
			lbl_CountryId.Size = new Size( 54, 19 );
			lbl_CountryId.TabIndex = 50;
			lbl_CountryId.Text = "Nation";
			lbl_CountryId.TextAlign = ContentAlignment.MiddleRight;
			// 
			// btn_CloseForm
			// 
			btn_CloseForm.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_CloseForm.ForeColor = Color.Maroon;
			btn_CloseForm.Location = new Point( 445, 389 );
			btn_CloseForm.Name = "btn_CloseForm";
			btn_CloseForm.Size = new Size( 197, 35 );
			btn_CloseForm.TabIndex = 17;
			btn_CloseForm.Text = "Close";
			btn_CloseForm.UseVisualStyleBackColor = true;
			btn_CloseForm.Click +=  btn_Close_Click ;
			// 
			// cbx_Countries
			// 
			cbx_Countries.FormattingEnabled = true;
			cbx_Countries.Location = new Point( 130, 51 );
			cbx_Countries.Name = "cbx_Countries";
			cbx_Countries.Size = new Size( 190, 25 );
			cbx_Countries.TabIndex = 0;
			cbx_Countries.SelectedIndexChanged +=  cbx_Countries_SelectedIndexChanged ;
			// 
			// lbx_MatchingDevices
			// 
			lbx_MatchingDevices.BackColor = Color.MistyRose;
			lbx_MatchingDevices.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			lbx_MatchingDevices.ForeColor = Color.Blue;
			lbx_MatchingDevices.FormattingEnabled = true;
			lbx_MatchingDevices.ItemHeight = 15;
			lbx_MatchingDevices.Location = new Point( 445, 16 );
			lbx_MatchingDevices.Name = "lbx_MatchingDevices";
			lbx_MatchingDevices.Size = new Size( 197, 364 );
			lbx_MatchingDevices.TabIndex = 73;
			lbx_MatchingDevices.TabStop = false;
			// 
			// tbx_Matches
			// 
			tbx_Matches.Location = new Point( 130, 19 );
			tbx_Matches.Name = "tbx_Matches";
			tbx_Matches.Size = new Size( 91, 25 );
			tbx_Matches.TabIndex = 14;
			tbx_Matches.TextChanged +=  tbx_Matches_TextChanged ;
			// 
			// tbx_Notes
			// 
			tbx_Notes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Notes.Location = new Point( 130, 275 );
			tbx_Notes.Name = "tbx_Notes";
			tbx_Notes.Size = new Size( 302, 25 );
			tbx_Notes.TabIndex = 7;
			tbx_Notes.TextChanged +=  tbx_Notes_TextChanged ;
			// 
			// lbl_Note
			// 
			lbl_Note.AutoSize = true;
			lbl_Note.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Note.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Note.Location = new Point( 74, 278 );
			lbl_Note.Name = "lbl_Note";
			lbl_Note.Size = new Size( 48, 19 );
			lbl_Note.TabIndex = 82;
			lbl_Note.Text = "Notes";
			lbl_Note.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_Search
			// 
			lbl_Search.AutoSize = true;
			lbl_Search.ForeColor = Color.Blue;
			lbl_Search.Location = new Point( 63, 22 );
			lbl_Search.Name = "lbl_Search";
			lbl_Search.Size = new Size( 64, 17 );
			lbl_Search.TabIndex = 83;
			lbl_Search.Text = "Pre-Find:";
			// 
			// grp_DeviceData
			// 
			grp_DeviceData.Controls.Add( label2 );
			grp_DeviceData.Controls.Add( tbx_Messages );
			grp_DeviceData.Controls.Add( btn_CloseForm );
			grp_DeviceData.Controls.Add( label1 );
			grp_DeviceData.Controls.Add( chk_X_Person );
			grp_DeviceData.Controls.Add( chk_Blocked );
			grp_DeviceData.Controls.Add( chk_DefaultRow );
			grp_DeviceData.Controls.Add( chk_X_Family );
			grp_DeviceData.Controls.Add( chk_X_Group );
			grp_DeviceData.Controls.Add( chk_Selected );
			grp_DeviceData.Controls.Add( lbl_Search );
			grp_DeviceData.Controls.Add( lbx_MatchingDevices );
			grp_DeviceData.Controls.Add( tbx_Matches );
			grp_DeviceData.Controls.Add( cbx_DeviceType );
			grp_DeviceData.Controls.Add( lbl_DeviceLocation );
			grp_DeviceData.Controls.Add( lbl_DeviceType );
			grp_DeviceData.Controls.Add( cbx_DeviceLocation );
			grp_DeviceData.Controls.Add( cbx_Countries );
			grp_DeviceData.Controls.Add( lbl_DialNumber );
			grp_DeviceData.Controls.Add( tbx_Notes );
			grp_DeviceData.Controls.Add( lbl_Note );
			grp_DeviceData.Controls.Add( lbl_PickerNumber );
			grp_DeviceData.Controls.Add( lbl_TrailingDigits );
			grp_DeviceData.Controls.Add( lbl_LeadingDigits );
			grp_DeviceData.Controls.Add( tbx_LongAreaCode );
			grp_DeviceData.Controls.Add( lbl_ShortAreaCode );
			grp_DeviceData.Controls.Add( tbx_ShortAreaCode );
			grp_DeviceData.Controls.Add( lbl_LongAreaCode );
			grp_DeviceData.Controls.Add( tbx_LeadingDigits );
			grp_DeviceData.Controls.Add( tbx_TrailingDigits );
			grp_DeviceData.Controls.Add( tbx_DialNumber );
			grp_DeviceData.Controls.Add( tbx_PickerNumber );
			grp_DeviceData.Controls.Add( lbl_CountryId );
			grp_DeviceData.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			grp_DeviceData.Location = new Point( 12, 35 );
			grp_DeviceData.Name = "grp_DeviceData";
			grp_DeviceData.Padding = new Padding( 2 );
			grp_DeviceData.Size = new Size( 652, 439 );
			grp_DeviceData.TabIndex = 0;
			grp_DeviceData.TabStop = false;
			grp_DeviceData.Text = "Device Data";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			label2.ForeColor = Color.Blue;
			label2.Location = new Point( 225, 23 );
			label2.Name = "label2";
			label2.Size = new Size( 80, 15 );
			label2.TabIndex = 148;
			label2.Text = "Trailing digits";
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 123, 401 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 309, 23 );
			tbx_Messages.TabIndex = 146;
			tbx_Messages.TabStop = false;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font( "Segoe UI", 12.75F,    FontStyle.Bold  |  FontStyle.Underline , GraphicsUnit.Point );
			label1.ForeColor = Color.Blue;
			label1.Location = new Point( 5, 311 );
			label1.Name = "label1";
			label1.Size = new Size( 151, 23 );
			label1.TabIndex = 145;
			label1.Text = "Derived Numbers";
			// 
			// chk_X_Person
			// 
			chk_X_Person.AutoSize = true;
			chk_X_Person.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_X_Person.Location = new Point( 327, 144 );
			chk_X_Person.Name = "chk_X_Person";
			chk_X_Person.Size = new Size( 89, 21 );
			chk_X_Person.TabIndex = 144;
			chk_X_Person.Text = "X_Person?";
			chk_X_Person.UseVisualStyleBackColor = true;
			chk_X_Person.CheckedChanged +=  chk_X_Person_CheckedChanged ;
			// 
			// chk_Blocked
			// 
			chk_Blocked.AutoSize = true;
			chk_Blocked.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Blocked.Location = new Point( 327, 123 );
			chk_Blocked.Name = "chk_Blocked";
			chk_Blocked.Size = new Size( 81, 21 );
			chk_Blocked.TabIndex = 143;
			chk_Blocked.Text = "Blocked?";
			chk_Blocked.UseVisualStyleBackColor = true;
			chk_Blocked.CheckedChanged +=  chk_Blocked_CheckedChanged ;
			// 
			// chk_DefaultRow
			// 
			chk_DefaultRow.AutoSize = true;
			chk_DefaultRow.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_DefaultRow.Location = new Point( 327, 102 );
			chk_DefaultRow.Name = "chk_DefaultRow";
			chk_DefaultRow.Size = new Size( 109, 21 );
			chk_DefaultRow.TabIndex = 142;
			chk_DefaultRow.Text = "Default Row?";
			chk_DefaultRow.UseVisualStyleBackColor = true;
			chk_DefaultRow.CheckedChanged +=  chk_DefaultRow_CheckedChanged ;
			// 
			// chk_X_Family
			// 
			chk_X_Family.AutoSize = true;
			chk_X_Family.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_X_Family.Location = new Point( 327, 186 );
			chk_X_Family.Name = "chk_X_Family";
			chk_X_Family.Size = new Size( 88, 21 );
			chk_X_Family.TabIndex = 141;
			chk_X_Family.Text = "X_Family?";
			chk_X_Family.UseVisualStyleBackColor = true;
			chk_X_Family.CheckedChanged +=  chk_X_Family_CheckedChanged ;
			// 
			// chk_X_Group
			// 
			chk_X_Group.AutoSize = true;
			chk_X_Group.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_X_Group.Location = new Point( 327, 165 );
			chk_X_Group.Name = "chk_X_Group";
			chk_X_Group.Size = new Size( 85, 21 );
			chk_X_Group.TabIndex = 140;
			chk_X_Group.Text = "X_Group?";
			chk_X_Group.UseVisualStyleBackColor = true;
			chk_X_Group.CheckedChanged +=  chk_X_Group_CheckedChanged ;
			// 
			// chk_Selected
			// 
			chk_Selected.AutoSize = true;
			chk_Selected.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Selected.Location = new Point( 327, 81 );
			chk_Selected.Name = "chk_Selected";
			chk_Selected.Size = new Size( 84, 21 );
			chk_Selected.TabIndex = 139;
			chk_Selected.Text = "Selected?";
			chk_Selected.UseVisualStyleBackColor = true;
			chk_Selected.CheckedChanged +=  chk_Selected_CheckedChanged ;
			// 
			// cbx_DeviceType
			// 
			cbx_DeviceType.DropDownStyle = ComboBoxStyle.DropDownList;
			cbx_DeviceType.FormattingEnabled = true;
			cbx_DeviceType.Location = new Point( 130, 243 );
			cbx_DeviceType.Name = "cbx_DeviceType";
			cbx_DeviceType.Size = new Size( 190, 25 );
			cbx_DeviceType.TabIndex = 6;
			cbx_DeviceType.SelectedIndexChanged +=  cbx_DeviceType_SelectedIndexChanged ;
			// 
			// lbl_DeviceLocation
			// 
			lbl_DeviceLocation.AutoSize = true;
			lbl_DeviceLocation.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_DeviceLocation.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_DeviceLocation.Location = new Point( 9, 214 );
			lbl_DeviceLocation.Name = "lbl_DeviceLocation";
			lbl_DeviceLocation.Size = new Size( 115, 19 );
			lbl_DeviceLocation.TabIndex = 86;
			lbl_DeviceLocation.Text = "Device Location";
			lbl_DeviceLocation.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_DeviceType
			// 
			lbl_DeviceType.AutoSize = true;
			lbl_DeviceType.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_DeviceType.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_DeviceType.Location = new Point( 34, 246 );
			lbl_DeviceType.Name = "lbl_DeviceType";
			lbl_DeviceType.Size = new Size( 90, 19 );
			lbl_DeviceType.TabIndex = 85;
			lbl_DeviceType.Text = "Device Type";
			lbl_DeviceType.TextAlign = ContentAlignment.MiddleRight;
			// 
			// cbx_DeviceLocation
			// 
			cbx_DeviceLocation.DropDownStyle = ComboBoxStyle.DropDownList;
			cbx_DeviceLocation.FormattingEnabled = true;
			cbx_DeviceLocation.Location = new Point( 130, 211 );
			cbx_DeviceLocation.Name = "cbx_DeviceLocation";
			cbx_DeviceLocation.Size = new Size( 190, 25 );
			cbx_DeviceLocation.TabIndex = 5;
			cbx_DeviceLocation.SelectedIndexChanged +=  cbx_DeviceLocation_SelectedIndexChanged ;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_DbFunctions, mnu_FindDevice, mnu_FirstDevice, mnu_NextDevice, mnu_PreviousDevice, mnu_LastDevice, tbx_FindPk, tbx_PkDevice } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.Size = new Size( 676, 29 );
			mnu_Strip.TabIndex = 157;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_DbFunctions
			// 
			mnu_DbFunctions.DropDownItems.AddRange( new ToolStripItem[] { mnu_NewDevice, mnu_InsertDevice, mnu_UpdateDevice } );
			mnu_DbFunctions.Name = "mnu_DbFunctions";
			mnu_DbFunctions.Size = new Size( 36, 25 );
			mnu_DbFunctions.Text = "DB";
			mnu_DbFunctions.ToolTipText = "New, INSERT, UPDATE functions.";
			// 
			// mnu_NewDevice
			// 
			mnu_NewDevice.Name = "mnu_NewDevice";
			mnu_NewDevice.Size = new Size( 161, 22 );
			mnu_NewDevice.Text = "New Device";
			mnu_NewDevice.Click +=  mnu_NewDevice_Click ;
			// 
			// mnu_InsertDevice
			// 
			mnu_InsertDevice.Name = "mnu_InsertDevice";
			mnu_InsertDevice.Size = new Size( 161, 22 );
			mnu_InsertDevice.Text = "INSERT Device";
			mnu_InsertDevice.Click +=  mnu_InsertDevice_Click ;
			// 
			// mnu_UpdateDevice
			// 
			mnu_UpdateDevice.Name = "mnu_UpdateDevice";
			mnu_UpdateDevice.Size = new Size( 161, 22 );
			mnu_UpdateDevice.Text = "UPDATE Device";
			mnu_UpdateDevice.Click +=  mnu_UpdateDevice_Click ;
			// 
			// mnu_FindDevice
			// 
			mnu_FindDevice.Name = "mnu_FindDevice";
			mnu_FindDevice.Size = new Size( 84, 25 );
			mnu_FindDevice.Text = "Find Device";
			mnu_FindDevice.Click +=  mnu_FindDevice_Click ;
			// 
			// mnu_FirstDevice
			// 
			mnu_FirstDevice.Name = "mnu_FirstDevice";
			mnu_FirstDevice.Size = new Size( 48, 25 );
			mnu_FirstDevice.Text = "| n=1";
			mnu_FirstDevice.ToolTipText = "Move to first device in Device table.";
			mnu_FirstDevice.Click +=  mnu_FirstDevice_Click ;
			// 
			// mnu_NextDevice
			// 
			mnu_NextDevice.Name = "mnu_NextDevice";
			mnu_NextDevice.Size = new Size( 41, 25 );
			mnu_NextDevice.Text = "n+1";
			mnu_NextDevice.ToolTipText = "Move to the next device in the Device table.";
			mnu_NextDevice.Click +=  mnu_NextDevice_Click ;
			// 
			// mnu_PreviousDevice
			// 
			mnu_PreviousDevice.Name = "mnu_PreviousDevice";
			mnu_PreviousDevice.Size = new Size( 38, 25 );
			mnu_PreviousDevice.Text = "n-1";
			mnu_PreviousDevice.ToolTipText = "Move to the previous device in the Device table.";
			mnu_PreviousDevice.Click +=  mnu_PreviousDevice_Click ;
			// 
			// mnu_LastDevice
			// 
			mnu_LastDevice.Name = "mnu_LastDevice";
			mnu_LastDevice.Size = new Size( 45, 25 );
			mnu_LastDevice.Text = "nth |";
			mnu_LastDevice.ToolTipText = "Move to the current last device in the Device table.";
			mnu_LastDevice.Click +=  mnu_LastDevice_Click ;
			// 
			// tbx_FindPk
			// 
			tbx_FindPk.BorderStyle = BorderStyle.FixedSingle;
			tbx_FindPk.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_FindPk.Name = "tbx_FindPk";
			tbx_FindPk.Size = new Size( 100, 25 );
			tbx_FindPk.ToolTipText = "Insert Pk_Device + Return ...";
			tbx_FindPk.TextChanged +=  tbx_FindPk_TextChanged ;
			// 
			// tbx_PkDevice
			// 
			tbx_PkDevice.BackColor = Color.FromArgb(     255,     192,     192 );
			tbx_PkDevice.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PkDevice.Name = "tbx_PkDevice";
			tbx_PkDevice.ReadOnly = true;
			tbx_PkDevice.Size = new Size( 100, 25 );
			tbx_PkDevice.Text = "PK= ...";
			// 
			// FrmDevice
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_CloseForm;
			ClientSize = new Size( 676, 481 );
			Controls.Add( mnu_Strip );
			Controls.Add( grp_DeviceData );
			Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Name = "FrmDevice";
			SizeGripStyle = SizeGripStyle.Show;
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Devices...";
			grp_DeviceData.ResumeLayout( false );
			grp_DeviceData.PerformLayout();
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			ResumeLayout( false );
			PerformLayout();

		}

		#endregion
		private Button btn_CloseForm;
		private ComboBox cbx_Countries;
		private ComboBox cbx_DeviceLocation;
		private ComboBox cbx_DeviceType;
		private GroupBox grp_DeviceData;
		private Label lbl_CountryId;
		private Label lbl_LongAreaCode;
		private Label lbl_ShortAreaCode;
		private Label lbl_LeadingDigits;
		private Label lbl_TrailingDigits;
		private Label lbl_DeviceType;
		private Label lbl_DialNumber;
		private Label lbl_PickerNumber;
		private Label lbl_Note;
		private Label lbl_Search;
		private Label lbl_DeviceLocation;
		private ListBox lbx_MatchingDevices;
		private TextBox tbx_DialNumber;
		private TextBox tbx_LeadingDigits;
		private TextBox tbx_LongAreaCode;
		private TextBox tbx_Matches;
		private TextBox tbx_Notes;
		private TextBox tbx_PickerNumber;
		private TextBox tbx_ShortAreaCode;
		private TextBox tbx_TrailingDigits;
		private CheckBox chk_X_Person;
		private CheckBox chk_Blocked;
		private CheckBox chk_DefaultRow;
		private CheckBox chk_X_Family;
		private CheckBox chk_X_Group;
		private CheckBox chk_Selected;
		private Label label1;
		private TextBox tbx_Messages;
		private Label label2;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_DbFunctions;
		private ToolStripMenuItem mnu_NewDevice;
		private ToolStripMenuItem mnu_InsertDevice;
		private ToolStripMenuItem mnu_UpdateDevice;
		protected ToolStripMenuItem mnu_FindDevice;
		private ToolStripMenuItem mnu_FirstDevice;
		private ToolStripMenuItem mnu_NextDevice;
		private ToolStripMenuItem mnu_PreviousDevice;
		private ToolStripMenuItem mnu_LastDevice;
		private ToolStripTextBox tbx_FindPk;
		private ToolStripTextBox tbx_PkDevice;
	}
}
