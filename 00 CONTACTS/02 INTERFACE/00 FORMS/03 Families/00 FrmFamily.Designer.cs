namespace CONTACTS.INTERFACE.FORMS
{
	public partial class FrmFamily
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
			box_FamilyData = new GroupBox();
			chk_IsExChristmas = new CheckBox();
			chk_IsInactive = new CheckBox();
			chk_IsBlocked = new CheckBox();
			chk_IsExport = new CheckBox();
			chk_IsSelected = new CheckBox();
			tbx_Messages = new TextBox();
			label3 = new Label();
			btn_TriggerDerivation = new Button();
			label2 = new Label();
			tbx_LeftPersonName = new TextBox();
			tbx_RightPersonName = new TextBox();
			label1 = new Label();
			chk_IsDefaultFamily = new CheckBox();
			tbx_Matches = new TextBox();
			lbx_MatchingFamilies = new ListBox();
			btn_ClearWeddingDate = new Button();
			chk_IsDissolved = new CheckBox();
			lbl_Notes = new Label();
			tbx_SortableName = new TextBox();
			lbl_FamilyType = new Label();
			tbx_FamilyName = new TextBox();
			cbx_FamilyType = new ComboBox();
			lbl_SortableName = new Label();
			tbx_Notes = new TextBox();
			btn_CloseForm = new Button();
			tbx_JointName = new TextBox();
			lbl_JointName = new Label();
			chk_IsChristmas = new CheckBox();
			tbx_NaturalName = new TextBox();
			chk_IsStTheresa = new CheckBox();
			lbl_NaturalName = new Label();
			chk_IsCorlettRd = new CheckBox();
			tbx_PostalName = new TextBox();
			lbl_PostalName = new Label();
			lbl_RightPersonName = new Label();
			lbl_LeftPersonName = new Label();
			dbx_CurrencyDate = new DateTimePicker();
			dbx_WeddingDate = new DateTimePicker();
			btn_CurrencyNow = new Button();
			lbl_CurrencyDate = new Label();
			lbl_WeddingDate = new Label();
			tool_Tips = new ToolTip( components );
			mnu_Strip = new MenuStrip();
			mnu_DbFunctions = new ToolStripMenuItem();
			mnu_NewFamily = new ToolStripMenuItem();
			mnu_InsertFamily = new ToolStripMenuItem();
			mnu_UpdateFamily = new ToolStripMenuItem();
			mnu_FindFamily = new ToolStripMenuItem();
			mnu_ExportFamily = new ToolStripMenuItem();
			mnu_ExportCurrentFamily = new ToolStripMenuItem();
			mnu_ExportRecentFamily_1 = new ToolStripMenuItem();
			mnu_ExportRecentFamily_7 = new ToolStripMenuItem();
			mnu_ExportRecentFamily_30 = new ToolStripMenuItem();
			mnu_ExportAllFamilys = new ToolStripMenuItem();
			mnu_FirstFamily = new ToolStripMenuItem();
			mnu_NextFamily = new ToolStripMenuItem();
			mnu_PreviousFamily = new ToolStripMenuItem();
			mnu_LastFamily = new ToolStripMenuItem();
			mnu_Family_X = new ToolStripMenuItem();
			mnu_Family_X_Addresses = new ToolStripMenuItem();
			mnu_Family_X_Devices = new ToolStripMenuItem();
			mnu_Family_X_Tags = new ToolStripMenuItem();
			mnu_Family_X_Eddresses = new ToolStripMenuItem();
			mnu_Family_X_Websites = new ToolStripMenuItem();
			mnu_Family_X_Notes = new ToolStripMenuItem();
			tbx_FindPk = new ToolStripTextBox();
			tbx_PkFamily = new ToolStripTextBox();
			box_FamilyData.SuspendLayout();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// box_FamilyData
			// 
			box_FamilyData.Controls.Add( chk_IsExChristmas );
			box_FamilyData.Controls.Add( chk_IsInactive );
			box_FamilyData.Controls.Add( chk_IsBlocked );
			box_FamilyData.Controls.Add( chk_IsExport );
			box_FamilyData.Controls.Add( chk_IsSelected );
			box_FamilyData.Controls.Add( tbx_Messages );
			box_FamilyData.Controls.Add( label3 );
			box_FamilyData.Controls.Add( btn_TriggerDerivation );
			box_FamilyData.Controls.Add( label2 );
			box_FamilyData.Controls.Add( tbx_LeftPersonName );
			box_FamilyData.Controls.Add( tbx_RightPersonName );
			box_FamilyData.Controls.Add( label1 );
			box_FamilyData.Controls.Add( chk_IsDefaultFamily );
			box_FamilyData.Controls.Add( tbx_Matches );
			box_FamilyData.Controls.Add( lbx_MatchingFamilies );
			box_FamilyData.Controls.Add( btn_ClearWeddingDate );
			box_FamilyData.Controls.Add( chk_IsDissolved );
			box_FamilyData.Controls.Add( lbl_Notes );
			box_FamilyData.Controls.Add( tbx_SortableName );
			box_FamilyData.Controls.Add( lbl_FamilyType );
			box_FamilyData.Controls.Add( tbx_FamilyName );
			box_FamilyData.Controls.Add( cbx_FamilyType );
			box_FamilyData.Controls.Add( lbl_SortableName );
			box_FamilyData.Controls.Add( tbx_Notes );
			box_FamilyData.Controls.Add( btn_CloseForm );
			box_FamilyData.Controls.Add( tbx_JointName );
			box_FamilyData.Controls.Add( lbl_JointName );
			box_FamilyData.Controls.Add( chk_IsChristmas );
			box_FamilyData.Controls.Add( tbx_NaturalName );
			box_FamilyData.Controls.Add( chk_IsStTheresa );
			box_FamilyData.Controls.Add( lbl_NaturalName );
			box_FamilyData.Controls.Add( chk_IsCorlettRd );
			box_FamilyData.Controls.Add( tbx_PostalName );
			box_FamilyData.Controls.Add( lbl_PostalName );
			box_FamilyData.Controls.Add( lbl_RightPersonName );
			box_FamilyData.Controls.Add( lbl_LeftPersonName );
			box_FamilyData.Controls.Add( dbx_CurrencyDate );
			box_FamilyData.Controls.Add( dbx_WeddingDate );
			box_FamilyData.Controls.Add( btn_CurrencyNow );
			box_FamilyData.Controls.Add( lbl_CurrencyDate );
			box_FamilyData.Controls.Add( lbl_WeddingDate );
			box_FamilyData.FlatStyle = FlatStyle.Flat;
			box_FamilyData.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			box_FamilyData.Location = new Point( 12, 32 );
			box_FamilyData.Name = "box_FamilyData";
			box_FamilyData.Size = new Size( 920, 546 );
			box_FamilyData.TabIndex = 0;
			box_FamilyData.TabStop = false;
			box_FamilyData.Text = "Family Manager";
			// 
			// chk_IsExChristmas
			// 
			chk_IsExChristmas.AutoSize = true;
			chk_IsExChristmas.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsExChristmas.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsExChristmas.Location = new Point( 316, 249 );
			chk_IsExChristmas.Name = "chk_IsExChristmas";
			chk_IsExChristmas.Size = new Size( 121, 23 );
			chk_IsExChristmas.TabIndex = 128;
			chk_IsExChristmas.Text = "ex-Christmas?";
			chk_IsExChristmas.UseVisualStyleBackColor = true;
			chk_IsExChristmas.CheckedChanged +=  chk_IsExChristmas_CheckedChanged ;
			// 
			// chk_IsInactive
			// 
			chk_IsInactive.AutoSize = true;
			chk_IsInactive.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsInactive.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsInactive.Location = new Point( 172, 306 );
			chk_IsInactive.Name = "chk_IsInactive";
			chk_IsInactive.Size = new Size( 86, 23 );
			chk_IsInactive.TabIndex = 127;
			chk_IsInactive.Text = "Inactive?";
			chk_IsInactive.UseVisualStyleBackColor = true;
			chk_IsInactive.CheckedChanged +=  chk_IsInactive_CheckedChanged ;
			// 
			// chk_IsBlocked
			// 
			chk_IsBlocked.AutoSize = true;
			chk_IsBlocked.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsBlocked.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsBlocked.Location = new Point( 172, 287 );
			chk_IsBlocked.Name = "chk_IsBlocked";
			chk_IsBlocked.Size = new Size( 88, 23 );
			chk_IsBlocked.TabIndex = 126;
			chk_IsBlocked.Text = "Blocked?";
			chk_IsBlocked.UseVisualStyleBackColor = true;
			chk_IsBlocked.CheckedChanged +=  chk_IsBlocked_CheckedChanged ;
			// 
			// chk_IsExport
			// 
			chk_IsExport.AutoSize = true;
			chk_IsExport.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsExport.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsExport.Location = new Point( 172, 268 );
			chk_IsExport.Name = "chk_IsExport";
			chk_IsExport.Size = new Size( 77, 23 );
			chk_IsExport.TabIndex = 125;
			chk_IsExport.Text = "Export?";
			chk_IsExport.UseVisualStyleBackColor = true;
			chk_IsExport.CheckedChanged +=  chk_IsExport_CheckedChanged ;
			// 
			// chk_IsSelected
			// 
			chk_IsSelected.AutoSize = true;
			chk_IsSelected.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsSelected.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsSelected.Location = new Point( 172, 230 );
			chk_IsSelected.Name = "chk_IsSelected";
			chk_IsSelected.Size = new Size( 91, 23 );
			chk_IsSelected.TabIndex = 124;
			chk_IsSelected.Text = "Selected?";
			chk_IsSelected.UseVisualStyleBackColor = true;
			chk_IsSelected.CheckedChanged +=  chk_IsSelected_CheckedChanged ;
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI Black", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 171, 503 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 592, 25 );
			tbx_Messages.TabIndex = 123;
			tbx_Messages.TabStop = false;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			label3.ForeColor = Color.Blue;
			label3.Location = new Point( 89, 27 );
			label3.Name = "label3";
			label3.Size = new Size( 78, 19 );
			label3.TabIndex = 116;
			label3.Text = "Pre-Find...";
			// 
			// btn_TriggerDerivation
			// 
			btn_TriggerDerivation.BackColor = Color.FromArgb(     255,     255,     192 );
			btn_TriggerDerivation.FlatStyle = FlatStyle.Popup;
			btn_TriggerDerivation.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_TriggerDerivation.ForeColor = Color.Maroon;
			btn_TriggerDerivation.Location = new Point( 589, 358 );
			btn_TriggerDerivation.Name = "btn_TriggerDerivation";
			btn_TriggerDerivation.Size = new Size( 20, 23 );
			btn_TriggerDerivation.TabIndex = 115;
			btn_TriggerDerivation.TextAlign = ContentAlignment.TopCenter;
			btn_TriggerDerivation.UseVisualStyleBackColor = false;
			btn_TriggerDerivation.Click +=  btn_TriggerDerivation_Click ;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font( "Segoe UI", 12F,    FontStyle.Bold  |  FontStyle.Underline , GraphicsUnit.Point );
			label2.ForeColor = Color.Blue;
			label2.Location = new Point( -2, 331 );
			label2.Name = "label2";
			label2.Size = new Size( 127, 21 );
			label2.TabIndex = 113;
			label2.Text = "Derived Names";
			// 
			// tbx_LeftPersonName
			// 
			tbx_LeftPersonName.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_LeftPersonName.Location = new Point( 172, 53 );
			tbx_LeftPersonName.Name = "tbx_LeftPersonName";
			tbx_LeftPersonName.Size = new Size( 259, 23 );
			tbx_LeftPersonName.TabIndex = 109;
			tbx_LeftPersonName.TabStop = false;
			// 
			// tbx_RightPersonName
			// 
			tbx_RightPersonName.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_RightPersonName.Location = new Point( 172, 83 );
			tbx_RightPersonName.Name = "tbx_RightPersonName";
			tbx_RightPersonName.Size = new Size( 259, 23 );
			tbx_RightPersonName.TabIndex = 108;
			tbx_RightPersonName.TabStop = false;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			label1.ForeColor = Color.Blue;
			label1.Location = new Point( 14, 361 );
			label1.Name = "label1";
			label1.Size = new Size( 152, 19 );
			label1.TabIndex = 107;
			label1.Text = "Root Family Surname";
			// 
			// chk_IsDefaultFamily
			// 
			chk_IsDefaultFamily.AutoSize = true;
			chk_IsDefaultFamily.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsDefaultFamily.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsDefaultFamily.Location = new Point( 172, 249 );
			chk_IsDefaultFamily.Name = "chk_IsDefaultFamily";
			chk_IsDefaultFamily.Size = new Size( 130, 23 );
			chk_IsDefaultFamily.TabIndex = 91;
			chk_IsDefaultFamily.Text = "Default Family?";
			chk_IsDefaultFamily.UseVisualStyleBackColor = true;
			chk_IsDefaultFamily.CheckedChanged +=  chk_IsDefaultFamily_CheckedChanged ;
			// 
			// tbx_Matches
			// 
			tbx_Matches.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Matches.ForeColor = SystemColors.WindowText;
			tbx_Matches.Location = new Point( 172, 24 );
			tbx_Matches.Name = "tbx_Matches";
			tbx_Matches.Size = new Size( 259, 23 );
			tbx_Matches.TabIndex = 0;
			tbx_Matches.TextChanged +=  tbx_Matches_TextChanged ;
			// 
			// lbx_MatchingFamilies
			// 
			lbx_MatchingFamilies.BackColor = Color.MistyRose;
			lbx_MatchingFamilies.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			lbx_MatchingFamilies.ForeColor = Color.Blue;
			lbx_MatchingFamilies.FormattingEnabled = true;
			lbx_MatchingFamilies.ItemHeight = 15;
			lbx_MatchingFamilies.Location = new Point( 619, 24 );
			lbx_MatchingFamilies.Name = "lbx_MatchingFamilies";
			lbx_MatchingFamilies.Size = new Size( 283, 469 );
			lbx_MatchingFamilies.TabIndex = 75;
			lbx_MatchingFamilies.TabStop = false;
			lbx_MatchingFamilies.Click +=  lbx_MatchingFamilies_Click ;
			lbx_MatchingFamilies.DoubleClick +=  lbx_MatchingFamilies_DoubleClick ;
			// 
			// btn_ClearWeddingDate
			// 
			btn_ClearWeddingDate.BackColor = Color.FromArgb(     255,     255,     192 );
			btn_ClearWeddingDate.FlatStyle = FlatStyle.Popup;
			btn_ClearWeddingDate.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_ClearWeddingDate.ForeColor = Color.Maroon;
			btn_ClearWeddingDate.Location = new Point( 437, 173 );
			btn_ClearWeddingDate.Name = "btn_ClearWeddingDate";
			btn_ClearWeddingDate.Size = new Size( 20, 20 );
			btn_ClearWeddingDate.TabIndex = 90;
			btn_ClearWeddingDate.TextAlign = ContentAlignment.TopCenter;
			btn_ClearWeddingDate.UseVisualStyleBackColor = false;
			btn_ClearWeddingDate.Click +=  btn_ClearWeddingDate_Click ;
			// 
			// chk_IsDissolved
			// 
			chk_IsDissolved.AutoSize = true;
			chk_IsDissolved.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsDissolved.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsDissolved.Location = new Point( 316, 268 );
			chk_IsDissolved.Name = "chk_IsDissolved";
			chk_IsDissolved.Size = new Size( 98, 23 );
			chk_IsDissolved.TabIndex = 6;
			chk_IsDissolved.Text = "Dissolved?";
			chk_IsDissolved.UseVisualStyleBackColor = true;
			chk_IsDissolved.CheckedChanged +=  chk_IsDissolved_CheckedChanged ;
			// 
			// lbl_Notes
			// 
			lbl_Notes.AutoSize = true;
			lbl_Notes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Notes.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Notes.Location = new Point( 120, 148 );
			lbl_Notes.Name = "lbl_Notes";
			lbl_Notes.Size = new Size( 48, 19 );
			lbl_Notes.TabIndex = 39;
			lbl_Notes.Text = "Notes";
			// 
			// tbx_SortableName
			// 
			tbx_SortableName.BackColor = SystemColors.Window;
			tbx_SortableName.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_SortableName.Location = new Point( 172, 387 );
			tbx_SortableName.Name = "tbx_SortableName";
			tbx_SortableName.Size = new Size( 437, 23 );
			tbx_SortableName.TabIndex = 4;
			tbx_SortableName.TabStop = false;
			// 
			// lbl_FamilyType
			// 
			lbl_FamilyType.AutoSize = true;
			lbl_FamilyType.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_FamilyType.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_FamilyType.Location = new Point( 79, 115 );
			lbl_FamilyType.Name = "lbl_FamilyType";
			lbl_FamilyType.Size = new Size( 89, 19 );
			lbl_FamilyType.TabIndex = 5;
			lbl_FamilyType.Text = "Family Type";
			// 
			// tbx_FamilyName
			// 
			tbx_FamilyName.BackColor = SystemColors.Window;
			tbx_FamilyName.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_FamilyName.Location = new Point( 172, 358 );
			tbx_FamilyName.Name = "tbx_FamilyName";
			tbx_FamilyName.Size = new Size( 414, 23 );
			tbx_FamilyName.TabIndex = 2;
			tbx_FamilyName.TabStop = false;
			// 
			// cbx_FamilyType
			// 
			cbx_FamilyType.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_FamilyType.FormattingEnabled = true;
			cbx_FamilyType.Items.AddRange( new object[] { "LEFT=RIGHT", "LEFT<>RIGHT", "NO_RIGHT" } );
			cbx_FamilyType.Location = new Point( 172, 113 );
			cbx_FamilyType.Name = "cbx_FamilyType";
			cbx_FamilyType.Size = new Size( 259, 25 );
			cbx_FamilyType.TabIndex = 4;
			cbx_FamilyType.SelectedIndexChanged +=  cbx_FamilyType_SelectedIndexChanged ;
			// 
			// lbl_SortableName
			// 
			lbl_SortableName.AutoSize = true;
			lbl_SortableName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_SortableName.ForeColor = Color.Blue;
			lbl_SortableName.Location = new Point( 55, 390 );
			lbl_SortableName.Name = "lbl_SortableName";
			lbl_SortableName.Size = new Size( 110, 19 );
			lbl_SortableName.TabIndex = 9;
			lbl_SortableName.Text = "Sortable Name";
			// 
			// tbx_Notes
			// 
			tbx_Notes.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Notes.Location = new Point( 172, 146 );
			tbx_Notes.Name = "tbx_Notes";
			tbx_Notes.Size = new Size( 437, 23 );
			tbx_Notes.TabIndex = 8;
			tbx_Notes.TextChanged +=  tbx_Notes_TextChanged ;
			tbx_Notes.Enter +=  tbx_Notes_Enter ;
			tbx_Notes.Leave +=  tbx_Notes_Leave ;
			// 
			// btn_CloseForm
			// 
			btn_CloseForm.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_CloseForm.ForeColor = Color.Maroon;
			btn_CloseForm.Location = new Point( 769, 498 );
			btn_CloseForm.Name = "btn_CloseForm";
			btn_CloseForm.Size = new Size( 133, 32 );
			btn_CloseForm.TabIndex = 8;
			btn_CloseForm.Text = "Close";
			btn_CloseForm.UseVisualStyleBackColor = true;
			btn_CloseForm.Click +=  btn_CloseForm_Click ;
			// 
			// tbx_JointName
			// 
			tbx_JointName.BackColor = SystemColors.Window;
			tbx_JointName.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_JointName.Location = new Point( 172, 416 );
			tbx_JointName.Name = "tbx_JointName";
			tbx_JointName.Size = new Size( 437, 23 );
			tbx_JointName.TabIndex = 5;
			tbx_JointName.TabStop = false;
			// 
			// lbl_JointName
			// 
			lbl_JointName.AutoSize = true;
			lbl_JointName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_JointName.ForeColor = Color.Blue;
			lbl_JointName.Location = new Point( 80, 419 );
			lbl_JointName.Name = "lbl_JointName";
			lbl_JointName.Size = new Size( 85, 19 );
			lbl_JointName.TabIndex = 11;
			lbl_JointName.Text = "Joint Name";
			// 
			// chk_IsChristmas
			// 
			chk_IsChristmas.AutoSize = true;
			chk_IsChristmas.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsChristmas.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsChristmas.Location = new Point( 316, 230 );
			chk_IsChristmas.Name = "chk_IsChristmas";
			chk_IsChristmas.Size = new Size( 99, 23 );
			chk_IsChristmas.TabIndex = 9;
			chk_IsChristmas.Text = "Christmas?";
			chk_IsChristmas.UseVisualStyleBackColor = true;
			chk_IsChristmas.CheckedChanged +=  chk_IsChristmas_CheckedChanged ;
			// 
			// tbx_NaturalName
			// 
			tbx_NaturalName.BackColor = SystemColors.Window;
			tbx_NaturalName.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_NaturalName.Location = new Point( 172, 445 );
			tbx_NaturalName.Name = "tbx_NaturalName";
			tbx_NaturalName.Size = new Size( 437, 23 );
			tbx_NaturalName.TabIndex = 6;
			tbx_NaturalName.TabStop = false;
			// 
			// chk_IsStTheresa
			// 
			chk_IsStTheresa.AutoSize = true;
			chk_IsStTheresa.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsStTheresa.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsStTheresa.Location = new Point( 316, 306 );
			chk_IsStTheresa.Name = "chk_IsStTheresa";
			chk_IsStTheresa.Size = new Size( 112, 23 );
			chk_IsStTheresa.TabIndex = 8;
			chk_IsStTheresa.Text = "St Theresa's?";
			chk_IsStTheresa.UseVisualStyleBackColor = true;
			chk_IsStTheresa.CheckedChanged +=  chk_IsStTheresa_CheckedChanged ;
			// 
			// lbl_NaturalName
			// 
			lbl_NaturalName.AutoSize = true;
			lbl_NaturalName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_NaturalName.ForeColor = Color.Blue;
			lbl_NaturalName.Location = new Point( 62, 448 );
			lbl_NaturalName.Name = "lbl_NaturalName";
			lbl_NaturalName.Size = new Size( 103, 19 );
			lbl_NaturalName.TabIndex = 13;
			lbl_NaturalName.Text = "Natural Name";
			// 
			// chk_IsCorlettRd
			// 
			chk_IsCorlettRd.AutoSize = true;
			chk_IsCorlettRd.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_IsCorlettRd.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_IsCorlettRd.Location = new Point( 316, 287 );
			chk_IsCorlettRd.Name = "chk_IsCorlettRd";
			chk_IsCorlettRd.Size = new Size( 102, 23 );
			chk_IsCorlettRd.TabIndex = 7;
			chk_IsCorlettRd.Text = "Corlett Rd?";
			chk_IsCorlettRd.UseVisualStyleBackColor = true;
			chk_IsCorlettRd.CheckedChanged +=  chk_IsCorlettRd_CheckedChanged ;
			// 
			// tbx_PostalName
			// 
			tbx_PostalName.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PostalName.Location = new Point( 172, 474 );
			tbx_PostalName.Name = "tbx_PostalName";
			tbx_PostalName.Size = new Size( 437, 23 );
			tbx_PostalName.TabIndex = 7;
			tbx_PostalName.TabStop = false;
			// 
			// lbl_PostalName
			// 
			lbl_PostalName.AutoSize = true;
			lbl_PostalName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_PostalName.ForeColor = Color.Blue;
			lbl_PostalName.Location = new Point( 11, 477 );
			lbl_PostalName.Name = "lbl_PostalName";
			lbl_PostalName.Size = new Size( 154, 19 );
			lbl_PostalName.TabIndex = 15;
			lbl_PostalName.Text = "Postal ('Outer') Name";
			// 
			// lbl_RightPersonName
			// 
			lbl_RightPersonName.AutoSize = true;
			lbl_RightPersonName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_RightPersonName.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_RightPersonName.Location = new Point( 65, 86 );
			lbl_RightPersonName.Name = "lbl_RightPersonName";
			lbl_RightPersonName.Size = new Size( 101, 19 );
			lbl_RightPersonName.TabIndex = 26;
			lbl_RightPersonName.Text = "RIGHT Person";
			// 
			// lbl_LeftPersonName
			// 
			lbl_LeftPersonName.AutoSize = true;
			lbl_LeftPersonName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_LeftPersonName.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_LeftPersonName.Location = new Point( 78, 56 );
			lbl_LeftPersonName.Name = "lbl_LeftPersonName";
			lbl_LeftPersonName.Size = new Size( 88, 19 );
			lbl_LeftPersonName.TabIndex = 24;
			lbl_LeftPersonName.Text = "LEFT Person";
			// 
			// dbx_CurrencyDate
			// 
			dbx_CurrencyDate.CustomFormat = "ddd, d MMM yyyy HH:mm";
			dbx_CurrencyDate.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_CurrencyDate.Format = DateTimePickerFormat.Custom;
			dbx_CurrencyDate.Location = new Point( 172, 201 );
			dbx_CurrencyDate.Name = "dbx_CurrencyDate";
			dbx_CurrencyDate.Size = new Size( 259, 23 );
			dbx_CurrencyDate.TabIndex = 6;
			dbx_CurrencyDate.ValueChanged +=  dbx_CurrencyDate_ValueChanged ;
			// 
			// dbx_WeddingDate
			// 
			dbx_WeddingDate.CustomFormat = "ddd, d MMM yyyy";
			dbx_WeddingDate.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_WeddingDate.Format = DateTimePickerFormat.Custom;
			dbx_WeddingDate.Location = new Point( 172, 173 );
			dbx_WeddingDate.Name = "dbx_WeddingDate";
			dbx_WeddingDate.Size = new Size( 259, 23 );
			dbx_WeddingDate.TabIndex = 5;
			dbx_WeddingDate.ValueChanged +=  dbx_WeddingDate_ValueChanged ;
			// 
			// btn_CurrencyNow
			// 
			btn_CurrencyNow.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_CurrencyNow.ForeColor = Color.Maroon;
			btn_CurrencyNow.Location = new Point( 437, 199 );
			btn_CurrencyNow.Name = "btn_CurrencyNow";
			btn_CurrencyNow.Size = new Size( 50, 25 );
			btn_CurrencyNow.TabIndex = 7;
			btn_CurrencyNow.Text = "Now";
			btn_CurrencyNow.UseVisualStyleBackColor = true;
			btn_CurrencyNow.Click +=  btn_CurrencyNow_Click ;
			// 
			// lbl_CurrencyDate
			// 
			lbl_CurrencyDate.AutoSize = true;
			lbl_CurrencyDate.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_CurrencyDate.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_CurrencyDate.Location = new Point( 64, 203 );
			lbl_CurrencyDate.Name = "lbl_CurrencyDate";
			lbl_CurrencyDate.Size = new Size( 104, 19 );
			lbl_CurrencyDate.TabIndex = 21;
			lbl_CurrencyDate.Text = "Currency Date";
			lbl_CurrencyDate.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_WeddingDate
			// 
			lbl_WeddingDate.AutoSize = true;
			lbl_WeddingDate.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_WeddingDate.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_WeddingDate.Location = new Point( 63, 176 );
			lbl_WeddingDate.Name = "lbl_WeddingDate";
			lbl_WeddingDate.Size = new Size( 105, 19 );
			lbl_WeddingDate.TabIndex = 19;
			lbl_WeddingDate.Text = "Wedding Date";
			lbl_WeddingDate.TextAlign = ContentAlignment.MiddleRight;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_DbFunctions, mnu_FindFamily, mnu_ExportFamily, mnu_FirstFamily, mnu_NextFamily, mnu_PreviousFamily, mnu_LastFamily, mnu_Family_X, tbx_FindPk, tbx_PkFamily } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.Size = new Size( 944, 29 );
			mnu_Strip.TabIndex = 3;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_DbFunctions
			// 
			mnu_DbFunctions.DropDownItems.AddRange( new ToolStripItem[] { mnu_NewFamily, mnu_InsertFamily, mnu_UpdateFamily } );
			mnu_DbFunctions.Name = "mnu_DbFunctions";
			mnu_DbFunctions.Size = new Size( 36, 25 );
			mnu_DbFunctions.Text = "DB";
			mnu_DbFunctions.ToolTipText = "New, INSERT, UPDATE functions.";
			// 
			// mnu_NewFamily
			// 
			mnu_NewFamily.Name = "mnu_NewFamily";
			mnu_NewFamily.Size = new Size( 157, 22 );
			mnu_NewFamily.Text = "New Family";
			mnu_NewFamily.ToolTipText = "Creates a 'draft' Family.";
			mnu_NewFamily.Click +=  mnu_NewFamily_Click ;
			// 
			// mnu_InsertFamily
			// 
			mnu_InsertFamily.Name = "mnu_InsertFamily";
			mnu_InsertFamily.Size = new Size( 157, 22 );
			mnu_InsertFamily.Text = "INSERT Family";
			mnu_InsertFamily.ToolTipText = "INSERTS unsaved family to DB.";
			mnu_InsertFamily.Click +=  mnu_InsertFamily_Click ;
			// 
			// mnu_UpdateFamily
			// 
			mnu_UpdateFamily.Name = "mnu_UpdateFamily";
			mnu_UpdateFamily.Size = new Size( 157, 22 );
			mnu_UpdateFamily.Text = "UPDATE Family";
			mnu_UpdateFamily.ToolTipText = "Updates an existing DB Family.";
			mnu_UpdateFamily.Click +=  mnu_UpdateFamily_Click ;
			// 
			// mnu_FindFamily
			// 
			mnu_FindFamily.Name = "mnu_FindFamily";
			mnu_FindFamily.Size = new Size( 80, 25 );
			mnu_FindFamily.Text = "Find Family";
			mnu_FindFamily.ToolTipText = "Opens the Find Family form.";
			mnu_FindFamily.Click +=  mnu_FindFamily_Click ;
			// 
			// mnu_ExportFamily
			// 
			mnu_ExportFamily.DropDownItems.AddRange( new ToolStripItem[] { mnu_ExportCurrentFamily, mnu_ExportRecentFamily_1, mnu_ExportRecentFamily_7, mnu_ExportRecentFamily_30, mnu_ExportAllFamilys } );
			mnu_ExportFamily.Name = "mnu_ExportFamily";
			mnu_ExportFamily.Size = new Size( 56, 25 );
			mnu_ExportFamily.Text = "Export";
			mnu_ExportFamily.ToolTipText = "Export-to-VCF options";
			// 
			// mnu_ExportCurrentFamily
			// 
			mnu_ExportCurrentFamily.Name = "mnu_ExportCurrentFamily";
			mnu_ExportCurrentFamily.Size = new Size( 184, 22 );
			mnu_ExportCurrentFamily.Text = "This Family";
			mnu_ExportCurrentFamily.ToolTipText = "Export the currently displayed Family.";
			mnu_ExportCurrentFamily.Click +=  mnu_ExportCurrentFamily_Click ;
			// 
			// mnu_ExportRecentFamily_1
			// 
			mnu_ExportRecentFamily_1.Name = "mnu_ExportRecentFamily_1";
			mnu_ExportRecentFamily_1.Size = new Size( 184, 22 );
			mnu_ExportRecentFamily_1.Text = "Updated yesterday";
			mnu_ExportRecentFamily_1.ToolTipText = "Exports Families with a currency date after day before yesterday.";
			mnu_ExportRecentFamily_1.Click +=  mnu_ExportRecentFamily_1_Click ;
			// 
			// mnu_ExportRecentFamily_7
			// 
			mnu_ExportRecentFamily_7.Name = "mnu_ExportRecentFamily_7";
			mnu_ExportRecentFamily_7.Size = new Size( 184, 22 );
			mnu_ExportRecentFamily_7.Text = "Updated last week";
			mnu_ExportRecentFamily_7.ToolTipText = "Exports Families with a currency date after 7 days ago.";
			mnu_ExportRecentFamily_7.Click +=  mnu_ExportRecentFamily_7_Click ;
			// 
			// mnu_ExportRecentFamily_30
			// 
			mnu_ExportRecentFamily_30.Name = "mnu_ExportRecentFamily_30";
			mnu_ExportRecentFamily_30.Size = new Size( 184, 22 );
			mnu_ExportRecentFamily_30.Text = "Updated last month";
			mnu_ExportRecentFamily_30.ToolTipText = "Exports Families with a currency date after 30 days ago.";
			mnu_ExportRecentFamily_30.Click +=  mnu_ExportRecentFamily_30_Click ;
			// 
			// mnu_ExportAllFamilys
			// 
			mnu_ExportAllFamilys.Name = "mnu_ExportAllFamilys";
			mnu_ExportAllFamilys.Size = new Size( 184, 22 );
			mnu_ExportAllFamilys.Text = "Export All";
			mnu_ExportAllFamilys.ToolTipText = "Exports all Families.";
			mnu_ExportAllFamilys.Click +=  mnu_ExportAllFamilys_Click ;
			// 
			// mnu_FirstFamily
			// 
			mnu_FirstFamily.Name = "mnu_FirstFamily";
			mnu_FirstFamily.Size = new Size( 56, 25 );
			mnu_FirstFamily.Text = "|> n=1";
			mnu_FirstFamily.ToolTipText = "Move to first family in Family table.";
			mnu_FirstFamily.Click +=  mnu_FirstFamily_Click ;
			// 
			// mnu_NextFamily
			// 
			mnu_NextFamily.Name = "mnu_NextFamily";
			mnu_NextFamily.Size = new Size( 41, 25 );
			mnu_NextFamily.Text = "n+1";
			mnu_NextFamily.ToolTipText = "Move to the next family in the Family table.";
			mnu_NextFamily.Click +=  mnu_NextFamily_Click ;
			// 
			// mnu_PreviousFamily
			// 
			mnu_PreviousFamily.Name = "mnu_PreviousFamily";
			mnu_PreviousFamily.Size = new Size( 38, 25 );
			mnu_PreviousFamily.Text = "n-1";
			mnu_PreviousFamily.ToolTipText = "Move to the previous family in the Family table.";
			mnu_PreviousFamily.Click +=  mnu_PreviousFamily_Click ;
			// 
			// mnu_LastFamily
			// 
			mnu_LastFamily.Name = "mnu_LastFamily";
			mnu_LastFamily.Size = new Size( 53, 25 );
			mnu_LastFamily.Text = "nth <|";
			mnu_LastFamily.ToolTipText = "Move to the current last family in the Family table.";
			mnu_LastFamily.Click +=  mnu_LastFamily_Click ;
			// 
			// mnu_Family_X
			// 
			mnu_Family_X.DropDownItems.AddRange( new ToolStripItem[] { mnu_Family_X_Addresses, mnu_Family_X_Devices, mnu_Family_X_Tags, mnu_Family_X_Eddresses, mnu_Family_X_Websites, mnu_Family_X_Notes } );
			mnu_Family_X.Name = "mnu_Family_X";
			mnu_Family_X.Size = new Size( 67, 25 );
			mnu_Family_X.Text = "Family_X";
			mnu_Family_X.ToolTipText = "Family_X ... connections.";
			// 
			// mnu_Family_X_Addresses
			// 
			mnu_Family_X_Addresses.Name = "mnu_Family_X_Addresses";
			mnu_Family_X_Addresses.Size = new Size( 120, 22 );
			mnu_Family_X_Addresses.Text = "Address";
			mnu_Family_X_Addresses.ToolTipText = "Family_X_Address connections.";
			mnu_Family_X_Addresses.Click +=  mnu_Family_X_Addresses_Click ;
			// 
			// mnu_Family_X_Devices
			// 
			mnu_Family_X_Devices.Name = "mnu_Family_X_Devices";
			mnu_Family_X_Devices.Size = new Size( 120, 22 );
			mnu_Family_X_Devices.Text = "Device";
			mnu_Family_X_Devices.ToolTipText = "Family_X_Device connections.";
			mnu_Family_X_Devices.Click +=  mnu_Family_X_Devices_Click ;
			// 
			// mnu_Family_X_Tags
			// 
			mnu_Family_X_Tags.Name = "mnu_Family_X_Tags";
			mnu_Family_X_Tags.Size = new Size( 120, 22 );
			mnu_Family_X_Tags.Text = "Tag";
			mnu_Family_X_Tags.ToolTipText = "Family_X_Tags connections.";
			mnu_Family_X_Tags.Click +=  mnu_Family_X_Tags_Click ;
			// 
			// mnu_Family_X_Eddresses
			// 
			mnu_Family_X_Eddresses.Enabled = false;
			mnu_Family_X_Eddresses.Name = "mnu_Family_X_Eddresses";
			mnu_Family_X_Eddresses.Size = new Size( 120, 22 );
			mnu_Family_X_Eddresses.Text = "Eddress";
			mnu_Family_X_Eddresses.ToolTipText = "Family_X_Eddress connections.";
			mnu_Family_X_Eddresses.Click +=  mnu_Family_X_Eddresses_Click ;
			// 
			// mnu_Family_X_Websites
			// 
			mnu_Family_X_Websites.Enabled = false;
			mnu_Family_X_Websites.Name = "mnu_Family_X_Websites";
			mnu_Family_X_Websites.Size = new Size( 120, 22 );
			mnu_Family_X_Websites.Text = "Website";
			mnu_Family_X_Websites.ToolTipText = "Family_X_Website connections.";
			mnu_Family_X_Websites.Click +=  mnu_Family_X_Websites_Click ;
			// 
			// mnu_Family_X_Notes
			// 
			mnu_Family_X_Notes.Enabled = false;
			mnu_Family_X_Notes.Name = "mnu_Family_X_Notes";
			mnu_Family_X_Notes.Size = new Size( 120, 22 );
			mnu_Family_X_Notes.Text = "Notes";
			mnu_Family_X_Notes.ToolTipText = "Family_X_Notes connections.";
			mnu_Family_X_Notes.Click +=  mnu_Family_X_Notes_Click ;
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
			// tbx_PkFamily
			// 
			tbx_PkFamily.BackColor = Color.FromArgb(     255,     192,     192 );
			tbx_PkFamily.BorderStyle = BorderStyle.FixedSingle;
			tbx_PkFamily.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PkFamily.Name = "tbx_PkFamily";
			tbx_PkFamily.Size = new Size( 100, 25 );
			tbx_PkFamily.Text = "PK = ...";
			// 
			// FrmFamily
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_CloseForm;
			ClientSize = new Size( 944, 586 );
			Controls.Add( mnu_Strip );
			Controls.Add( box_FamilyData );
			Name = "FrmFamily";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Family Manager";
			box_FamilyData.ResumeLayout( false );
			box_FamilyData.PerformLayout();
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			ResumeLayout( false );
			PerformLayout();

		}

		#endregion
		private Button btn_CloseForm;
		private TextBox tbx_Prompt;
		private GroupBox box_FamilyData;
		private Label lbl_PostalName;
		private TextBox tbx_PostalName;
		private Label lbl_NaturalName;
		private TextBox tbx_NaturalName;
		private Label lbl_JointName;
		private TextBox tbx_JointName;
		private Label lbl_SortableName;
		private TextBox tbx_SortableName;
		private TextBox tbx_FamilyName;
		private Label lbl_FamilyType;
		private DateTimePicker dbx_CurrencyDate;
		private DateTimePicker dbx_WeddingDate;
		private Button btn_CurrencyNow;
		private Label lbl_CurrencyDate;
		private Label lbl_WeddingDate;
		private Label lbl_RightPersonName;
		private Label lbl_LeftPersonName;
		private ComboBox cbx_FamilyType;
		private TextBox tbx_Matches;
		private ListBox lbx_MatchingFamilies;
		private CheckBox chk_IsChristmas;
		private CheckBox chk_IsStTheresa;
		private CheckBox chk_IsCorlettRd;
		private Label lbl_Notes;
		private TextBox tbx_Notes;
		private CheckBox chk_IsDissolved;
		private Button btn_ClearWeddingDate;
		private CheckBox chk_IsDefaultFamily;
		private Label label1;
		private TextBox tbx_LeftPersonName;
		private TextBox tbx_RightPersonName;
		private Label label2;
		private Button btn_TriggerDerivation;
		private Label label3;
		private TextBox tbx_Messages;
		private CheckBox chk_IsExChristmas;
		private CheckBox chk_IsInactive;
		private CheckBox chk_IsBlocked;
		private CheckBox chk_IsExport;
		private CheckBox chk_IsSelected;
		private ToolTip tool_Tips;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_DbFunctions;
		private ToolStripMenuItem mnu_NewFamily;
		private ToolStripMenuItem mnu_InsertFamily;
		private ToolStripMenuItem mnu_UpdateFamily;
		protected ToolStripMenuItem mnu_FindFamily;
		private ToolStripMenuItem mnu_ExportFamily;
		private ToolStripMenuItem mnu_ExportCurrentFamily;
		private ToolStripMenuItem mnu_ExportRecentFamily_1;
		private ToolStripMenuItem mnu_ExportRecentFamily_7;
		private ToolStripMenuItem mnu_ExportRecentFamily_30;
		private ToolStripMenuItem mnu_ExportAllFamilys;
		private ToolStripMenuItem mnu_FirstFamily;
		private ToolStripMenuItem mnu_NextFamily;
		private ToolStripMenuItem mnu_PreviousFamily;
		private ToolStripMenuItem mnu_LastFamily;
		private ToolStripMenuItem mnu_Family_X;
		private ToolStripMenuItem mnu_Family_X_Addresses;
		private ToolStripMenuItem mnu_Family_X_Devices;
		private ToolStripMenuItem mnu_Family_X_Tags;
		private ToolStripMenuItem mnu_Family_X_Eddresses;
		private ToolStripMenuItem mnu_Family_X_Websites;
		private ToolStripMenuItem mnu_Family_X_Notes;
		private ToolStripTextBox tbx_FindPk;
		private ToolStripTextBox tbx_PkFamily;
	}
}