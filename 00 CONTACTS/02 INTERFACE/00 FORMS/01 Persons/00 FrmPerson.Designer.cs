namespace CONTACTS.INTERFACE.FORMS
{
	public partial class FrmPerson
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null ))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			lbl_Gender = new Label();
			lbl_ProperSurname = new Label();
			lbl_GivenName = new Label();
			lbl_MiddleNames = new Label();
			lbl_Nickname = new Label();
			lbl_BirthName = new Label();
			lbl_Prefixes = new Label();
			lbl_Suffixes = new Label();
			lbl_BirthDate = new Label();
			lbl_DeathDate = new Label();
			lbl_WeddingDate = new Label();
			lbl_SURNAME = new Label();
			lbl_NaturalName = new Label();
			lbl_SortableName = new Label();
			lbl_CurrencyDate = new Label();
			tbx_Gender = new TextBox();
			tbx_ProperSurname = new TextBox();
			tbx_GivenName = new TextBox();
			tbx_MiddleNames = new TextBox();
			tbx_NickName = new TextBox();
			tbx_BirthName = new TextBox();
			tbx_Prefixes = new TextBox();
			tbx_Suffixes = new TextBox();
			tbx_UpperSurname = new TextBox();
			tbx_NaturalName = new TextBox();
			tbx_SortableName = new TextBox();
			btn_CurrencyNow = new Button();
			dbx_Birthday = new DateTimePicker();
			dbx_WeddingDate = new DateTimePicker();
			dbx_DeathDate = new DateTimePicker();
			dbx_CurrencyDate = new DateTimePicker();
			btn_Close = new Button();
			tbx_Initials = new TextBox();
			lbl_Initials = new Label();
			lbx_MatchingPersons = new ListBox();
			tbx_Notes = new TextBox();
			lbl_Notes = new Label();
			tbx_Messages = new TextBox();
			label2 = new Label();
			tbx_EhsOrder = new TextBox();
			chk_SundayMass = new CheckBox();
			chk_Vigil = new CheckBox();
			chk_Sacristan = new CheckBox();
			chk_Minister = new CheckBox();
			chk_TimeTalent = new CheckBox();
			chk_Export = new CheckBox();
			chk_DefaultRow = new CheckBox();
			chk_NoRightPerson = new CheckBox();
			chk_NewLeftPerson = new CheckBox();
			chk_HolySomething = new CheckBox();
			chk_Enlightened = new CheckBox();
			chk_Selected = new CheckBox();
			chk_Blocked = new CheckBox();
			chk_Inactive = new CheckBox();
			chk_StTheresa = new CheckBox();
			label3 = new Label();
			tbx_Matches = new TextBox();
			label1 = new Label();
			btn_ElaborateNames = new Button();
			btn_ClearWeddingDate = new Button();
			btn_ClearDeathDate = new Button();
			btn_ClearBirthDate = new Button();
			mnu_Strip = new MenuStrip();
			mnu_DbFunctions = new ToolStripMenuItem();
			mnu_NewPerson = new ToolStripMenuItem();
			mnu_InsertPerson = new ToolStripMenuItem();
			mnu_UpdatePerson = new ToolStripMenuItem();
			mnu_FindPerson = new ToolStripMenuItem();
			mnu_ExportPerson = new ToolStripMenuItem();
			mnu_ExportCurrentPerson = new ToolStripMenuItem();
			mnu_ExportRecentPerson_1 = new ToolStripMenuItem();
			mnu_ExportRecentPerson_7 = new ToolStripMenuItem();
			mnu_ExportRecentPerson_30 = new ToolStripMenuItem();
			mnu_ExportAllPersons = new ToolStripMenuItem();
			mnu_FirstPerson = new ToolStripMenuItem();
			mnu_NextPerson = new ToolStripMenuItem();
			mnu_PreviousPerson = new ToolStripMenuItem();
			mnu_LastPerson = new ToolStripMenuItem();
			mnu_Person_X = new ToolStripMenuItem();
			mnu_Person_X_Addresses = new ToolStripMenuItem();
			mnu_Person_X_Devices = new ToolStripMenuItem();
			mnu_Person_X_Tags = new ToolStripMenuItem();
			mnu_Person_X_Eddresses = new ToolStripMenuItem();
			mnu_Person_X_Websites = new ToolStripMenuItem();
			mnu_Person_X_Notes = new ToolStripMenuItem();
			tbx_FindPk = new ToolStripTextBox();
			tbx_PkPerson = new ToolStripTextBox();
			tool_Tips = new ToolTip( components );
			groupBox1 = new GroupBox();
			mnu_Strip.SuspendLayout();
			groupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// lbl_Gender
			// 
			lbl_Gender.AutoSize = true;
			lbl_Gender.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Gender.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Gender.Location = new Point( 73, 127 );
			lbl_Gender.Name = "lbl_Gender";
			lbl_Gender.Size = new Size( 58, 19 );
			lbl_Gender.TabIndex = 101;
			lbl_Gender.Text = "Gender";
			lbl_Gender.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_ProperSurname
			// 
			lbl_ProperSurname.AutoSize = true;
			lbl_ProperSurname.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_ProperSurname.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_ProperSurname.Location = new Point( 12, 66 );
			lbl_ProperSurname.Name = "lbl_ProperSurname";
			lbl_ProperSurname.Size = new Size( 119, 19 );
			lbl_ProperSurname.TabIndex = 102;
			lbl_ProperSurname.Text = "Proper Surname";
			lbl_ProperSurname.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_GivenName
			// 
			lbl_GivenName.AutoSize = true;
			lbl_GivenName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_GivenName.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_GivenName.Location = new Point( 40, 98 );
			lbl_GivenName.Name = "lbl_GivenName";
			lbl_GivenName.Size = new Size( 91, 19 );
			lbl_GivenName.TabIndex = 5;
			lbl_GivenName.Text = "Given Name";
			lbl_GivenName.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_MiddleNames
			// 
			lbl_MiddleNames.AutoSize = true;
			lbl_MiddleNames.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_MiddleNames.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_MiddleNames.Location = new Point( 15, 161 );
			lbl_MiddleNames.Name = "lbl_MiddleNames";
			lbl_MiddleNames.Size = new Size( 116, 19 );
			lbl_MiddleNames.TabIndex = 4;
			lbl_MiddleNames.Text = "Middle Name(s)";
			lbl_MiddleNames.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_Nickname
			// 
			lbl_Nickname.AutoSize = true;
			lbl_Nickname.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Nickname.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Nickname.Location = new Point( 55, 192 );
			lbl_Nickname.Name = "lbl_Nickname";
			lbl_Nickname.Size = new Size( 76, 19 );
			lbl_Nickname.TabIndex = 5;
			lbl_Nickname.Text = "Nickname";
			lbl_Nickname.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_BirthName
			// 
			lbl_BirthName.AutoSize = true;
			lbl_BirthName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_BirthName.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_BirthName.Location = new Point( 46, 222 );
			lbl_BirthName.Name = "lbl_BirthName";
			lbl_BirthName.Size = new Size( 85, 19 );
			lbl_BirthName.TabIndex = 6;
			lbl_BirthName.Text = "Birth Name";
			lbl_BirthName.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_Prefixes
			// 
			lbl_Prefixes.AutoSize = true;
			lbl_Prefixes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Prefixes.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Prefixes.Location = new Point( 68, 254 );
			lbl_Prefixes.Name = "lbl_Prefixes";
			lbl_Prefixes.Size = new Size( 63, 19 );
			lbl_Prefixes.TabIndex = 7;
			lbl_Prefixes.Text = "Prefixes";
			lbl_Prefixes.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_Suffixes
			// 
			lbl_Suffixes.AutoSize = true;
			lbl_Suffixes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Suffixes.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Suffixes.Location = new Point( 70, 286 );
			lbl_Suffixes.Name = "lbl_Suffixes";
			lbl_Suffixes.Size = new Size( 61, 19 );
			lbl_Suffixes.TabIndex = 8;
			lbl_Suffixes.Text = "Suffixes";
			lbl_Suffixes.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_BirthDate
			// 
			lbl_BirthDate.AutoSize = true;
			lbl_BirthDate.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_BirthDate.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_BirthDate.Location = new Point( 55, 316 );
			lbl_BirthDate.Name = "lbl_BirthDate";
			lbl_BirthDate.Size = new Size( 76, 19 );
			lbl_BirthDate.TabIndex = 9;
			lbl_BirthDate.Text = "Birth Date";
			lbl_BirthDate.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_DeathDate
			// 
			lbl_DeathDate.AutoSize = true;
			lbl_DeathDate.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_DeathDate.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_DeathDate.Location = new Point( 48, 344 );
			lbl_DeathDate.Name = "lbl_DeathDate";
			lbl_DeathDate.Size = new Size( 83, 19 );
			lbl_DeathDate.TabIndex = 10;
			lbl_DeathDate.Text = "Death Date";
			lbl_DeathDate.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_WeddingDate
			// 
			lbl_WeddingDate.AutoSize = true;
			lbl_WeddingDate.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_WeddingDate.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_WeddingDate.Location = new Point( 26, 372 );
			lbl_WeddingDate.Name = "lbl_WeddingDate";
			lbl_WeddingDate.Size = new Size( 105, 19 );
			lbl_WeddingDate.TabIndex = 11;
			lbl_WeddingDate.Text = "Wedding Date";
			lbl_WeddingDate.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_SURNAME
			// 
			lbl_SURNAME.AutoSize = true;
			lbl_SURNAME.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_SURNAME.ForeColor = Color.Blue;
			lbl_SURNAME.Location = new Point( 54, 516 );
			lbl_SURNAME.Name = "lbl_SURNAME";
			lbl_SURNAME.Size = new Size( 77, 19 );
			lbl_SURNAME.TabIndex = 13;
			lbl_SURNAME.Text = "SURNAME";
			lbl_SURNAME.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_NaturalName
			// 
			lbl_NaturalName.AutoSize = true;
			lbl_NaturalName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_NaturalName.ForeColor = Color.Blue;
			lbl_NaturalName.Location = new Point( 28, 547 );
			lbl_NaturalName.Name = "lbl_NaturalName";
			lbl_NaturalName.Size = new Size( 103, 19 );
			lbl_NaturalName.TabIndex = 14;
			lbl_NaturalName.Text = "Natural Name";
			lbl_NaturalName.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_SortableName
			// 
			lbl_SortableName.AutoSize = true;
			lbl_SortableName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_SortableName.ForeColor = Color.Blue;
			lbl_SortableName.Location = new Point( 21, 577 );
			lbl_SortableName.Name = "lbl_SortableName";
			lbl_SortableName.Size = new Size( 110, 19 );
			lbl_SortableName.TabIndex = 15;
			lbl_SortableName.Text = "Sortable Name";
			lbl_SortableName.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbl_CurrencyDate
			// 
			lbl_CurrencyDate.AutoSize = true;
			lbl_CurrencyDate.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_CurrencyDate.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_CurrencyDate.Location = new Point( 27, 398 );
			lbl_CurrencyDate.Name = "lbl_CurrencyDate";
			lbl_CurrencyDate.Size = new Size( 104, 19 );
			lbl_CurrencyDate.TabIndex = 16;
			lbl_CurrencyDate.Text = "Currency Date";
			lbl_CurrencyDate.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbx_Gender
			// 
			tbx_Gender.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Gender.Location = new Point( 141, 124 );
			tbx_Gender.MaxLength = 1;
			tbx_Gender.Name = "tbx_Gender";
			tbx_Gender.Size = new Size( 116, 25 );
			tbx_Gender.TabIndex = 1;
			tbx_Gender.TextChanged +=  tbx_Gender_TextChanged ;
			tbx_Gender.Enter +=  tbx_Gender_Enter ;
			tbx_Gender.Leave +=  tbx_Gender_Leave ;
			// 
			// tbx_ProperSurname
			// 
			tbx_ProperSurname.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_ProperSurname.Location = new Point( 141, 62 );
			tbx_ProperSurname.Name = "tbx_ProperSurname";
			tbx_ProperSurname.Size = new Size( 233, 25 );
			tbx_ProperSurname.TabIndex = 2;
			tbx_ProperSurname.TextChanged +=  tbx_ProperSurname_TextChanged ;
			tbx_ProperSurname.Enter +=  tbx_ProperSurname_Enter ;
			tbx_ProperSurname.Leave +=  tbx_ProperSurname_Leave ;
			// 
			// tbx_GivenName
			// 
			tbx_GivenName.BackColor = Color.White;
			tbx_GivenName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_GivenName.Location = new Point( 141, 93 );
			tbx_GivenName.Name = "tbx_GivenName";
			tbx_GivenName.Size = new Size( 233, 25 );
			tbx_GivenName.TabIndex = 3;
			tbx_GivenName.TextChanged +=  tbx_GivenName_TextChanged ;
			tbx_GivenName.Enter +=  tbx_GivenName_Enter ;
			tbx_GivenName.Leave +=  tbx_GivenName_Leave ;
			// 
			// tbx_MiddleNames
			// 
			tbx_MiddleNames.BackColor = Color.White;
			tbx_MiddleNames.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_MiddleNames.Location = new Point( 141, 156 );
			tbx_MiddleNames.Name = "tbx_MiddleNames";
			tbx_MiddleNames.Size = new Size( 233, 25 );
			tbx_MiddleNames.TabIndex = 3;
			tbx_MiddleNames.TextChanged +=  tbx_MiddleNames_TextChanged ;
			tbx_MiddleNames.Enter +=  tbx_MiddleNames_Enter ;
			tbx_MiddleNames.Leave +=  tbx_MiddleNames_Leave ;
			// 
			// tbx_NickName
			// 
			tbx_NickName.BackColor = Color.White;
			tbx_NickName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_NickName.Location = new Point( 141, 187 );
			tbx_NickName.Name = "tbx_NickName";
			tbx_NickName.Size = new Size( 233, 25 );
			tbx_NickName.TabIndex = 4;
			tbx_NickName.TextChanged +=  tbx_NickName_TextChanged ;
			tbx_NickName.Enter +=  tbx_NickName_Enter ;
			tbx_NickName.Leave +=  tbx_NickName_Leave ;
			// 
			// tbx_BirthName
			// 
			tbx_BirthName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_BirthName.Location = new Point( 141, 218 );
			tbx_BirthName.Name = "tbx_BirthName";
			tbx_BirthName.Size = new Size( 233, 25 );
			tbx_BirthName.TabIndex = 5;
			tbx_BirthName.TextChanged +=  tbx_BirthName_TextChanged ;
			tbx_BirthName.Enter +=  tbx_BirthName_Enter ;
			tbx_BirthName.Leave +=  tbx_BirthName_Leave ;
			// 
			// tbx_Prefixes
			// 
			tbx_Prefixes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Prefixes.Location = new Point( 141, 249 );
			tbx_Prefixes.Name = "tbx_Prefixes";
			tbx_Prefixes.Size = new Size( 233, 25 );
			tbx_Prefixes.TabIndex = 6;
			tbx_Prefixes.TextChanged +=  tbx_Prefixes_TextChanged ;
			tbx_Prefixes.Enter +=  tbx_Prefixes_Enter ;
			tbx_Prefixes.Leave +=  tbx_Prefixes_Leave ;
			// 
			// tbx_Suffixes
			// 
			tbx_Suffixes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Suffixes.Location = new Point( 141, 280 );
			tbx_Suffixes.Name = "tbx_Suffixes";
			tbx_Suffixes.Size = new Size( 233, 25 );
			tbx_Suffixes.TabIndex = 7;
			tbx_Suffixes.TextChanged +=  tbx_Suffixes_TextChanged ;
			tbx_Suffixes.Enter +=  tbx_Suffixes_Enter ;
			tbx_Suffixes.Leave +=  tbx_Suffixes_Leave ;
			// 
			// tbx_UpperSurname
			// 
			tbx_UpperSurname.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_UpperSurname.Location = new Point( 141, 512 );
			tbx_UpperSurname.Name = "tbx_UpperSurname";
			tbx_UpperSurname.Size = new Size( 416, 25 );
			tbx_UpperSurname.TabIndex = 14;
			tbx_UpperSurname.TabStop = false;
			// 
			// tbx_NaturalName
			// 
			tbx_NaturalName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_NaturalName.Location = new Point( 141, 543 );
			tbx_NaturalName.Name = "tbx_NaturalName";
			tbx_NaturalName.Size = new Size( 416, 25 );
			tbx_NaturalName.TabIndex = 15;
			tbx_NaturalName.TabStop = false;
			// 
			// tbx_SortableName
			// 
			tbx_SortableName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_SortableName.Location = new Point( 141, 574 );
			tbx_SortableName.Name = "tbx_SortableName";
			tbx_SortableName.Size = new Size( 416, 25 );
			tbx_SortableName.TabIndex = 16;
			tbx_SortableName.TabStop = false;
			// 
			// btn_CurrencyNow
			// 
			btn_CurrencyNow.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_CurrencyNow.ForeColor = Color.Maroon;
			btn_CurrencyNow.Location = new Point( 350, 397 );
			btn_CurrencyNow.Name = "btn_CurrencyNow";
			btn_CurrencyNow.Size = new Size( 50, 25 );
			btn_CurrencyNow.TabIndex = 15;
			btn_CurrencyNow.Text = "Now";
			tool_Tips.SetToolTip( btn_CurrencyNow, "Resets currency date to date/time now." );
			btn_CurrencyNow.UseVisualStyleBackColor = true;
			btn_CurrencyNow.Click +=  btn_CurrencyNow_Click ;
			// 
			// dbx_Birthday
			// 
			dbx_Birthday.CalendarFont = new Font( "Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_Birthday.CustomFormat = "d MMMM yyyy";
			dbx_Birthday.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_Birthday.Format = DateTimePickerFormat.Custom;
			dbx_Birthday.Location = new Point( 141, 311 );
			dbx_Birthday.Name = "dbx_Birthday";
			dbx_Birthday.Size = new Size( 233, 23 );
			dbx_Birthday.TabIndex = 8;
			dbx_Birthday.ValueChanged +=  dbx_BirthDate_ValueChanged ;
			// 
			// dbx_WeddingDate
			// 
			dbx_WeddingDate.CalendarFont = new Font( "Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_WeddingDate.CustomFormat = "d MMMM yyyy";
			dbx_WeddingDate.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_WeddingDate.Format = DateTimePickerFormat.Custom;
			dbx_WeddingDate.Location = new Point( 141, 369 );
			dbx_WeddingDate.Name = "dbx_WeddingDate";
			dbx_WeddingDate.Size = new Size( 233, 23 );
			dbx_WeddingDate.TabIndex = 12;
			dbx_WeddingDate.ValueChanged +=  dbx_WeddingDate_ValueChanged ;
			// 
			// dbx_DeathDate
			// 
			dbx_DeathDate.CalendarFont = new Font( "Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_DeathDate.CustomFormat = "d MMMM yyyy";
			dbx_DeathDate.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_DeathDate.Format = DateTimePickerFormat.Custom;
			dbx_DeathDate.Location = new Point( 141, 340 );
			dbx_DeathDate.Name = "dbx_DeathDate";
			dbx_DeathDate.Size = new Size( 233, 23 );
			dbx_DeathDate.TabIndex = 10;
			dbx_DeathDate.ValueChanged +=  dbx_DeathDate_ValueChanged ;
			// 
			// dbx_CurrencyDate
			// 
			dbx_CurrencyDate.CustomFormat = "ddd, d MMM yyyy HH:mm";
			dbx_CurrencyDate.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			dbx_CurrencyDate.Format = DateTimePickerFormat.Custom;
			dbx_CurrencyDate.Location = new Point( 141, 398 );
			dbx_CurrencyDate.Name = "dbx_CurrencyDate";
			dbx_CurrencyDate.Size = new Size( 203, 23 );
			dbx_CurrencyDate.TabIndex = 14;
			dbx_CurrencyDate.ValueChanged +=  dbx_CurrencyDate_ValueChanged ;
			// 
			// btn_Close
			// 
			btn_Close.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Close.ForeColor = Color.Maroon;
			btn_Close.Location = new Point( 736, 606 );
			btn_Close.Name = "btn_Close";
			btn_Close.Size = new Size( 133, 30 );
			btn_Close.TabIndex = 7;
			btn_Close.Text = "Close";
			btn_Close.UseVisualStyleBackColor = true;
			btn_Close.Click +=  btn_Close_Click ;
			// 
			// tbx_Initials
			// 
			tbx_Initials.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Initials.Location = new Point( 141, 481 );
			tbx_Initials.Name = "tbx_Initials";
			tbx_Initials.Size = new Size( 73, 25 );
			tbx_Initials.TabIndex = 17;
			tbx_Initials.TabStop = false;
			// 
			// lbl_Initials
			// 
			lbl_Initials.AutoSize = true;
			lbl_Initials.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Initials.ForeColor = Color.Blue;
			lbl_Initials.Location = new Point( 79, 484 );
			lbl_Initials.Name = "lbl_Initials";
			lbl_Initials.Size = new Size( 52, 19 );
			lbl_Initials.TabIndex = 51;
			lbl_Initials.Text = "Initials";
			lbl_Initials.TextAlign = ContentAlignment.MiddleRight;
			// 
			// lbx_MatchingPersons
			// 
			lbx_MatchingPersons.BackColor = Color.MistyRose;
			lbx_MatchingPersons.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			lbx_MatchingPersons.ForeColor = Color.Blue;
			lbx_MatchingPersons.FormattingEnabled = true;
			lbx_MatchingPersons.ItemHeight = 15;
			lbx_MatchingPersons.Location = new Point( 563, 22 );
			lbx_MatchingPersons.Name = "lbx_MatchingPersons";
			lbx_MatchingPersons.Size = new Size( 306, 574 );
			lbx_MatchingPersons.TabIndex = 1;
			lbx_MatchingPersons.TabStop = false;
			lbx_MatchingPersons.Click +=  lbx_MatchingPersons_Click ;
			// 
			// tbx_Notes
			// 
			tbx_Notes.BackColor = SystemColors.Window;
			tbx_Notes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Notes.Location = new Point( 141, 428 );
			tbx_Notes.Name = "tbx_Notes";
			tbx_Notes.Size = new Size( 416, 25 );
			tbx_Notes.TabIndex = 13;
			tbx_Notes.TextChanged +=  tbx_Notes_TextChanged ;
			tbx_Notes.Enter +=  tbx_Notes_Enter ;
			tbx_Notes.Leave +=  tbx_Notes_Leave ;
			// 
			// lbl_Notes
			// 
			lbl_Notes.AutoSize = true;
			lbl_Notes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Notes.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Notes.Location = new Point( 79, 428 );
			lbl_Notes.Name = "lbl_Notes";
			lbl_Notes.Size = new Size( 48, 19 );
			lbl_Notes.TabIndex = 88;
			lbl_Notes.Text = "Notes";
			lbl_Notes.TextAlign = ContentAlignment.MiddleRight;
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 141, 608 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.PlaceholderText = "--";
			tbx_Messages.Size = new Size( 589, 25 );
			tbx_Messages.TabIndex = 141;
			tbx_Messages.TabStop = false;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			label2.ForeColor = Color.FromArgb(     192,     0,     0 );
			label2.Location = new Point( 473, 398 );
			label2.Name = "label2";
			label2.Size = new Size( 71, 17 );
			label2.TabIndex = 136;
			label2.Text = "EHS Order";
			// 
			// tbx_EhsOrder
			// 
			tbx_EhsOrder.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_EhsOrder.Location = new Point( 420, 393 );
			tbx_EhsOrder.Name = "tbx_EhsOrder";
			tbx_EhsOrder.ReadOnly = true;
			tbx_EhsOrder.Size = new Size( 50, 25 );
			tbx_EhsOrder.TabIndex = 135;
			tbx_EhsOrder.TabStop = false;
			// 
			// chk_SundayMass
			// 
			chk_SundayMass.AutoSize = true;
			chk_SundayMass.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_SundayMass.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_SundayMass.Location = new Point( 420, 367 );
			chk_SundayMass.Name = "chk_SundayMass";
			chk_SundayMass.Size = new Size( 113, 21 );
			chk_SundayMass.TabIndex = 134;
			chk_SundayMass.Text = "Sunday Mass?";
			chk_SundayMass.UseVisualStyleBackColor = true;
			chk_SundayMass.CheckedChanged +=  chk_SundayMass_CheckedChanged ;
			// 
			// chk_Vigil
			// 
			chk_Vigil.AutoSize = true;
			chk_Vigil.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Vigil.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Vigil.Location = new Point( 420, 343 );
			chk_Vigil.Name = "chk_Vigil";
			chk_Vigil.Size = new Size( 62, 21 );
			chk_Vigil.TabIndex = 133;
			chk_Vigil.Text = "Vigil?";
			chk_Vigil.UseVisualStyleBackColor = true;
			chk_Vigil.CheckedChanged +=  chk_Vigil_CheckedChanged ;
			// 
			// chk_Sacristan
			// 
			chk_Sacristan.AutoSize = true;
			chk_Sacristan.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Sacristan.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Sacristan.Location = new Point( 420, 319 );
			chk_Sacristan.Name = "chk_Sacristan";
			chk_Sacristan.Size = new Size( 88, 21 );
			chk_Sacristan.TabIndex = 132;
			chk_Sacristan.Text = "Sacristan?";
			chk_Sacristan.UseVisualStyleBackColor = true;
			chk_Sacristan.CheckedChanged +=  chk_Sacristan_CheckedChanged ;
			// 
			// chk_Minister
			// 
			chk_Minister.AutoSize = true;
			chk_Minister.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Minister.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Minister.Location = new Point( 420, 295 );
			chk_Minister.Name = "chk_Minister";
			chk_Minister.Size = new Size( 84, 21 );
			chk_Minister.TabIndex = 131;
			chk_Minister.Text = "Minister?";
			chk_Minister.UseVisualStyleBackColor = true;
			chk_Minister.CheckedChanged +=  chk_Minister_CheckedChanged ;
			// 
			// chk_TimeTalent
			// 
			chk_TimeTalent.AutoSize = true;
			chk_TimeTalent.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_TimeTalent.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_TimeTalent.Location = new Point( 420, 271 );
			chk_TimeTalent.Name = "chk_TimeTalent";
			chk_TimeTalent.Size = new Size( 118, 21 );
			chk_TimeTalent.TabIndex = 130;
			chk_TimeTalent.Text = "Time + Talent?";
			chk_TimeTalent.UseVisualStyleBackColor = true;
			chk_TimeTalent.CheckedChanged +=  chk_TimeTalent_CheckedChanged ;
			// 
			// chk_Export
			// 
			chk_Export.AutoSize = true;
			chk_Export.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Export.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Export.Location = new Point( 420, 79 );
			chk_Export.Name = "chk_Export";
			chk_Export.Size = new Size( 72, 21 );
			chk_Export.TabIndex = 129;
			chk_Export.Text = "Export?";
			chk_Export.UseVisualStyleBackColor = true;
			chk_Export.CheckedChanged +=  chk_Export_CheckedChanged ;
			// 
			// chk_DefaultRow
			// 
			chk_DefaultRow.AutoSize = true;
			chk_DefaultRow.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_DefaultRow.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_DefaultRow.Location = new Point( 420, 55 );
			chk_DefaultRow.Name = "chk_DefaultRow";
			chk_DefaultRow.Size = new Size( 109, 21 );
			chk_DefaultRow.TabIndex = 128;
			chk_DefaultRow.Text = "Default Row?";
			chk_DefaultRow.UseVisualStyleBackColor = true;
			chk_DefaultRow.CheckedChanged +=  chk_DefaultRow_CheckedChanged ;
			// 
			// chk_NoRightPerson
			// 
			chk_NoRightPerson.AutoSize = true;
			chk_NoRightPerson.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_NoRightPerson.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_NoRightPerson.Location = new Point( 420, 175 );
			chk_NoRightPerson.Name = "chk_NoRightPerson";
			chk_NoRightPerson.Size = new Size( 134, 21 );
			chk_NoRightPerson.TabIndex = 127;
			chk_NoRightPerson.Text = "No Right-Person?";
			chk_NoRightPerson.UseVisualStyleBackColor = true;
			chk_NoRightPerson.CheckedChanged +=  chk_NoRightPerson_CheckedChanged ;
			// 
			// chk_NewLeftPerson
			// 
			chk_NewLeftPerson.AutoSize = true;
			chk_NewLeftPerson.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_NewLeftPerson.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_NewLeftPerson.Location = new Point( 420, 151 );
			chk_NewLeftPerson.Name = "chk_NewLeftPerson";
			chk_NewLeftPerson.Size = new Size( 134, 21 );
			chk_NewLeftPerson.TabIndex = 126;
			chk_NewLeftPerson.Text = "New Left-Person?";
			chk_NewLeftPerson.UseVisualStyleBackColor = true;
			chk_NewLeftPerson.CheckedChanged +=  chk_NewLeftPerson_CheckedChanged ;
			// 
			// chk_HolySomething
			// 
			chk_HolySomething.AutoSize = true;
			chk_HolySomething.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_HolySomething.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_HolySomething.Location = new Point( 420, 223 );
			chk_HolySomething.Name = "chk_HolySomething";
			chk_HolySomething.Size = new Size( 133, 21 );
			chk_HolySomething.TabIndex = 125;
			chk_HolySomething.Text = "Holy Something?";
			chk_HolySomething.UseVisualStyleBackColor = true;
			chk_HolySomething.CheckedChanged +=  chk_HolySomething_CheckedChanged ;
			// 
			// chk_Enlightened
			// 
			chk_Enlightened.AutoSize = true;
			chk_Enlightened.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Enlightened.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Enlightened.Location = new Point( 420, 199 );
			chk_Enlightened.Name = "chk_Enlightened";
			chk_Enlightened.Size = new Size( 107, 21 );
			chk_Enlightened.TabIndex = 124;
			chk_Enlightened.Text = "Enlightened?";
			chk_Enlightened.UseVisualStyleBackColor = true;
			chk_Enlightened.CheckedChanged +=  chk_Enlightened_CheckedChanged ;
			// 
			// chk_Selected
			// 
			chk_Selected.AutoSize = true;
			chk_Selected.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Selected.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Selected.Location = new Point( 420, 31 );
			chk_Selected.Name = "chk_Selected";
			chk_Selected.Size = new Size( 84, 21 );
			chk_Selected.TabIndex = 123;
			chk_Selected.Text = "Selected?";
			chk_Selected.UseVisualStyleBackColor = true;
			chk_Selected.CheckedChanged +=  chk_Selected_CheckedChanged ;
			// 
			// chk_Blocked
			// 
			chk_Blocked.AutoSize = true;
			chk_Blocked.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Blocked.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Blocked.Location = new Point( 420, 103 );
			chk_Blocked.Name = "chk_Blocked";
			chk_Blocked.Size = new Size( 81, 21 );
			chk_Blocked.TabIndex = 137;
			chk_Blocked.Text = "Blocked?";
			chk_Blocked.UseVisualStyleBackColor = true;
			chk_Blocked.CheckedChanged +=  chk_Blocked_CheckedChanged ;
			// 
			// chk_Inactive
			// 
			chk_Inactive.AutoSize = true;
			chk_Inactive.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Inactive.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Inactive.Location = new Point( 420, 127 );
			chk_Inactive.Name = "chk_Inactive";
			chk_Inactive.Size = new Size( 81, 21 );
			chk_Inactive.TabIndex = 138;
			chk_Inactive.Text = "Inactive?";
			chk_Inactive.UseVisualStyleBackColor = true;
			chk_Inactive.CheckedChanged +=  chk_Inactive_CheckedChanged ;
			// 
			// chk_StTheresa
			// 
			chk_StTheresa.AutoSize = true;
			chk_StTheresa.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_StTheresa.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_StTheresa.Location = new Point( 420, 247 );
			chk_StTheresa.Name = "chk_StTheresa";
			chk_StTheresa.Size = new Size( 106, 21 );
			chk_StTheresa.TabIndex = 139;
			chk_StTheresa.Text = "St Theresa's?";
			chk_StTheresa.UseVisualStyleBackColor = true;
			chk_StTheresa.CheckedChanged +=  chk_StTheresa_CheckedChanged ;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			label3.ForeColor = Color.Blue;
			label3.Location = new Point( 58, 35 );
			label3.Name = "label3";
			label3.Size = new Size( 78, 19 );
			label3.TabIndex = 118;
			label3.Text = "Pre-Find...";
			// 
			// tbx_Matches
			// 
			tbx_Matches.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Matches.Location = new Point( 141, 32 );
			tbx_Matches.Name = "tbx_Matches";
			tbx_Matches.Size = new Size( 233, 23 );
			tbx_Matches.TabIndex = 0;
			tbx_Matches.TextChanged +=  tbx_Matches_TextChanged ;
			tbx_Matches.Leave +=  tbx_Matches_Leave ;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font( "Segoe UI", 14.25F,    FontStyle.Bold  |  FontStyle.Underline , GraphicsUnit.Point );
			label1.ForeColor = Color.Blue;
			label1.Location = new Point( 5, 454 );
			label1.Name = "label1";
			label1.Size = new Size( 146, 25 );
			label1.TabIndex = 105;
			label1.Text = "Derived Names";
			// 
			// btn_ElaborateNames
			// 
			btn_ElaborateNames.BackColor = Color.FromArgb(     255,     255,     192 );
			btn_ElaborateNames.FlatStyle = FlatStyle.Popup;
			btn_ElaborateNames.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_ElaborateNames.ForeColor = Color.Maroon;
			btn_ElaborateNames.Location = new Point( 380, 64 );
			btn_ElaborateNames.Name = "btn_ElaborateNames";
			btn_ElaborateNames.Size = new Size( 20, 20 );
			btn_ElaborateNames.TabIndex = 2;
			btn_ElaborateNames.TextAlign = ContentAlignment.TopCenter;
			tool_Tips.SetToolTip( btn_ElaborateNames, "Clears fields (restart data entry)." );
			btn_ElaborateNames.UseVisualStyleBackColor = false;
			btn_ElaborateNames.Click +=  btn_ElaborateNames_Click ;
			// 
			// btn_ClearWeddingDate
			// 
			btn_ClearWeddingDate.BackColor = Color.FromArgb(     255,     255,     192 );
			btn_ClearWeddingDate.FlatStyle = FlatStyle.Popup;
			btn_ClearWeddingDate.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_ClearWeddingDate.ForeColor = Color.Maroon;
			btn_ClearWeddingDate.Location = new Point( 380, 369 );
			btn_ClearWeddingDate.Name = "btn_ClearWeddingDate";
			btn_ClearWeddingDate.Size = new Size( 20, 20 );
			btn_ClearWeddingDate.TabIndex = 13;
			btn_ClearWeddingDate.TextAlign = ContentAlignment.TopCenter;
			tool_Tips.SetToolTip( btn_ClearWeddingDate, "Clears wedding date." );
			btn_ClearWeddingDate.UseVisualStyleBackColor = false;
			btn_ClearWeddingDate.Click +=  btn_ClearWeddingDate_Click ;
			// 
			// btn_ClearDeathDate
			// 
			btn_ClearDeathDate.BackColor = Color.FromArgb(     255,     255,     192 );
			btn_ClearDeathDate.FlatStyle = FlatStyle.Popup;
			btn_ClearDeathDate.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_ClearDeathDate.ForeColor = Color.Maroon;
			btn_ClearDeathDate.Location = new Point( 380, 341 );
			btn_ClearDeathDate.Name = "btn_ClearDeathDate";
			btn_ClearDeathDate.Size = new Size( 20, 20 );
			btn_ClearDeathDate.TabIndex = 11;
			btn_ClearDeathDate.TextAlign = ContentAlignment.TopCenter;
			tool_Tips.SetToolTip( btn_ClearDeathDate, "Clears death date." );
			btn_ClearDeathDate.UseVisualStyleBackColor = false;
			btn_ClearDeathDate.Click +=  btn_ClearDeathDate_Click ;
			// 
			// btn_ClearBirthDate
			// 
			btn_ClearBirthDate.BackColor = Color.FromArgb(     255,     255,     192 );
			btn_ClearBirthDate.FlatStyle = FlatStyle.Popup;
			btn_ClearBirthDate.Font = new Font( "Rockwell", 11F, FontStyle.Bold, GraphicsUnit.Point );
			btn_ClearBirthDate.ForeColor = Color.Maroon;
			btn_ClearBirthDate.Location = new Point( 380, 311 );
			btn_ClearBirthDate.Name = "btn_ClearBirthDate";
			btn_ClearBirthDate.Size = new Size( 20, 20 );
			btn_ClearBirthDate.TabIndex = 9;
			btn_ClearBirthDate.TextAlign = ContentAlignment.TopCenter;
			tool_Tips.SetToolTip( btn_ClearBirthDate, "Clears birthdate." );
			btn_ClearBirthDate.UseVisualStyleBackColor = false;
			btn_ClearBirthDate.Click +=  btn_ClearBirthDate_Click ;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_DbFunctions, mnu_FindPerson, mnu_ExportPerson, mnu_FirstPerson, mnu_NextPerson, mnu_PreviousPerson, mnu_LastPerson, mnu_Person_X, tbx_FindPk, tbx_PkPerson } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.Size = new Size( 903, 29 );
			mnu_Strip.TabIndex = 1;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_DbFunctions
			// 
			mnu_DbFunctions.DropDownItems.AddRange( new ToolStripItem[] { mnu_NewPerson, mnu_InsertPerson, mnu_UpdatePerson } );
			mnu_DbFunctions.Name = "mnu_DbFunctions";
			mnu_DbFunctions.Size = new Size( 36, 25 );
			mnu_DbFunctions.Text = "DB";
			mnu_DbFunctions.ToolTipText = "New, INSERT, UPDATE functions.";
			// 
			// mnu_NewPerson
			// 
			mnu_NewPerson.Name = "mnu_NewPerson";
			mnu_NewPerson.Size = new Size( 160, 22 );
			mnu_NewPerson.Text = "New Person";
			mnu_NewPerson.Click +=  mnu_NewPerson_Click ;
			// 
			// mnu_InsertPerson
			// 
			mnu_InsertPerson.Name = "mnu_InsertPerson";
			mnu_InsertPerson.Size = new Size( 160, 22 );
			mnu_InsertPerson.Text = "INSERT Person";
			mnu_InsertPerson.Click +=  mnu_InsertPerson_Click ;
			// 
			// mnu_UpdatePerson
			// 
			mnu_UpdatePerson.Name = "mnu_UpdatePerson";
			mnu_UpdatePerson.Size = new Size( 160, 22 );
			mnu_UpdatePerson.Text = "UPDATE Person";
			mnu_UpdatePerson.Click +=  mnu_UpdatePerson_Click ;
			// 
			// mnu_FindPerson
			// 
			mnu_FindPerson.Name = "mnu_FindPerson";
			mnu_FindPerson.Size = new Size( 83, 25 );
			mnu_FindPerson.Text = "Find Person";
			mnu_FindPerson.Click +=  mnu_FindPerson_Click ;
			// 
			// mnu_ExportPerson
			// 
			mnu_ExportPerson.DropDownItems.AddRange( new ToolStripItem[] { mnu_ExportCurrentPerson, mnu_ExportRecentPerson_1, mnu_ExportRecentPerson_7, mnu_ExportRecentPerson_30, mnu_ExportAllPersons } );
			mnu_ExportPerson.Name = "mnu_ExportPerson";
			mnu_ExportPerson.Size = new Size( 56, 25 );
			mnu_ExportPerson.Text = "Export";
			mnu_ExportPerson.ToolTipText = "Export-to-VCF options";
			// 
			// mnu_ExportCurrentPerson
			// 
			mnu_ExportCurrentPerson.Name = "mnu_ExportCurrentPerson";
			mnu_ExportCurrentPerson.Size = new Size( 184, 22 );
			mnu_ExportCurrentPerson.Text = "This Person";
			mnu_ExportCurrentPerson.Click +=  mnu_ExportCurrentPerson_Click ;
			// 
			// mnu_ExportRecentPerson_1
			// 
			mnu_ExportRecentPerson_1.Name = "mnu_ExportRecentPerson_1";
			mnu_ExportRecentPerson_1.Size = new Size( 184, 22 );
			mnu_ExportRecentPerson_1.Text = "Updated yesterday";
			mnu_ExportRecentPerson_1.Click +=  mnu_ExportRecentPerson_1_Click ;
			// 
			// mnu_ExportRecentPerson_7
			// 
			mnu_ExportRecentPerson_7.Name = "mnu_ExportRecentPerson_7";
			mnu_ExportRecentPerson_7.Size = new Size( 184, 22 );
			mnu_ExportRecentPerson_7.Text = "Updated last week";
			mnu_ExportRecentPerson_7.Click +=  mnu_ExportRecentPerson_7_Click ;
			// 
			// mnu_ExportRecentPerson_30
			// 
			mnu_ExportRecentPerson_30.Name = "mnu_ExportRecentPerson_30";
			mnu_ExportRecentPerson_30.Size = new Size( 184, 22 );
			mnu_ExportRecentPerson_30.Text = "Updated last month";
			mnu_ExportRecentPerson_30.Click +=  mnu_ExportRecentPerson_30_Click ;
			// 
			// mnu_ExportAllPersons
			// 
			mnu_ExportAllPersons.Name = "mnu_ExportAllPersons";
			mnu_ExportAllPersons.Size = new Size( 184, 22 );
			mnu_ExportAllPersons.Text = "Export All";
			mnu_ExportAllPersons.Click +=  mnu_ExportAllPersons_Click ;
			// 
			// mnu_FirstPerson
			// 
			mnu_FirstPerson.Name = "mnu_FirstPerson";
			mnu_FirstPerson.Size = new Size( 56, 25 );
			mnu_FirstPerson.Text = "|> n=1";
			mnu_FirstPerson.ToolTipText = "Move to first person in Person table.";
			mnu_FirstPerson.Click +=  mnu_FirstPerson_Click ;
			// 
			// mnu_NextPerson
			// 
			mnu_NextPerson.Name = "mnu_NextPerson";
			mnu_NextPerson.Size = new Size( 41, 25 );
			mnu_NextPerson.Text = "n+1";
			mnu_NextPerson.ToolTipText = "Move to the next person in the Person table.";
			mnu_NextPerson.Click +=  mnu_NextPerson_Click ;
			// 
			// mnu_PreviousPerson
			// 
			mnu_PreviousPerson.Name = "mnu_PreviousPerson";
			mnu_PreviousPerson.Size = new Size( 38, 25 );
			mnu_PreviousPerson.Text = "n-1";
			mnu_PreviousPerson.ToolTipText = "Move to the previous person in the Person table.";
			mnu_PreviousPerson.Click +=  mnu_PreviousPerson_Click ;
			// 
			// mnu_LastPerson
			// 
			mnu_LastPerson.Name = "mnu_LastPerson";
			mnu_LastPerson.Size = new Size( 53, 25 );
			mnu_LastPerson.Text = "nth <|";
			mnu_LastPerson.ToolTipText = "Move to the current last person in the Person table.";
			mnu_LastPerson.Click +=  mnu_LastPerson_Click ;
			// 
			// mnu_Person_X
			// 
			mnu_Person_X.DropDownItems.AddRange( new ToolStripItem[] { mnu_Person_X_Addresses, mnu_Person_X_Devices, mnu_Person_X_Tags, mnu_Person_X_Eddresses, mnu_Person_X_Websites, mnu_Person_X_Notes } );
			mnu_Person_X.Name = "mnu_Person_X";
			mnu_Person_X.Size = new Size( 70, 25 );
			mnu_Person_X.Text = "Person_X";
			mnu_Person_X.ToolTipText = "Person_X ... connections.";
			// 
			// mnu_Person_X_Addresses
			// 
			mnu_Person_X_Addresses.Name = "mnu_Person_X_Addresses";
			mnu_Person_X_Addresses.Size = new Size( 120, 22 );
			mnu_Person_X_Addresses.Text = "Address";
			mnu_Person_X_Addresses.Click +=  mnu_Person_X_Addresses_Click ;
			// 
			// mnu_Person_X_Devices
			// 
			mnu_Person_X_Devices.Name = "mnu_Person_X_Devices";
			mnu_Person_X_Devices.Size = new Size( 120, 22 );
			mnu_Person_X_Devices.Text = "Device";
			mnu_Person_X_Devices.Click +=  mnu_Person_X_Devices_Click ;
			// 
			// mnu_Person_X_Tags
			// 
			mnu_Person_X_Tags.Name = "mnu_Person_X_Tags";
			mnu_Person_X_Tags.Size = new Size( 120, 22 );
			mnu_Person_X_Tags.Text = "Tag";
			mnu_Person_X_Tags.Click +=  mnu_Person_X_Tags_Click ;
			// 
			// mnu_Person_X_Eddresses
			// 
			mnu_Person_X_Eddresses.Enabled = false;
			mnu_Person_X_Eddresses.Name = "mnu_Person_X_Eddresses";
			mnu_Person_X_Eddresses.Size = new Size( 120, 22 );
			mnu_Person_X_Eddresses.Text = "Eddress";
			mnu_Person_X_Eddresses.Click +=  mnu_Person_X_Eddresses_Click ;
			// 
			// mnu_Person_X_Websites
			// 
			mnu_Person_X_Websites.Enabled = false;
			mnu_Person_X_Websites.Name = "mnu_Person_X_Websites";
			mnu_Person_X_Websites.Size = new Size( 120, 22 );
			mnu_Person_X_Websites.Text = "Website";
			mnu_Person_X_Websites.Click +=  mnu_Person_X_Websites_Click ;
			// 
			// mnu_Person_X_Notes
			// 
			mnu_Person_X_Notes.Enabled = false;
			mnu_Person_X_Notes.Name = "mnu_Person_X_Notes";
			mnu_Person_X_Notes.Size = new Size( 120, 22 );
			mnu_Person_X_Notes.Text = "Notes";
			mnu_Person_X_Notes.Click +=  mnu_Person_X_Notes_Click ;
			// 
			// tbx_FindPk
			// 
			tbx_FindPk.BorderStyle = BorderStyle.FixedSingle;
			tbx_FindPk.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_FindPk.Name = "tbx_FindPk";
			tbx_FindPk.Size = new Size( 100, 25 );
			tbx_FindPk.ToolTipText = "Insert PK + Return ...";
			tbx_FindPk.TextChanged +=  tbx_FindPk_TextChanged ;
			// 
			// tbx_PkPerson
			// 
			tbx_PkPerson.BackColor = Color.FromArgb(     255,     192,     192 );
			tbx_PkPerson.BorderStyle = BorderStyle.FixedSingle;
			tbx_PkPerson.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PkPerson.Name = "tbx_PkPerson";
			tbx_PkPerson.ReadOnly = true;
			tbx_PkPerson.Size = new Size( 100, 25 );
			tbx_PkPerson.Text = "PK = ...";
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add( tbx_Matches );
			groupBox1.Controls.Add( tbx_Messages );
			groupBox1.Controls.Add( lbl_MiddleNames );
			groupBox1.Controls.Add( lbl_GivenName );
			groupBox1.Controls.Add( label2 );
			groupBox1.Controls.Add( lbl_Notes );
			groupBox1.Controls.Add( tbx_EhsOrder );
			groupBox1.Controls.Add( lbl_Nickname );
			groupBox1.Controls.Add( chk_SundayMass );
			groupBox1.Controls.Add( lbl_ProperSurname );
			groupBox1.Controls.Add( tbx_NaturalName );
			groupBox1.Controls.Add( lbl_BirthName );
			groupBox1.Controls.Add( chk_Vigil );
			groupBox1.Controls.Add( tbx_Notes );
			groupBox1.Controls.Add( tbx_SortableName );
			groupBox1.Controls.Add( lbl_Prefixes );
			groupBox1.Controls.Add( chk_Sacristan );
			groupBox1.Controls.Add( lbl_Gender );
			groupBox1.Controls.Add( tbx_UpperSurname );
			groupBox1.Controls.Add( lbl_Suffixes );
			groupBox1.Controls.Add( chk_Minister );
			groupBox1.Controls.Add( tbx_ProperSurname );
			groupBox1.Controls.Add( btn_CurrencyNow );
			groupBox1.Controls.Add( lbl_BirthDate );
			groupBox1.Controls.Add( chk_TimeTalent );
			groupBox1.Controls.Add( btn_Close );
			groupBox1.Controls.Add( tbx_Suffixes );
			groupBox1.Controls.Add( lbl_DeathDate );
			groupBox1.Controls.Add( chk_Export );
			groupBox1.Controls.Add( btn_ClearBirthDate );
			groupBox1.Controls.Add( tbx_Prefixes );
			groupBox1.Controls.Add( lbl_WeddingDate );
			groupBox1.Controls.Add( chk_DefaultRow );
			groupBox1.Controls.Add( btn_ClearDeathDate );
			groupBox1.Controls.Add( tbx_BirthName );
			groupBox1.Controls.Add( lbl_SURNAME );
			groupBox1.Controls.Add( chk_NoRightPerson );
			groupBox1.Controls.Add( btn_ClearWeddingDate );
			groupBox1.Controls.Add( dbx_Birthday );
			groupBox1.Controls.Add( tbx_Initials );
			groupBox1.Controls.Add( chk_NewLeftPerson );
			groupBox1.Controls.Add( btn_ElaborateNames );
			groupBox1.Controls.Add( tbx_NickName );
			groupBox1.Controls.Add( lbl_NaturalName );
			groupBox1.Controls.Add( chk_HolySomething );
			groupBox1.Controls.Add( lbx_MatchingPersons );
			groupBox1.Controls.Add( dbx_WeddingDate );
			groupBox1.Controls.Add( lbl_Initials );
			groupBox1.Controls.Add( chk_Enlightened );
			groupBox1.Controls.Add( label1 );
			groupBox1.Controls.Add( tbx_MiddleNames );
			groupBox1.Controls.Add( lbl_SortableName );
			groupBox1.Controls.Add( chk_Selected );
			groupBox1.Controls.Add( lbl_CurrencyDate );
			groupBox1.Controls.Add( dbx_DeathDate );
			groupBox1.Controls.Add( label3 );
			groupBox1.Controls.Add( chk_Blocked );
			groupBox1.Controls.Add( tbx_Gender );
			groupBox1.Controls.Add( tbx_GivenName );
			groupBox1.Controls.Add( chk_StTheresa );
			groupBox1.Controls.Add( chk_Inactive );
			groupBox1.Controls.Add( dbx_CurrencyDate );
			groupBox1.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			groupBox1.Location = new Point( 12, 39 );
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size( 882, 652 );
			groupBox1.TabIndex = 142;
			groupBox1.TabStop = false;
			groupBox1.Text = "Person Manager";
			// 
			// FrmPerson
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_Close;
			ClientSize = new Size( 903, 713 );
			Controls.Add( groupBox1 );
			Controls.Add( mnu_Strip );
			FormBorderStyle = FormBorderStyle.Fixed3D;
			MainMenuStrip = mnu_Strip;
			Name = "FrmPerson";
			SizeGripStyle = SizeGripStyle.Hide;
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Person Manager";
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			groupBox1.ResumeLayout( false );
			groupBox1.PerformLayout();
			ResumeLayout( false );
			PerformLayout();

		}

		#endregion

		private Button btn_ClearBirthDate;
		private Button btn_ClearDeathDate;
		private Button btn_ClearWeddingDate;
		private Button btn_Close;
		private Button btn_CurrencyNow;
		private Button btn_ElaborateNames;
		private CheckBox chk_Blocked;
		private CheckBox chk_DefaultRow;
		private CheckBox chk_Enlightened;
		private CheckBox chk_Export;
		private CheckBox chk_HolySomething;
		private CheckBox chk_Inactive;
		private CheckBox chk_Minister;
		private CheckBox chk_NewLeftPerson;
		private CheckBox chk_NoRightPerson;
		private CheckBox chk_Sacristan;
		private CheckBox chk_Selected;
		private CheckBox chk_StTheresa;
		private CheckBox chk_SundayMass;
		private CheckBox chk_TimeTalent;
		private CheckBox chk_Vigil;
		private DateTimePicker dbx_Birthday;
		private DateTimePicker dbx_CurrencyDate;
		private DateTimePicker dbx_DeathDate;
		private DateTimePicker dbx_WeddingDate;
		private Label label1;
		private Label label2;
		private Label label3;
		private Label lbl_BirthDate;
		private Label lbl_BirthName;
		private Label lbl_CurrencyDate;
		private Label lbl_DeathDate;
		private Label lbl_Gender;
		private Label lbl_GivenName;
		private Label lbl_Initials;
		private Label lbl_MiddleNames;
		private Label lbl_NaturalName;
		private Label lbl_Nickname;
		private Label lbl_Notes;
		private Label lbl_PersonPK;
		private Label lbl_Prefixes;
		private Label lbl_ProperSurname;
		private Label lbl_SortableName;
		private Label lbl_Suffixes;
		private Label lbl_SURNAME;
		private Label lbl_WeddingDate;
		private ListBox lbx_MatchingPersons;
		private TextBox tbx_BirthName;
		private TextBox tbx_EhsOrder;
		private TextBox tbx_Gender;
		private TextBox tbx_GivenName;
		private TextBox tbx_Initials;
		private TextBox tbx_Matches;
		private TextBox tbx_Messages;
		private TextBox tbx_MiddleNames;
		private TextBox tbx_NaturalName;
		private TextBox tbx_NickName;
		private TextBox tbx_Notes;
		private TextBox tbx_PersonId;
		private TextBox tbx_Prefixes;
		private TextBox tbx_ProperSurname;
		private TextBox tbx_SortableName;
		private TextBox tbx_Suffixes;
		private TextBox tbx_UpperSurname;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_DbFunctions;
		private ToolStripMenuItem mnu_NewPerson;
		private ToolStripMenuItem mnu_InsertPerson;
		private ToolStripMenuItem mnu_UpdatePerson;
		protected ToolStripMenuItem mnu_FindPerson;
		private ToolStripMenuItem mnu_ExportPerson;
		private ToolStripMenuItem mnu_FirstPerson;
		private ToolStripMenuItem mnu_NextPerson;
		private ToolStripMenuItem mnu_PreviousPerson;
		private ToolStripMenuItem mnu_LastPerson;
		private ToolStripMenuItem mnu_ExportCurrentPerson;
		private ToolStripMenuItem mnu_ExportRecentPerson_1;
		private ToolStripMenuItem mnu_ExportRecentPerson_7;
		private ToolStripMenuItem mnu_ExportRecentPerson_30;
		private ToolStripMenuItem mnu_ExportAllPersons;
		private ToolStripTextBox tbx_PkPerson;
		private ToolStripTextBox tbx_FindPk;
		private ToolStripMenuItem mnu_Person_X;
		private ToolStripMenuItem mnu_Person_X_Addresses;
		private ToolStripMenuItem mnu_Person_X_Devices;
		private ToolStripMenuItem mnu_Person_X_Eddresses;
		private ToolStripMenuItem mnu_Person_X_Tags;
		private ToolStripMenuItem mnu_Person_X_Websites;
		private ToolStripMenuItem mnu_Person_X_Notes;
		private ToolTip tool_Tips;
		private GroupBox groupBox1;
	}
}