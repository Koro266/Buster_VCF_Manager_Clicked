namespace CONTACTS.INTERFACE.FORMS
{
	public partial class FrmGroup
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
			lbx_MatchingGroups = new ListBox();
			chk_IsSupplier = new CheckBox();
			chk_IsInactive = new CheckBox();
			chk_IsBlocked = new CheckBox();
			chk_IsExport = new CheckBox();
			chk_IsSelected = new CheckBox();
			chk_IsDefaultGroup = new CheckBox();
			chk_IsWriter = new CheckBox();
			chk_IsTrade = new CheckBox();
			chk_IsStTheresa = new CheckBox();
			tbx_Messages = new TextBox();
			label3 = new Label();
			tbx_Matches = new TextBox();
			btn_CloseForm = new Button();
			lbl_Notes = new Label();
			tbx_Notes = new TextBox();
			cbx_GroupType = new ComboBox();
			dbx_CurrencyDate = new DateTimePicker();
			btn_CurrencyNow = new Button();
			lbl_CurrencyDate = new Label();
			lbl_GroupName = new Label();
			tbx_GroupName = new TextBox();
			lbl_GroupType = new Label();
			mnu_Strip = new MenuStrip();
			mnu_DbFunctions = new ToolStripMenuItem();
			mnu_NewGroup = new ToolStripMenuItem();
			mnu_InsertGroup = new ToolStripMenuItem();
			mnu_UpdateGroup = new ToolStripMenuItem();
			mnu_FindGroup = new ToolStripMenuItem();
			mnu_ExportGroup = new ToolStripMenuItem();
			mnu_ExportCurrentGroup = new ToolStripMenuItem();
			mnu_ExportRecentGroup_1 = new ToolStripMenuItem();
			mnu_ExportRecentGroup_7 = new ToolStripMenuItem();
			mnu_ExportRecentGroup_30 = new ToolStripMenuItem();
			mnu_ExportAllGroups = new ToolStripMenuItem();
			mnu_FirstGroup = new ToolStripMenuItem();
			mnu_NextGroup = new ToolStripMenuItem();
			mnu_PreviousGroup = new ToolStripMenuItem();
			mnu_LastGroup = new ToolStripMenuItem();
			mnu_Group_X = new ToolStripMenuItem();
			mnu_Group_X_Addresses = new ToolStripMenuItem();
			mnu_Group_X_Devices = new ToolStripMenuItem();
			mnu_Group_X_Tags = new ToolStripMenuItem();
			mnu_Group_X_Eddresses = new ToolStripMenuItem();
			mnu_Group_X_Websites = new ToolStripMenuItem();
			mnu_Group_X_Notes = new ToolStripMenuItem();
			tbx_FindPk = new ToolStripTextBox();
			tbx_PkGroup = new ToolStripTextBox();
			tool_Tips = new ToolTip( components );
			groupBox1 = new GroupBox();
			mnu_Strip.SuspendLayout();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// lbx_MatchingGroups
			// 
			lbx_MatchingGroups.BackColor = Color.MistyRose;
			lbx_MatchingGroups.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			lbx_MatchingGroups.ForeColor = Color.Blue;
			lbx_MatchingGroups.FormattingEnabled = true;
			lbx_MatchingGroups.ItemHeight = 15;
			lbx_MatchingGroups.Location = new Point( 553, 20 );
			lbx_MatchingGroups.Name = "lbx_MatchingGroups";
			lbx_MatchingGroups.Size = new Size( 278, 289 );
			lbx_MatchingGroups.TabIndex = 1;
			lbx_MatchingGroups.TabStop = false;
			lbx_MatchingGroups.SelectedIndexChanged +=  lbx_MatchingGroups_SelectedIndexChanged ;
			// 
			// chk_IsSupplier
			// 
			chk_IsSupplier.AutoSize = true;
			chk_IsSupplier.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsSupplier.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsSupplier.Location = new Point( 278, 235 );
			chk_IsSupplier.Name = "chk_IsSupplier";
			chk_IsSupplier.Size = new Size( 90, 23 );
			chk_IsSupplier.TabIndex = 138;
			chk_IsSupplier.Text = "Supplier?";
			chk_IsSupplier.UseVisualStyleBackColor = true;
			chk_IsSupplier.CheckedChanged +=  chk_IsSupplier_CheckedChanged ;
			// 
			// chk_IsInactive
			// 
			chk_IsInactive.AutoSize = true;
			chk_IsInactive.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsInactive.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsInactive.Location = new Point( 114, 281 );
			chk_IsInactive.Name = "chk_IsInactive";
			chk_IsInactive.Size = new Size( 86, 23 );
			chk_IsInactive.TabIndex = 137;
			chk_IsInactive.Text = "Inactive?";
			chk_IsInactive.UseVisualStyleBackColor = true;
			chk_IsInactive.CheckedChanged +=  chk_IsInactive_CheckedChanged ;
			// 
			// chk_IsBlocked
			// 
			chk_IsBlocked.AutoSize = true;
			chk_IsBlocked.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsBlocked.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsBlocked.Location = new Point( 114, 258 );
			chk_IsBlocked.Name = "chk_IsBlocked";
			chk_IsBlocked.Size = new Size( 88, 23 );
			chk_IsBlocked.TabIndex = 136;
			chk_IsBlocked.Text = "Blocked?";
			chk_IsBlocked.UseVisualStyleBackColor = true;
			chk_IsBlocked.CheckedChanged +=  chk_IsBlocked_CheckedChanged ;
			// 
			// chk_IsExport
			// 
			chk_IsExport.AutoSize = true;
			chk_IsExport.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsExport.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsExport.Location = new Point( 114, 235 );
			chk_IsExport.Name = "chk_IsExport";
			chk_IsExport.Size = new Size( 77, 23 );
			chk_IsExport.TabIndex = 135;
			chk_IsExport.Text = "Export?";
			chk_IsExport.UseVisualStyleBackColor = true;
			chk_IsExport.CheckedChanged +=  chk_IsExport_CheckedChanged ;
			// 
			// chk_IsSelected
			// 
			chk_IsSelected.AutoSize = true;
			chk_IsSelected.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsSelected.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsSelected.Location = new Point( 114, 189 );
			chk_IsSelected.Name = "chk_IsSelected";
			chk_IsSelected.Size = new Size( 91, 23 );
			chk_IsSelected.TabIndex = 134;
			chk_IsSelected.Text = "Selected?";
			chk_IsSelected.UseVisualStyleBackColor = true;
			chk_IsSelected.CheckedChanged +=  chk_IsSelected_CheckedChanged ;
			// 
			// chk_IsDefaultGroup
			// 
			chk_IsDefaultGroup.AutoSize = true;
			chk_IsDefaultGroup.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsDefaultGroup.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsDefaultGroup.Location = new Point( 114, 212 );
			chk_IsDefaultGroup.Name = "chk_IsDefaultGroup";
			chk_IsDefaultGroup.Size = new Size( 128, 23 );
			chk_IsDefaultGroup.TabIndex = 133;
			chk_IsDefaultGroup.Text = "Default Group?";
			chk_IsDefaultGroup.UseVisualStyleBackColor = true;
			chk_IsDefaultGroup.CheckedChanged +=  chk_IsDefaultGroup_CheckedChanged ;
			// 
			// chk_IsWriter
			// 
			chk_IsWriter.AutoSize = true;
			chk_IsWriter.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsWriter.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsWriter.Location = new Point( 278, 258 );
			chk_IsWriter.Name = "chk_IsWriter";
			chk_IsWriter.Size = new Size( 84, 23 );
			chk_IsWriter.TabIndex = 129;
			chk_IsWriter.Text = "Writing?";
			chk_IsWriter.UseVisualStyleBackColor = true;
			chk_IsWriter.CheckedChanged +=  chk_IsWriter_CheckedChanged ;
			// 
			// chk_IsTrade
			// 
			chk_IsTrade.AutoSize = true;
			chk_IsTrade.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsTrade.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsTrade.Location = new Point( 278, 212 );
			chk_IsTrade.Name = "chk_IsTrade";
			chk_IsTrade.Size = new Size( 72, 23 );
			chk_IsTrade.TabIndex = 132;
			chk_IsTrade.Text = "Trade?";
			chk_IsTrade.UseVisualStyleBackColor = true;
			chk_IsTrade.CheckedChanged +=  chk_IsTrade_CheckedChanged ;
			// 
			// chk_IsStTheresa
			// 
			chk_IsStTheresa.AutoSize = true;
			chk_IsStTheresa.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsStTheresa.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsStTheresa.Location = new Point( 278, 189 );
			chk_IsStTheresa.Name = "chk_IsStTheresa";
			chk_IsStTheresa.Size = new Size( 112, 23 );
			chk_IsStTheresa.TabIndex = 131;
			chk_IsStTheresa.Text = "St Theresa's?";
			chk_IsStTheresa.UseVisualStyleBackColor = true;
			chk_IsStTheresa.CheckedChanged +=  chk_IsStTheresa_CheckedChanged ;
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 114, 317 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 578, 23 );
			tbx_Messages.TabIndex = 121;
			tbx_Messages.TabStop = false;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			label3.ForeColor = Color.Blue;
			label3.Location = new Point( 33, 34 );
			label3.Name = "label3";
			label3.Size = new Size( 78, 19 );
			label3.TabIndex = 120;
			label3.Text = "Pre-Find...";
			// 
			// tbx_Matches
			// 
			tbx_Matches.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Matches.Location = new Point( 115, 31 );
			tbx_Matches.Name = "tbx_Matches";
			tbx_Matches.Size = new Size( 122, 23 );
			tbx_Matches.TabIndex = 119;
			tool_Tips.SetToolTip( tbx_Matches, "Assist in avoiding entering duplicate records." );
			tbx_Matches.TextChanged +=  tbx_Matches_TextChanged ;
			// 
			// btn_CloseForm
			// 
			btn_CloseForm.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_CloseForm.ForeColor = Color.Maroon;
			btn_CloseForm.Location = new Point( 698, 315 );
			btn_CloseForm.Name = "btn_CloseForm";
			btn_CloseForm.Size = new Size( 133, 28 );
			btn_CloseForm.TabIndex = 15;
			btn_CloseForm.Text = "Close";
			btn_CloseForm.UseVisualStyleBackColor = true;
			btn_CloseForm.Click +=  btn_CloseForm_Click ;
			// 
			// lbl_Notes
			// 
			lbl_Notes.AutoSize = true;
			lbl_Notes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Notes.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Notes.Location = new Point( 63, 123 );
			lbl_Notes.Name = "lbl_Notes";
			lbl_Notes.Size = new Size( 48, 19 );
			lbl_Notes.TabIndex = 23;
			lbl_Notes.Text = "Notes";
			// 
			// tbx_Notes
			// 
			tbx_Notes.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Notes.Location = new Point( 115, 121 );
			tbx_Notes.Name = "tbx_Notes";
			tbx_Notes.Size = new Size( 421, 23 );
			tbx_Notes.TabIndex = 2;
			tbx_Notes.TextChanged +=  tbx_Notes_TextChanged ;
			tbx_Notes.Enter +=  tbx_Notes_Enter ;
			tbx_Notes.Leave +=  tbx_Notes_Leave ;
			// 
			// cbx_GroupType
			// 
			cbx_GroupType.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_GroupType.FormattingEnabled = true;
			cbx_GroupType.Location = new Point( 115, 90 );
			cbx_GroupType.Name = "cbx_GroupType";
			cbx_GroupType.Size = new Size( 421, 25 );
			cbx_GroupType.TabIndex = 1;
			cbx_GroupType.SelectedIndexChanged +=  cbx_GroupType_SelectedIndexChanged ;
			// 
			// dbx_CurrencyDate
			// 
			dbx_CurrencyDate.CustomFormat = "ddd, d MMM yyyy HH:mm";
			dbx_CurrencyDate.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_CurrencyDate.Format = DateTimePickerFormat.Custom;
			dbx_CurrencyDate.Location = new Point( 115, 151 );
			dbx_CurrencyDate.Name = "dbx_CurrencyDate";
			dbx_CurrencyDate.Size = new Size( 219, 23 );
			dbx_CurrencyDate.TabIndex = 3;
			dbx_CurrencyDate.ValueChanged +=  dbx_CurrencyDate_ValueChanged ;
			// 
			// btn_CurrencyNow
			// 
			btn_CurrencyNow.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_CurrencyNow.ForeColor = Color.Maroon;
			btn_CurrencyNow.Location = new Point( 340, 150 );
			btn_CurrencyNow.Name = "btn_CurrencyNow";
			btn_CurrencyNow.Size = new Size( 50, 25 );
			btn_CurrencyNow.TabIndex = 4;
			btn_CurrencyNow.Text = "Now";
			tool_Tips.SetToolTip( btn_CurrencyNow, "Resets currency date to date/time now." );
			btn_CurrencyNow.UseVisualStyleBackColor = true;
			btn_CurrencyNow.Click +=  btn_CurrencyNow_Click ;
			// 
			// lbl_CurrencyDate
			// 
			lbl_CurrencyDate.AutoSize = true;
			lbl_CurrencyDate.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_CurrencyDate.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_CurrencyDate.Location = new Point( 7, 154 );
			lbl_CurrencyDate.Name = "lbl_CurrencyDate";
			lbl_CurrencyDate.Size = new Size( 104, 19 );
			lbl_CurrencyDate.TabIndex = 21;
			lbl_CurrencyDate.Text = "Currency Date";
			lbl_CurrencyDate.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_GroupName
			// 
			lbl_GroupName.AutoSize = true;
			lbl_GroupName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_GroupName.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_GroupName.Location = new Point( 16, 63 );
			lbl_GroupName.Name = "lbl_GroupName";
			lbl_GroupName.Size = new Size( 95, 19 );
			lbl_GroupName.TabIndex = 7;
			lbl_GroupName.Text = "Group Name";
			// 
			// tbx_GroupName
			// 
			tbx_GroupName.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_GroupName.Location = new Point( 115, 60 );
			tbx_GroupName.Name = "tbx_GroupName";
			tbx_GroupName.Size = new Size( 421, 25 );
			tbx_GroupName.TabIndex = 0;
			tbx_GroupName.TextChanged +=  tbx_GroupName_TextChanged ;
			tbx_GroupName.Enter +=  tbx_GroupName_Enter ;
			tbx_GroupName.Leave +=  tbx_GroupName_Leave ;
			// 
			// lbl_GroupType
			// 
			lbl_GroupType.AutoSize = true;
			lbl_GroupType.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_GroupType.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_GroupType.Location = new Point( 24, 93 );
			lbl_GroupType.Name = "lbl_GroupType";
			lbl_GroupType.Size = new Size( 87, 19 );
			lbl_GroupType.TabIndex = 5;
			lbl_GroupType.Text = "Group Type";
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_DbFunctions, mnu_FindGroup, mnu_ExportGroup, mnu_FirstGroup, mnu_NextGroup, mnu_PreviousGroup, mnu_LastGroup, mnu_Group_X, tbx_FindPk, tbx_PkGroup } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.Size = new Size( 872, 29 );
			mnu_Strip.TabIndex = 2;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_DbFunctions
			// 
			mnu_DbFunctions.DropDownItems.AddRange( new ToolStripItem[] { mnu_NewGroup, mnu_InsertGroup, mnu_UpdateGroup } );
			mnu_DbFunctions.Name = "mnu_DbFunctions";
			mnu_DbFunctions.Size = new Size( 36, 25 );
			mnu_DbFunctions.Text = "DB";
			mnu_DbFunctions.ToolTipText = "New, INSERT, UPDATE functions.";
			// 
			// mnu_NewGroup
			// 
			mnu_NewGroup.Name = "mnu_NewGroup";
			mnu_NewGroup.Size = new Size( 157, 22 );
			mnu_NewGroup.Text = "New Group";
			mnu_NewGroup.ToolTipText = "Creates a 'draft' Group.";
			mnu_NewGroup.Click +=  mnu_NewGroup_Click ;
			// 
			// mnu_InsertGroup
			// 
			mnu_InsertGroup.Name = "mnu_InsertGroup";
			mnu_InsertGroup.Size = new Size( 157, 22 );
			mnu_InsertGroup.Text = "INSERT Group";
			mnu_InsertGroup.ToolTipText = "INSERTS unsaved group to DB.";
			mnu_InsertGroup.Click +=  mnu_InsertGroup_Click ;
			// 
			// mnu_UpdateGroup
			// 
			mnu_UpdateGroup.Name = "mnu_UpdateGroup";
			mnu_UpdateGroup.Size = new Size( 157, 22 );
			mnu_UpdateGroup.Text = "UPDATE Group";
			mnu_UpdateGroup.ToolTipText = "Updates an existing DB Group.";
			mnu_UpdateGroup.Click +=  mnu_UpdateGroup_Click ;
			// 
			// mnu_FindGroup
			// 
			mnu_FindGroup.Name = "mnu_FindGroup";
			mnu_FindGroup.Size = new Size( 80, 25 );
			mnu_FindGroup.Text = "Find Group";
			mnu_FindGroup.ToolTipText = "Opens the Find Group form.";
			mnu_FindGroup.Click +=  mnu_FindGroup_Click ;
			// 
			// mnu_ExportGroup
			// 
			mnu_ExportGroup.DropDownItems.AddRange( new ToolStripItem[] { mnu_ExportCurrentGroup, mnu_ExportRecentGroup_1, mnu_ExportRecentGroup_7, mnu_ExportRecentGroup_30, mnu_ExportAllGroups } );
			mnu_ExportGroup.Name = "mnu_ExportGroup";
			mnu_ExportGroup.Size = new Size( 56, 25 );
			mnu_ExportGroup.Text = "Export";
			mnu_ExportGroup.ToolTipText = "Export-to-VCF options";
			// 
			// mnu_ExportCurrentGroup
			// 
			mnu_ExportCurrentGroup.Name = "mnu_ExportCurrentGroup";
			mnu_ExportCurrentGroup.Size = new Size( 184, 22 );
			mnu_ExportCurrentGroup.Text = "This Group";
			mnu_ExportCurrentGroup.ToolTipText = "Export the currently displayed Group.";
			mnu_ExportCurrentGroup.Click +=  mnu_ExportCurrentGroup_Click ;
			// 
			// mnu_ExportRecentGroup_1
			// 
			mnu_ExportRecentGroup_1.Name = "mnu_ExportRecentGroup_1";
			mnu_ExportRecentGroup_1.Size = new Size( 184, 22 );
			mnu_ExportRecentGroup_1.Text = "Updated yesterday";
			mnu_ExportRecentGroup_1.ToolTipText = "Exports Groups with a currency date after yesterday.";
			mnu_ExportRecentGroup_1.Click +=  mnu_ExportRecentGroup_1_Click ;
			// 
			// mnu_ExportRecentGroup_7
			// 
			mnu_ExportRecentGroup_7.Name = "mnu_ExportRecentGroup_7";
			mnu_ExportRecentGroup_7.Size = new Size( 184, 22 );
			mnu_ExportRecentGroup_7.Text = "Updated last week";
			mnu_ExportRecentGroup_7.ToolTipText = "Exports Groups with a currency date after 7 days ago.";
			mnu_ExportRecentGroup_7.Click +=  mnu_ExportRecentGroup_7_Click ;
			// 
			// mnu_ExportRecentGroup_30
			// 
			mnu_ExportRecentGroup_30.Name = "mnu_ExportRecentGroup_30";
			mnu_ExportRecentGroup_30.Size = new Size( 184, 22 );
			mnu_ExportRecentGroup_30.Text = "Updated last month";
			mnu_ExportRecentGroup_30.ToolTipText = "Exports Groups with a currency date after 30 days ago.";
			mnu_ExportRecentGroup_30.Click +=  mnu_ExportRecentGroup_30_Click ;
			// 
			// mnu_ExportAllGroups
			// 
			mnu_ExportAllGroups.Name = "mnu_ExportAllGroups";
			mnu_ExportAllGroups.Size = new Size( 184, 22 );
			mnu_ExportAllGroups.Text = "Export All";
			mnu_ExportAllGroups.ToolTipText = "Exports all Groups.";
			mnu_ExportAllGroups.Click +=  mnu_ExportAllGroups_Click ;
			// 
			// mnu_FirstGroup
			// 
			mnu_FirstGroup.Name = "mnu_FirstGroup";
			mnu_FirstGroup.Size = new Size( 56, 25 );
			mnu_FirstGroup.Text = "|> n=1";
			mnu_FirstGroup.ToolTipText = "Move to first group in Group table.";
			mnu_FirstGroup.Click +=  mnu_FirstGroup_Click ;
			// 
			// mnu_NextGroup
			// 
			mnu_NextGroup.Name = "mnu_NextGroup";
			mnu_NextGroup.Size = new Size( 41, 25 );
			mnu_NextGroup.Text = "n+1";
			mnu_NextGroup.ToolTipText = "Move to the next group in the Group table.";
			mnu_NextGroup.Click +=  mnu_NextGroup_Click ;
			// 
			// mnu_PreviousGroup
			// 
			mnu_PreviousGroup.Name = "mnu_PreviousGroup";
			mnu_PreviousGroup.Size = new Size( 38, 25 );
			mnu_PreviousGroup.Text = "n-1";
			mnu_PreviousGroup.ToolTipText = "Move to the previous group in the Group table.";
			mnu_PreviousGroup.Click +=  mnu_PreviousGroup_Click ;
			// 
			// mnu_LastGroup
			// 
			mnu_LastGroup.Name = "mnu_LastGroup";
			mnu_LastGroup.Size = new Size( 53, 25 );
			mnu_LastGroup.Text = "nth <|";
			mnu_LastGroup.ToolTipText = "Move to the current last group in the Group table.";
			mnu_LastGroup.Click +=  mnu_LastGroup_Click ;
			// 
			// mnu_Group_X
			// 
			mnu_Group_X.DropDownItems.AddRange( new ToolStripItem[] { mnu_Group_X_Addresses, mnu_Group_X_Devices, mnu_Group_X_Tags, mnu_Group_X_Eddresses, mnu_Group_X_Websites, mnu_Group_X_Notes } );
			mnu_Group_X.Name = "mnu_Group_X";
			mnu_Group_X.Size = new Size( 67, 25 );
			mnu_Group_X.Text = "Group_X";
			mnu_Group_X.ToolTipText = "Group_X ... connections.";
			// 
			// mnu_Group_X_Addresses
			// 
			mnu_Group_X_Addresses.Name = "mnu_Group_X_Addresses";
			mnu_Group_X_Addresses.Size = new Size( 120, 22 );
			mnu_Group_X_Addresses.Text = "Address";
			mnu_Group_X_Addresses.ToolTipText = "Group_X_Address connections.";
			mnu_Group_X_Addresses.Click +=  mnu_Group_X_Addresses_Click ;
			// 
			// mnu_Group_X_Devices
			// 
			mnu_Group_X_Devices.Name = "mnu_Group_X_Devices";
			mnu_Group_X_Devices.Size = new Size( 120, 22 );
			mnu_Group_X_Devices.Text = "Device";
			mnu_Group_X_Devices.ToolTipText = "Group_X_Device connections.";
			mnu_Group_X_Devices.Click +=  mnu_Group_X_Devices_Click ;
			// 
			// mnu_Group_X_Tags
			// 
			mnu_Group_X_Tags.Name = "mnu_Group_X_Tags";
			mnu_Group_X_Tags.Size = new Size( 120, 22 );
			mnu_Group_X_Tags.Text = "Tag";
			mnu_Group_X_Tags.ToolTipText = "Group_X_Tags connections.";
			mnu_Group_X_Tags.Click +=  mnu_Group_X_Tags_Click ;
			// 
			// mnu_Group_X_Eddresses
			// 
			mnu_Group_X_Eddresses.Enabled = false;
			mnu_Group_X_Eddresses.Name = "mnu_Group_X_Eddresses";
			mnu_Group_X_Eddresses.Size = new Size( 120, 22 );
			mnu_Group_X_Eddresses.Text = "Eddress";
			mnu_Group_X_Eddresses.ToolTipText = "Group_X_Eddress connections.";
			mnu_Group_X_Eddresses.Click +=  mnu_Group_X_Eddresses_Click ;
			// 
			// mnu_Group_X_Websites
			// 
			mnu_Group_X_Websites.Enabled = false;
			mnu_Group_X_Websites.Name = "mnu_Group_X_Websites";
			mnu_Group_X_Websites.Size = new Size( 120, 22 );
			mnu_Group_X_Websites.Text = "Website";
			mnu_Group_X_Websites.ToolTipText = "Group_X_Website connections.";
			mnu_Group_X_Websites.Click +=  mnu_Group_X_Websites_Click ;
			// 
			// mnu_Group_X_Notes
			// 
			mnu_Group_X_Notes.Enabled = false;
			mnu_Group_X_Notes.Name = "mnu_Group_X_Notes";
			mnu_Group_X_Notes.Size = new Size( 120, 22 );
			mnu_Group_X_Notes.Text = "Notes";
			mnu_Group_X_Notes.ToolTipText = "Group_X_Notes connections.";
			mnu_Group_X_Notes.Click +=  mnu_Group_X_Notes_Click ;
			// 
			// tbx_FindPk
			// 
			tbx_FindPk.BorderStyle = BorderStyle.FixedSingle;
			tbx_FindPk.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_FindPk.Name = "tbx_FindPk";
			tbx_FindPk.Size = new Size( 128, 25 );
			tbx_FindPk.ToolTipText = "Insert PK: incremental finder.  ";
			tbx_FindPk.TextChanged +=  tbx_FindPk_TextChanged ;
			// 
			// tbx_PkGroup
			// 
			tbx_PkGroup.BackColor = Color.FromArgb(     255,     192,     192 );
			tbx_PkGroup.BorderStyle = BorderStyle.FixedSingle;
			tbx_PkGroup.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PkGroup.Name = "tbx_PkGroup";
			tbx_PkGroup.Size = new Size( 128, 25 );
			tbx_PkGroup.Text = "PK = ...";
			tbx_PkGroup.ToolTipText = "PK of the current Group row.";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add( tbx_Matches );
			groupBox1.Controls.Add( chk_IsSupplier );
			groupBox1.Controls.Add( lbx_MatchingGroups );
			groupBox1.Controls.Add( btn_CloseForm );
			groupBox1.Controls.Add( chk_IsInactive );
			groupBox1.Controls.Add( lbl_Notes );
			groupBox1.Controls.Add( chk_IsBlocked );
			groupBox1.Controls.Add( label3 );
			groupBox1.Controls.Add( tbx_GroupName );
			groupBox1.Controls.Add( tbx_Notes );
			groupBox1.Controls.Add( chk_IsExport );
			groupBox1.Controls.Add( tbx_Messages );
			groupBox1.Controls.Add( lbl_GroupType );
			groupBox1.Controls.Add( cbx_GroupType );
			groupBox1.Controls.Add( chk_IsSelected );
			groupBox1.Controls.Add( chk_IsStTheresa );
			groupBox1.Controls.Add( lbl_GroupName );
			groupBox1.Controls.Add( dbx_CurrencyDate );
			groupBox1.Controls.Add( chk_IsDefaultGroup );
			groupBox1.Controls.Add( chk_IsTrade );
			groupBox1.Controls.Add( lbl_CurrencyDate );
			groupBox1.Controls.Add( btn_CurrencyNow );
			groupBox1.Controls.Add( chk_IsWriter );
			groupBox1.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			groupBox1.Location = new Point( 12, 42 );
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size( 847, 353 );
			groupBox1.TabIndex = 139;
			groupBox1.TabStop = false;
			groupBox1.Text = "Group Manager";
			// 
			// FrmGroup
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_CloseForm;
			ClientSize = new Size( 872, 406 );
			Controls.Add( groupBox1 );
			Controls.Add( mnu_Strip );
			Name = "FrmGroup";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Group Manager";
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			groupBox1.ResumeLayout( false );
			groupBox1.PerformLayout();
			ResumeLayout( false );
			PerformLayout();

		}

		#endregion
		private ListBox lbx_MatchingGroups;
		private ComboBox cbx_GroupType;
		private DateTimePicker dbx_CurrencyDate;
		private Button btn_CurrencyNow;
		private Label lbl_CurrencyDate;
		private Label lbl_GroupName;
		private TextBox tbx_GroupName;
		private Label lbl_GroupType;
		private Label lbl_Notes;
		private TextBox tbx_Notes;
		private Button btn_CloseForm;
		private Label label3;
		private TextBox tbx_Matches;
		private TextBox tbx_Messages;
		private CheckBox chk_IsSupplier;
		private CheckBox chk_IsInactive;
		private CheckBox chk_IsBlocked;
		private CheckBox chk_IsExport;
		private CheckBox chk_IsSelected;
		private CheckBox chk_IsDefaultGroup;
		private CheckBox chk_IsWriter;
		private CheckBox chk_IsTrade;
		private CheckBox chk_IsStTheresa;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_DbFunctions;
		private ToolStripMenuItem mnu_NewGroup;
		private ToolStripMenuItem mnu_InsertGroup;
		private ToolStripMenuItem mnu_UpdateGroup;
		protected ToolStripMenuItem mnu_FindGroup;
		private ToolStripMenuItem mnu_ExportGroup;
		private ToolStripMenuItem mnu_ExportCurrentGroup;
		private ToolStripMenuItem mnu_ExportRecentGroup_1;
		private ToolStripMenuItem mnu_ExportRecentGroup_7;
		private ToolStripMenuItem mnu_ExportRecentGroup_30;
		private ToolStripMenuItem mnu_ExportAllGroups;
		private ToolStripMenuItem mnu_FirstGroup;
		private ToolStripMenuItem mnu_NextGroup;
		private ToolStripMenuItem mnu_PreviousGroup;
		private ToolStripMenuItem mnu_LastGroup;
		private ToolStripMenuItem mnu_Group_X;
		private ToolStripMenuItem mnu_Group_X_Addresses;
		private ToolStripMenuItem mnu_Group_X_Devices;
		private ToolStripMenuItem mnu_Group_X_Tags;
		private ToolStripMenuItem mnu_Group_X_Eddresses;
		private ToolStripMenuItem mnu_Group_X_Websites;
		private ToolStripMenuItem mnu_Group_X_Notes;
		private ToolStripTextBox tbx_FindPk;
		private ToolStripTextBox tbx_PkGroup;
		private ToolTip tool_Tips;
		private GroupBox groupBox1;
	}
}