namespace CONTACTS.INTERFACE.FORMS
{
	public partial class FrmAddress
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
			if (disposing && (components != null))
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
			cbx_PostalCode = new ComboBox();
			tbx_LongIsoCode = new TextBox();
			cbx_ProvinceName = new ComboBox();
			cbx_Country = new ComboBox();
			tbx_CountryCode = new TextBox();
			lbl_CountryCode = new Label();
			lbl_Metropolitan = new Label();
			lbl_PostalCode = new Label();
			tbx_ShortIsoCode = new TextBox();
			tbx_ProvinceName = new TextBox();
			tbx_PostalCode = new TextBox();
			tbx_CountryName = new TextBox();
			lbl_ProvinceCode = new Label();
			tbx_HouseNumber = new TextBox();
			lbl_CountryName = new Label();
			tbx_ProvinceCode = new TextBox();
			tbx_Metropolitan = new TextBox();
			lbl_Province = new Label();
			tbx_Extension = new TextBox();
			cbx_StreetName = new ComboBox();
			tbx_Suburb = new TextBox();
			cbx_City = new ComboBox();
			tbx_RuralDelivery = new TextBox();
			lbl_Suburb = new Label();
			lbl_City = new Label();
			lbl_Extention = new Label();
			tbx_City = new TextBox();
			lbl_HouseNumber = new Label();
			cbx_Suburb = new ComboBox();
			cbx_StreetType = new ComboBox();
			tbx_Assemblage = new TextBox();
			tbx_StreetName = new TextBox();
			lbl_Assemblage = new Label();
			lbl_RuralDelivery = new Label();
			lbl_StreetName = new Label();
			lbl_Compass = new Label();
			tbx_Level = new TextBox();
			tbx_Compass = new TextBox();
			tbx_BoxNumber = new TextBox();
			tbx_StreetType = new TextBox();
			lbl_StreetType = new Label();
			lbl_Level = new Label();
			lbl_POBox = new Label();
			tbx_Unit = new TextBox();
			lbl_Unit = new Label();
			btn_CloseForm = new Button();
			lbl_PkAddress = new Label();
			tbx_PkAddress = new TextBox();
			lbl_IsoCodes = new Label();
			lbl_Country = new Label();
			chk_Christmas = new CheckBox();
			tbx_FkCountry = new TextBox();
			cbx_ProvinceCode = new ComboBox();
			cbx_Metropolitan = new ComboBox();
			tbx_Messages = new TextBox();
			chk_X_Person = new CheckBox();
			chk_DefaultRow = new CheckBox();
			chk_X_Family = new CheckBox();
			chk_X_Group = new CheckBox();
			chk_Selected = new CheckBox();
			chk_Unattached = new CheckBox();
			mnu_Strip = new MenuStrip();
			mnu_DbFunctions = new ToolStripMenuItem();
			mnu_NewAddress = new ToolStripMenuItem();
			mnu_InsertAddress = new ToolStripMenuItem();
			mnu_UpdateAddress = new ToolStripMenuItem();
			mnu_FindAddress = new ToolStripMenuItem();
			mnu_FirstAddress = new ToolStripMenuItem();
			mnu_NextAddress = new ToolStripMenuItem();
			mnu_PreviousAddress = new ToolStripMenuItem();
			mnu_LastAddress = new ToolStripMenuItem();
			tbx_FindPk = new ToolStripTextBox();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// cbx_PostalCode
			// 
			cbx_PostalCode.BackColor = Color.PaleTurquoise;
			cbx_PostalCode.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_PostalCode.FormattingEnabled = true;
			cbx_PostalCode.Location = new Point( 293, 383 );
			cbx_PostalCode.Name = "cbx_PostalCode";
			cbx_PostalCode.Size = new Size( 172, 24 );
			cbx_PostalCode.TabIndex = 2;
			cbx_PostalCode.SelectedValueChanged +=  cbx_PostalCode_SelectedValueChanged ;
			// 
			// tbx_LongIsoCode
			// 
			tbx_LongIsoCode.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_LongIsoCode.Location = new Point( 402, 615 );
			tbx_LongIsoCode.Name = "tbx_LongIsoCode";
			tbx_LongIsoCode.Size = new Size( 60, 22 );
			tbx_LongIsoCode.TabIndex = 5;
			// 
			// cbx_ProvinceName
			// 
			cbx_ProvinceName.BackColor = Color.PaleTurquoise;
			cbx_ProvinceName.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_ProvinceName.FormattingEnabled = true;
			cbx_ProvinceName.Location = new Point( 293, 254 );
			cbx_ProvinceName.Name = "cbx_ProvinceName";
			cbx_ProvinceName.Size = new Size( 172, 24 );
			cbx_ProvinceName.TabIndex = 2;
			cbx_ProvinceName.SelectedValueChanged +=  cbx_Province_SelectedValueChanged ;
			// 
			// cbx_Country
			// 
			cbx_Country.BackColor = Color.PaleTurquoise;
			cbx_Country.DisplayMember = "\"CountryName\"";
			cbx_Country.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_Country.FormattingEnabled = true;
			cbx_Country.Location = new Point( 205, 553 );
			cbx_Country.Name = "cbx_Country";
			cbx_Country.Size = new Size( 259, 24 );
			cbx_Country.TabIndex = 0;
			cbx_Country.ValueMember = "\"PkAddress\"";
			cbx_Country.SelectedValueChanged +=  cbx_Country_SelectedValueChanged ;
			// 
			// tbx_CountryCode
			// 
			tbx_CountryCode.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_CountryCode.Location = new Point( 148, 613 );
			tbx_CountryCode.Name = "tbx_CountryCode";
			tbx_CountryCode.Size = new Size( 52, 22 );
			tbx_CountryCode.TabIndex = 3;
			// 
			// lbl_CountryCode
			// 
			lbl_CountryCode.AutoSize = true;
			lbl_CountryCode.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_CountryCode.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_CountryCode.Location = new Point( 18, 616 );
			lbl_CountryCode.Name = "lbl_CountryCode";
			lbl_CountryCode.Size = new Size( 126, 19 );
			lbl_CountryCode.TabIndex = 62;
			lbl_CountryCode.Text = "Country Code: cd";
			// 
			// lbl_Metropolitan
			// 
			lbl_Metropolitan.AutoSize = true;
			lbl_Metropolitan.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Metropolitan.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Metropolitan.Location = new Point( 21, 230 );
			lbl_Metropolitan.Name = "lbl_Metropolitan";
			lbl_Metropolitan.Size = new Size( 123, 19 );
			lbl_Metropolitan.TabIndex = 40;
			lbl_Metropolitan.Text = "Metropolitan: mt";
			// 
			// lbl_PostalCode
			// 
			lbl_PostalCode.AutoSize = true;
			lbl_PostalCode.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_PostalCode.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_PostalCode.Location = new Point( 31, 385 );
			lbl_PostalCode.Name = "lbl_PostalCode";
			lbl_PostalCode.Size = new Size( 113, 19 );
			lbl_PostalCode.TabIndex = 50;
			lbl_PostalCode.Text = "Postal Code: pc";
			// 
			// tbx_ShortIsoCode
			// 
			tbx_ShortIsoCode.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_ShortIsoCode.Location = new Point( 336, 615 );
			tbx_ShortIsoCode.Name = "tbx_ShortIsoCode";
			tbx_ShortIsoCode.Size = new Size( 60, 22 );
			tbx_ShortIsoCode.TabIndex = 4;
			// 
			// tbx_ProvinceName
			// 
			tbx_ProvinceName.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_ProvinceName.Location = new Point( 149, 254 );
			tbx_ProvinceName.Name = "tbx_ProvinceName";
			tbx_ProvinceName.Size = new Size( 138, 22 );
			tbx_ProvinceName.TabIndex = 3;
			tbx_ProvinceName.TextChanged +=  tbx_ProvinceName_TextChanged ;
			tbx_ProvinceName.Enter +=  tbx_ProvinceName_Enter ;
			tbx_ProvinceName.Leave +=  tbx_ProvinceName_Leave ;
			// 
			// tbx_PostalCode
			// 
			tbx_PostalCode.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PostalCode.Location = new Point( 149, 383 );
			tbx_PostalCode.Name = "tbx_PostalCode";
			tbx_PostalCode.Size = new Size( 138, 22 );
			tbx_PostalCode.TabIndex = 3;
			tbx_PostalCode.TextChanged +=  tbx_PostalCode_TextChanged ;
			tbx_PostalCode.Enter +=  tbx_PostalCode_Enter ;
			tbx_PostalCode.Leave +=  tbx_PostalCode_Leave ;
			// 
			// tbx_CountryName
			// 
			tbx_CountryName.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_CountryName.Location = new Point( 148, 584 );
			tbx_CountryName.Name = "tbx_CountryName";
			tbx_CountryName.Size = new Size( 316, 22 );
			tbx_CountryName.TabIndex = 2;
			// 
			// lbl_ProvinceCode
			// 
			lbl_ProvinceCode.AutoSize = true;
			lbl_ProvinceCode.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_ProvinceCode.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_ProvinceCode.Location = new Point( 12, 285 );
			lbl_ProvinceCode.Name = "lbl_ProvinceCode";
			lbl_ProvinceCode.Size = new Size( 132, 19 );
			lbl_ProvinceCode.TabIndex = 46;
			lbl_ProvinceCode.Text = "Province Code: pa";
			// 
			// tbx_HouseNumber
			// 
			tbx_HouseNumber.BackColor = Color.White;
			tbx_HouseNumber.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_HouseNumber.Location = new Point( 149, 38 );
			tbx_HouseNumber.Name = "tbx_HouseNumber";
			tbx_HouseNumber.Size = new Size( 138, 23 );
			tbx_HouseNumber.TabIndex = 0;
			tbx_HouseNumber.TextChanged +=  tbx_HouseNumber_TextChanged ;
			tbx_HouseNumber.Enter +=  tbx_HouseNumber_Enter ;
			tbx_HouseNumber.Leave +=  tbx_HouseNumber_Leave ;
			// 
			// lbl_CountryName
			// 
			lbl_CountryName.AutoSize = true;
			lbl_CountryName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_CountryName.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_CountryName.Location = new Point( 14, 587 );
			lbl_CountryName.Name = "lbl_CountryName";
			lbl_CountryName.Size = new Size( 130, 19 );
			lbl_CountryName.TabIndex = 59;
			lbl_CountryName.Text = "Country Name: cy";
			// 
			// tbx_ProvinceCode
			// 
			tbx_ProvinceCode.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_ProvinceCode.Location = new Point( 149, 284 );
			tbx_ProvinceCode.Name = "tbx_ProvinceCode";
			tbx_ProvinceCode.Size = new Size( 138, 22 );
			tbx_ProvinceCode.TabIndex = 5;
			tbx_ProvinceCode.TextChanged +=  tbx_ProvinceCode_TextChanged ;
			tbx_ProvinceCode.Enter +=  tbx_ProvinceCode_Enter ;
			tbx_ProvinceCode.Leave +=  tbx_ProvinceCode_Leave ;
			// 
			// tbx_Metropolitan
			// 
			tbx_Metropolitan.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Metropolitan.Location = new Point( 149, 226 );
			tbx_Metropolitan.Name = "tbx_Metropolitan";
			tbx_Metropolitan.Size = new Size( 138, 22 );
			tbx_Metropolitan.TabIndex = 1;
			tbx_Metropolitan.TextChanged +=  tbx_Metropolitan_TextChanged ;
			tbx_Metropolitan.Enter +=  tbx_Metropolitan_Enter ;
			tbx_Metropolitan.Leave +=  tbx_Metropolitan_Leave ;
			// 
			// lbl_Province
			// 
			lbl_Province.AutoSize = true;
			lbl_Province.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Province.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Province.Location = new Point( 51, 256 );
			lbl_Province.Name = "lbl_Province";
			lbl_Province.Size = new Size( 93, 19 );
			lbl_Province.TabIndex = 43;
			lbl_Province.Text = "Province: pv";
			// 
			// tbx_Extension
			// 
			tbx_Extension.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Extension.Location = new Point( 149, 511 );
			tbx_Extension.Name = "tbx_Extension";
			tbx_Extension.Size = new Size( 316, 22 );
			tbx_Extension.TabIndex = 3;
			tbx_Extension.TextChanged +=  tbx_Extension_TextChanged ;
			tbx_Extension.Enter +=  tbx_Extension_Enter ;
			tbx_Extension.Leave +=  tbx_Extension_Leave ;
			// 
			// cbx_StreetName
			// 
			cbx_StreetName.BackColor = Color.PaleTurquoise;
			cbx_StreetName.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_StreetName.FormattingEnabled = true;
			cbx_StreetName.Location = new Point( 293, 67 );
			cbx_StreetName.Name = "cbx_StreetName";
			cbx_StreetName.Size = new Size( 172, 24 );
			cbx_StreetName.TabIndex = 1;
			cbx_StreetName.SelectedValueChanged +=  cbx_StreetName_SelectedValueChanged ;
			// 
			// tbx_Suburb
			// 
			tbx_Suburb.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Suburb.Location = new Point( 149, 154 );
			tbx_Suburb.Name = "tbx_Suburb";
			tbx_Suburb.Size = new Size( 138, 23 );
			tbx_Suburb.TabIndex = 7;
			tbx_Suburb.TextChanged +=  tbx_Suburb_TextChanged ;
			tbx_Suburb.Enter +=  tbx_Suburb_Enter ;
			tbx_Suburb.Leave +=  tbx_Suburb_Leave ;
			// 
			// cbx_City
			// 
			cbx_City.BackColor = Color.PaleTurquoise;
			cbx_City.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_City.FormattingEnabled = true;
			cbx_City.Location = new Point( 293, 183 );
			cbx_City.Name = "cbx_City";
			cbx_City.Size = new Size( 172, 24 );
			cbx_City.TabIndex = 8;
			cbx_City.SelectedValueChanged +=  cbx_City_SelectedValueChanged ;
			// 
			// tbx_RuralDelivery
			// 
			tbx_RuralDelivery.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_RuralDelivery.Location = new Point( 149, 353 );
			tbx_RuralDelivery.Name = "tbx_RuralDelivery";
			tbx_RuralDelivery.Size = new Size( 138, 22 );
			tbx_RuralDelivery.TabIndex = 1;
			tbx_RuralDelivery.TextChanged +=  tbx_RuralDelivery_TextChanged ;
			tbx_RuralDelivery.Enter +=  tbx_RuralDelivery_Enter ;
			tbx_RuralDelivery.Leave +=  tbx_RuralDelivery_Leave ;
			// 
			// lbl_Suburb
			// 
			lbl_Suburb.AutoSize = true;
			lbl_Suburb.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Suburb.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Suburb.Location = new Point( 60, 158 );
			lbl_Suburb.Name = "lbl_Suburb";
			lbl_Suburb.Size = new Size( 80, 19 );
			lbl_Suburb.TabIndex = 33;
			lbl_Suburb.Text = "Suburb: sb";
			// 
			// lbl_City
			// 
			lbl_City.AutoSize = true;
			lbl_City.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_City.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_City.Location = new Point( 89, 187 );
			lbl_City.Name = "lbl_City";
			lbl_City.Size = new Size( 55, 19 );
			lbl_City.TabIndex = 37;
			lbl_City.Text = "City: ct";
			// 
			// lbl_Extention
			// 
			lbl_Extention.AutoSize = true;
			lbl_Extention.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Extention.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Extention.Location = new Point( 49, 514 );
			lbl_Extention.Name = "lbl_Extention";
			lbl_Extention.Size = new Size( 95, 19 );
			lbl_Extention.TabIndex = 15;
			lbl_Extention.Text = "Extention: ex";
			// 
			// tbx_City
			// 
			tbx_City.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_City.Location = new Point( 149, 184 );
			tbx_City.Name = "tbx_City";
			tbx_City.Size = new Size( 138, 23 );
			tbx_City.TabIndex = 9;
			tbx_City.TextChanged +=  tbx_City_TextChanged ;
			tbx_City.Enter +=  tbx_City_Enter ;
			tbx_City.Leave +=  tbx_City_Leave ;
			// 
			// lbl_HouseNumber
			// 
			lbl_HouseNumber.AutoSize = true;
			lbl_HouseNumber.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_HouseNumber.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_HouseNumber.Location = new Point( 9, 41 );
			lbl_HouseNumber.Name = "lbl_HouseNumber";
			lbl_HouseNumber.Size = new Size( 135, 19 );
			lbl_HouseNumber.TabIndex = 18;
			lbl_HouseNumber.Text = "House Number: hn";
			// 
			// cbx_Suburb
			// 
			cbx_Suburb.BackColor = Color.PaleTurquoise;
			cbx_Suburb.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_Suburb.FormattingEnabled = true;
			cbx_Suburb.Location = new Point( 293, 154 );
			cbx_Suburb.Name = "cbx_Suburb";
			cbx_Suburb.Size = new Size( 172, 24 );
			cbx_Suburb.TabIndex = 6;
			cbx_Suburb.SelectedValueChanged +=  cbx_Suburb_SelectedValueChanged ;
			// 
			// cbx_StreetType
			// 
			cbx_StreetType.BackColor = Color.PaleTurquoise;
			cbx_StreetType.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_StreetType.FormattingEnabled = true;
			cbx_StreetType.Location = new Point( 293, 96 );
			cbx_StreetType.Name = "cbx_StreetType";
			cbx_StreetType.Size = new Size( 172, 24 );
			cbx_StreetType.TabIndex = 3;
			cbx_StreetType.SelectedValueChanged +=  cbx_StreetType_SelectedValueChanged ;
			// 
			// tbx_Assemblage
			// 
			tbx_Assemblage.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Assemblage.Location = new Point( 149, 426 );
			tbx_Assemblage.Name = "tbx_Assemblage";
			tbx_Assemblage.Size = new Size( 315, 22 );
			tbx_Assemblage.TabIndex = 0;
			tbx_Assemblage.TextChanged +=  tbx_Assemblage_TextChanged ;
			tbx_Assemblage.Enter +=  tbx_Assemblage_Enter ;
			tbx_Assemblage.Leave +=  tbx_Assemblage_Leave ;
			// 
			// tbx_StreetName
			// 
			tbx_StreetName.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_StreetName.Location = new Point( 149, 67 );
			tbx_StreetName.Name = "tbx_StreetName";
			tbx_StreetName.Size = new Size( 138, 23 );
			tbx_StreetName.TabIndex = 2;
			tbx_StreetName.TextChanged +=  tbx_StreetName_TextChanged ;
			tbx_StreetName.Enter +=  tbx_StreetName_Enter ;
			tbx_StreetName.Leave +=  tbx_StreetName_Leave ;
			// 
			// lbl_Assemblage
			// 
			lbl_Assemblage.AutoSize = true;
			lbl_Assemblage.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Assemblage.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Assemblage.Location = new Point( 32, 428 );
			lbl_Assemblage.Name = "lbl_Assemblage";
			lbl_Assemblage.Size = new Size( 112, 19 );
			lbl_Assemblage.TabIndex = 6;
			lbl_Assemblage.Text = "Assemblage: as";
			// 
			// lbl_RuralDelivery
			// 
			lbl_RuralDelivery.AutoSize = true;
			lbl_RuralDelivery.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_RuralDelivery.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_RuralDelivery.Location = new Point( 16, 355 );
			lbl_RuralDelivery.Name = "lbl_RuralDelivery";
			lbl_RuralDelivery.Size = new Size( 128, 19 );
			lbl_RuralDelivery.TabIndex = 3;
			lbl_RuralDelivery.Text = "Rural Delivery: rd";
			// 
			// lbl_StreetName
			// 
			lbl_StreetName.AutoSize = true;
			lbl_StreetName.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_StreetName.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_StreetName.Location = new Point( 29, 67 );
			lbl_StreetName.Name = "lbl_StreetName";
			lbl_StreetName.Size = new Size( 115, 19 );
			lbl_StreetName.TabIndex = 22;
			lbl_StreetName.Text = "Street Name: sn";
			// 
			// lbl_Compass
			// 
			lbl_Compass.AutoSize = true;
			lbl_Compass.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Compass.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Compass.Location = new Point( 51, 128 );
			lbl_Compass.Name = "lbl_Compass";
			lbl_Compass.Size = new Size( 93, 19 );
			lbl_Compass.TabIndex = 29;
			lbl_Compass.Text = "Compass: cp";
			// 
			// tbx_Level
			// 
			tbx_Level.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Level.Location = new Point( 149, 455 );
			tbx_Level.Name = "tbx_Level";
			tbx_Level.Size = new Size( 138, 22 );
			tbx_Level.TabIndex = 1;
			tbx_Level.TextChanged +=  tbx_Level_TextChanged ;
			tbx_Level.Enter +=  tbx_Level_Enter ;
			tbx_Level.Leave +=  tbx_Level_Leave ;
			// 
			// tbx_Compass
			// 
			tbx_Compass.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Compass.Location = new Point( 149, 125 );
			tbx_Compass.Name = "tbx_Compass";
			tbx_Compass.Size = new Size( 138, 23 );
			tbx_Compass.TabIndex = 5;
			tbx_Compass.TextChanged +=  tbx_Compass_TextChanged ;
			tbx_Compass.Enter +=  tbx_Compass_Enter ;
			tbx_Compass.Leave +=  tbx_Compass_Leave ;
			// 
			// tbx_BoxNumber
			// 
			tbx_BoxNumber.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_BoxNumber.Location = new Point( 149, 324 );
			tbx_BoxNumber.Name = "tbx_BoxNumber";
			tbx_BoxNumber.Size = new Size( 138, 22 );
			tbx_BoxNumber.TabIndex = 0;
			tbx_BoxNumber.TextChanged +=  tbx_BoxNumber_TextChanged ;
			tbx_BoxNumber.Enter +=  tbx_BoxNumber_Enter ;
			tbx_BoxNumber.Leave +=  tbx_BoxNumber_Leave ;
			// 
			// tbx_StreetType
			// 
			tbx_StreetType.Font = new Font( "Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_StreetType.Location = new Point( 149, 96 );
			tbx_StreetType.Name = "tbx_StreetType";
			tbx_StreetType.Size = new Size( 138, 23 );
			tbx_StreetType.TabIndex = 4;
			tbx_StreetType.TextChanged +=  tbx_StreetType_TextChanged ;
			tbx_StreetType.Enter +=  tbx_StreetType_Enter ;
			tbx_StreetType.Leave +=  tbx_StreetType_Leave ;
			// 
			// lbl_StreetType
			// 
			lbl_StreetType.AutoSize = true;
			lbl_StreetType.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_StreetType.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_StreetType.Location = new Point( 40, 99 );
			lbl_StreetType.Name = "lbl_StreetType";
			lbl_StreetType.Size = new Size( 104, 19 );
			lbl_StreetType.TabIndex = 26;
			lbl_StreetType.Text = "Street Type: st";
			// 
			// lbl_Level
			// 
			lbl_Level.AutoSize = true;
			lbl_Level.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Level.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Level.Location = new Point( 80, 457 );
			lbl_Level.Name = "lbl_Level";
			lbl_Level.Size = new Size( 64, 19 );
			lbl_Level.TabIndex = 9;
			lbl_Level.Text = "Level: lv";
			// 
			// lbl_POBox
			// 
			lbl_POBox.AutoSize = true;
			lbl_POBox.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_POBox.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_POBox.Location = new Point( 60, 327 );
			lbl_POBox.Name = "lbl_POBox";
			lbl_POBox.Size = new Size( 84, 19 );
			lbl_POBox.TabIndex = 0;
			lbl_POBox.Text = "PO Box: bx";
			// 
			// tbx_Unit
			// 
			tbx_Unit.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Unit.Location = new Point( 149, 484 );
			tbx_Unit.Name = "tbx_Unit";
			tbx_Unit.Size = new Size( 138, 22 );
			tbx_Unit.TabIndex = 2;
			tbx_Unit.TextChanged +=  tbx_Unit_TextChanged ;
			tbx_Unit.Enter +=  tbx_Unit_Enter ;
			tbx_Unit.Leave +=  tbx_Unit_Leave ;
			// 
			// lbl_Unit
			// 
			lbl_Unit.AutoSize = true;
			lbl_Unit.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Unit.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Unit.Location = new Point( 84, 486 );
			lbl_Unit.Name = "lbl_Unit";
			lbl_Unit.Size = new Size( 60, 19 );
			lbl_Unit.TabIndex = 12;
			lbl_Unit.Text = "Unit: un";
			// 
			// btn_CloseForm
			// 
			btn_CloseForm.BackColor = Color.FromArgb(     224,     224,     224 );
			btn_CloseForm.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_CloseForm.ForeColor = Color.Maroon;
			btn_CloseForm.Location = new Point( 490, 599 );
			btn_CloseForm.Name = "btn_CloseForm";
			btn_CloseForm.Size = new Size( 135, 35 );
			btn_CloseForm.TabIndex = 8;
			btn_CloseForm.Text = "Close";
			btn_CloseForm.UseVisualStyleBackColor = false;
			btn_CloseForm.Click +=  btn_CloseForm_Click ;
			// 
			// lbl_PkAddress
			// 
			lbl_PkAddress.AutoSize = true;
			lbl_PkAddress.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_PkAddress.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_PkAddress.Location = new Point( 359, 37 );
			lbl_PkAddress.Name = "lbl_PkAddress";
			lbl_PkAddress.Size = new Size( 30, 21 );
			lbl_PkAddress.TabIndex = 4;
			lbl_PkAddress.Text = "PK";
			// 
			// tbx_PkAddress
			// 
			tbx_PkAddress.AcceptsReturn = true;
			tbx_PkAddress.BackColor = Color.FromArgb(     192,     192,     255 );
			tbx_PkAddress.Enabled = false;
			tbx_PkAddress.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_PkAddress.Location = new Point( 392, 35 );
			tbx_PkAddress.Name = "tbx_PkAddress";
			tbx_PkAddress.PlaceholderText = "PK";
			tbx_PkAddress.ReadOnly = true;
			tbx_PkAddress.Size = new Size( 73, 25 );
			tbx_PkAddress.TabIndex = 0;
			tbx_PkAddress.TabStop = false;
			// 
			// lbl_IsoCodes
			// 
			lbl_IsoCodes.AutoSize = true;
			lbl_IsoCodes.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_IsoCodes.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_IsoCodes.Location = new Point( 253, 615 );
			lbl_IsoCodes.Name = "lbl_IsoCodes";
			lbl_IsoCodes.Size = new Size( 81, 19 );
			lbl_IsoCodes.TabIndex = 65;
			lbl_IsoCodes.Text = "ISO Codes:";
			// 
			// lbl_Country
			// 
			lbl_Country.AutoSize = true;
			lbl_Country.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			lbl_Country.ForeColor = Color.FromArgb(     192,     0,     0 );
			lbl_Country.Location = new Point( 60, 557 );
			lbl_Country.Name = "lbl_Country";
			lbl_Country.Size = new Size( 84, 19 );
			lbl_Country.TabIndex = 56;
			lbl_Country.Text = "Country: fk";
			// 
			// chk_Christmas
			// 
			chk_Christmas.AutoSize = true;
			chk_Christmas.Font = new Font( "Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Christmas.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Christmas.Location = new Point( 490, 221 );
			chk_Christmas.Name = "chk_Christmas";
			chk_Christmas.Size = new Size( 99, 23 );
			chk_Christmas.TabIndex = 2;
			chk_Christmas.Text = "Christmas?";
			chk_Christmas.UseVisualStyleBackColor = true;
			chk_Christmas.CheckedChanged +=  chk_Christmas_CheckedChanged ;
			// 
			// tbx_FkCountry
			// 
			tbx_FkCountry.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_FkCountry.Location = new Point( 149, 554 );
			tbx_FkCountry.Name = "tbx_FkCountry";
			tbx_FkCountry.Size = new Size( 51, 22 );
			tbx_FkCountry.TabIndex = 1;
			tbx_FkCountry.TabStop = false;
			// 
			// cbx_ProvinceCode
			// 
			cbx_ProvinceCode.BackColor = Color.PaleTurquoise;
			cbx_ProvinceCode.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_ProvinceCode.FormattingEnabled = true;
			cbx_ProvinceCode.Location = new Point( 293, 283 );
			cbx_ProvinceCode.Name = "cbx_ProvinceCode";
			cbx_ProvinceCode.Size = new Size( 172, 24 );
			cbx_ProvinceCode.TabIndex = 4;
			cbx_ProvinceCode.SelectedValueChanged +=  cbx_ProvinceCode_SelectedValueChanged ;
			// 
			// cbx_Metropolitan
			// 
			cbx_Metropolitan.BackColor = Color.PaleTurquoise;
			cbx_Metropolitan.Font = new Font( "Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			cbx_Metropolitan.FormattingEnabled = true;
			cbx_Metropolitan.Location = new Point( 293, 226 );
			cbx_Metropolitan.Name = "cbx_Metropolitan";
			cbx_Metropolitan.Size = new Size( 172, 24 );
			cbx_Metropolitan.TabIndex = 0;
			cbx_Metropolitan.SelectedValueChanged +=  cbx_Metropolitan_SelectedValueChanged ;
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 148, 643 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 477, 23 );
			tbx_Messages.TabIndex = 147;
			tbx_Messages.TabStop = false;
			// 
			// chk_X_Person
			// 
			chk_X_Person.AutoSize = true;
			chk_X_Person.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_X_Person.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_X_Person.Location = new Point( 490, 146 );
			chk_X_Person.Name = "chk_X_Person";
			chk_X_Person.Size = new Size( 89, 21 );
			chk_X_Person.TabIndex = 153;
			chk_X_Person.Text = "X_Person?";
			chk_X_Person.UseVisualStyleBackColor = true;
			chk_X_Person.CheckedChanged +=  chk_X_Person_CheckedChanged ;
			// 
			// chk_DefaultRow
			// 
			chk_DefaultRow.AutoSize = true;
			chk_DefaultRow.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_DefaultRow.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_DefaultRow.Location = new Point( 490, 96 );
			chk_DefaultRow.Name = "chk_DefaultRow";
			chk_DefaultRow.Size = new Size( 109, 21 );
			chk_DefaultRow.TabIndex = 151;
			chk_DefaultRow.Text = "Default Row?";
			chk_DefaultRow.UseVisualStyleBackColor = true;
			chk_DefaultRow.CheckedChanged +=  chk_DefaultRow_CheckedChanged ;
			// 
			// chk_X_Family
			// 
			chk_X_Family.AutoSize = true;
			chk_X_Family.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_X_Family.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_X_Family.Location = new Point( 490, 196 );
			chk_X_Family.Name = "chk_X_Family";
			chk_X_Family.Size = new Size( 88, 21 );
			chk_X_Family.TabIndex = 150;
			chk_X_Family.Text = "X_Family?";
			chk_X_Family.UseVisualStyleBackColor = true;
			chk_X_Family.CheckedChanged +=  chk_X_Family_CheckedChanged ;
			// 
			// chk_X_Group
			// 
			chk_X_Group.AutoSize = true;
			chk_X_Group.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_X_Group.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_X_Group.Location = new Point( 490, 171 );
			chk_X_Group.Name = "chk_X_Group";
			chk_X_Group.Size = new Size( 85, 21 );
			chk_X_Group.TabIndex = 149;
			chk_X_Group.Text = "X_Group?";
			chk_X_Group.UseVisualStyleBackColor = true;
			chk_X_Group.CheckedChanged +=  chk_X_Group_CheckedChanged ;
			// 
			// chk_Selected
			// 
			chk_Selected.AutoSize = true;
			chk_Selected.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Selected.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Selected.Location = new Point( 490, 71 );
			chk_Selected.Name = "chk_Selected";
			chk_Selected.Size = new Size( 84, 21 );
			chk_Selected.TabIndex = 148;
			chk_Selected.Text = "Selected?";
			chk_Selected.UseVisualStyleBackColor = true;
			chk_Selected.CheckedChanged +=  chk_Selected_CheckedChanged ;
			// 
			// chk_Unattached
			// 
			chk_Unattached.AutoSize = true;
			chk_Unattached.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			chk_Unattached.ForeColor = Color.FromArgb(     192,     0,     0 );
			chk_Unattached.Location = new Point( 490, 121 );
			chk_Unattached.Name = "chk_Unattached";
			chk_Unattached.Size = new Size( 103, 21 );
			chk_Unattached.TabIndex = 154;
			chk_Unattached.Text = "Unattached?";
			chk_Unattached.UseVisualStyleBackColor = true;
			chk_Unattached.CheckedChanged +=  chk_Unattached_CheckedChanged ;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_DbFunctions, mnu_FindAddress, mnu_FirstAddress, mnu_NextAddress, mnu_PreviousAddress, mnu_LastAddress, tbx_FindPk } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.Size = new Size( 641, 27 );
			mnu_Strip.TabIndex = 156;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_DbFunctions
			// 
			mnu_DbFunctions.DropDownItems.AddRange( new ToolStripItem[] { mnu_NewAddress, mnu_InsertAddress, mnu_UpdateAddress } );
			mnu_DbFunctions.Name = "mnu_DbFunctions";
			mnu_DbFunctions.Size = new Size( 36, 23 );
			mnu_DbFunctions.Text = "DB";
			mnu_DbFunctions.ToolTipText = "New, INSERT, UPDATE functions.";
			// 
			// mnu_NewAddress
			// 
			mnu_NewAddress.Name = "mnu_NewAddress";
			mnu_NewAddress.Size = new Size( 166, 22 );
			mnu_NewAddress.Text = "New Address";
			mnu_NewAddress.Click +=  mnu_NewAddress_Click ;
			// 
			// mnu_InsertAddress
			// 
			mnu_InsertAddress.Name = "mnu_InsertAddress";
			mnu_InsertAddress.Size = new Size( 166, 22 );
			mnu_InsertAddress.Text = "INSERT Address";
			mnu_InsertAddress.Click +=  mnu_InsertAddress_Click ;
			// 
			// mnu_UpdateAddress
			// 
			mnu_UpdateAddress.Name = "mnu_UpdateAddress";
			mnu_UpdateAddress.Size = new Size( 166, 22 );
			mnu_UpdateAddress.Text = "UPDATE Address";
			mnu_UpdateAddress.Click +=  mnu_UpdateAddress_Click ;
			// 
			// mnu_FindAddress
			// 
			mnu_FindAddress.Name = "mnu_FindAddress";
			mnu_FindAddress.Size = new Size( 89, 23 );
			mnu_FindAddress.Text = "Find Address";
			mnu_FindAddress.Click +=  mnu_FindAddress_Click ;
			// 
			// mnu_FirstAddress
			// 
			mnu_FirstAddress.Name = "mnu_FirstAddress";
			mnu_FirstAddress.Size = new Size( 48, 23 );
			mnu_FirstAddress.Text = "| n=1";
			mnu_FirstAddress.ToolTipText = "Move to first address in Address table.";
			mnu_FirstAddress.Click +=  mnu_FirstAddress_Click ;
			// 
			// mnu_NextAddress
			// 
			mnu_NextAddress.Name = "mnu_NextAddress";
			mnu_NextAddress.Size = new Size( 41, 23 );
			mnu_NextAddress.Text = "n+1";
			mnu_NextAddress.ToolTipText = "Move to the next address in the Address table.";
			mnu_NextAddress.Click +=  mnu_NextAddress_Click ;
			// 
			// mnu_PreviousAddress
			// 
			mnu_PreviousAddress.Name = "mnu_PreviousAddress";
			mnu_PreviousAddress.Size = new Size( 38, 23 );
			mnu_PreviousAddress.Text = "n-1";
			mnu_PreviousAddress.ToolTipText = "Move to the previous address in the Address table.";
			mnu_PreviousAddress.Click +=  mnu_PreviousAddress_Click ;
			// 
			// mnu_LastAddress
			// 
			mnu_LastAddress.Name = "mnu_LastAddress";
			mnu_LastAddress.Size = new Size( 45, 23 );
			mnu_LastAddress.Text = "nth |";
			mnu_LastAddress.ToolTipText = "Move to the current last address in the Address table.";
			mnu_LastAddress.Click +=  mnu_LastAddress_Click ;
			// 
			// tbx_FindPk
			// 
			tbx_FindPk.BorderStyle = BorderStyle.FixedSingle;
			tbx_FindPk.Name = "tbx_FindPk";
			tbx_FindPk.Size = new Size( 100, 23 );
			tbx_FindPk.ToolTipText = "Insert Pk_Address + Return ...";
			tbx_FindPk.TextChanged +=  tbx_FindPk_TextChanged ;
			// 
			// FrmAddress
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_CloseForm;
			ClientSize = new Size( 641, 683 );
			Controls.Add( mnu_Strip );
			Controls.Add( chk_Unattached );
			Controls.Add( chk_X_Person );
			Controls.Add( chk_DefaultRow );
			Controls.Add( chk_X_Family );
			Controls.Add( chk_X_Group );
			Controls.Add( chk_Selected );
			Controls.Add( tbx_Messages );
			Controls.Add( chk_Christmas );
			Controls.Add( tbx_Assemblage );
			Controls.Add( lbl_Unit );
			Controls.Add( cbx_Country );
			Controls.Add( lbl_CountryName );
			Controls.Add( tbx_BoxNumber );
			Controls.Add( lbl_Country );
			Controls.Add( tbx_RuralDelivery );
			Controls.Add( lbl_IsoCodes );
			Controls.Add( tbx_Unit );
			Controls.Add( tbx_CountryName );
			Controls.Add( cbx_ProvinceCode );
			Controls.Add( tbx_ShortIsoCode );
			Controls.Add( lbl_RuralDelivery );
			Controls.Add( tbx_FkCountry );
			Controls.Add( lbl_Level );
			Controls.Add( lbl_CountryCode );
			Controls.Add( tbx_StreetName );
			Controls.Add( tbx_LongIsoCode );
			Controls.Add( tbx_CountryCode );
			Controls.Add( lbl_POBox );
			Controls.Add( tbx_Level );
			Controls.Add( cbx_Metropolitan );
			Controls.Add( lbl_Assemblage );
			Controls.Add( lbl_Extention );
			Controls.Add( tbx_Extension );
			Controls.Add( cbx_Suburb );
			Controls.Add( cbx_PostalCode );
			Controls.Add( tbx_PostalCode );
			Controls.Add( lbl_PostalCode );
			Controls.Add( cbx_StreetName );
			Controls.Add( lbl_Province );
			Controls.Add( tbx_Metropolitan );
			Controls.Add( tbx_ProvinceCode );
			Controls.Add( cbx_ProvinceName );
			Controls.Add( lbl_ProvinceCode );
			Controls.Add( tbx_ProvinceName );
			Controls.Add( lbl_Metropolitan );
			Controls.Add( tbx_HouseNumber );
			Controls.Add( tbx_Suburb );
			Controls.Add( lbl_HouseNumber );
			Controls.Add( cbx_City );
			Controls.Add( cbx_StreetType );
			Controls.Add( lbl_Suburb );
			Controls.Add( lbl_StreetName );
			Controls.Add( lbl_Compass );
			Controls.Add( lbl_City );
			Controls.Add( tbx_Compass );
			Controls.Add( tbx_StreetType );
			Controls.Add( tbx_City );
			Controls.Add( lbl_StreetType );
			Controls.Add( btn_CloseForm );
			Controls.Add( lbl_PkAddress );
			Controls.Add( tbx_PkAddress );
			Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			Name = "FrmAddress";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Addresses";
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			ResumeLayout( false );
			PerformLayout();

		}

		#endregion
		private Button btn_CloseForm;
		private ComboBox cbx_City;
		private ComboBox cbx_Country;
		private ComboBox cbx_Metropolitan;
		private ComboBox cbx_PostalCode;
		private ComboBox cbx_ProvinceCode;
		private ComboBox cbx_ProvinceName;
		private ComboBox cbx_StreetName;
		private ComboBox cbx_StreetType;
		private ComboBox cbx_Suburb;
		private Label lbl_Assemblage;
		private Label lbl_City;
		private Label lbl_Compass;
		private Label lbl_Country;
		private Label lbl_CountryCode;
		private Label lbl_CountryName;
		private Label lbl_Extention;
		private Label lbl_HouseNumber;
		private Label lbl_IsoCodes;
		private Label lbl_Level;
		private Label lbl_Metropolitan;
		private Label lbl_PkAddress;
		private Label lbl_POBox;
		private Label lbl_PostalCode;
		private Label lbl_Province;
		private Label lbl_ProvinceCode;
		private Label lbl_RuralDelivery;
		private Label lbl_StreetName;
		private Label lbl_StreetType;
		private Label lbl_Suburb;
		private Label lbl_Unit;
		private TextBox tbx_Assemblage;
		private TextBox tbx_BoxNumber;
		private TextBox tbx_City;
		private TextBox tbx_Compass;
		private TextBox tbx_CountryCode;
		private TextBox tbx_CountryName;
		private TextBox tbx_Extension;
		private TextBox tbx_FkCountry;
		private TextBox tbx_HouseNumber;
		private TextBox tbx_Level;
		private TextBox tbx_LongIsoCode;
		private TextBox tbx_Metropolitan;
		private TextBox tbx_PkAddress;
		private TextBox tbx_PostalCode;
		private TextBox tbx_ProvinceCode;
		private TextBox tbx_ProvinceName;
		private TextBox tbx_RuralDelivery;
		private TextBox tbx_ShortIsoCode;
		private TextBox tbx_StreetName;
		private TextBox tbx_StreetType;
		private TextBox tbx_Suburb;
		private TextBox tbx_Unit;
		private TextBox tbx_Messages;
		private CheckBox chk_Selected;
		private CheckBox chk_DefaultRow;
		private CheckBox chk_Unattached;
		private CheckBox chk_X_Person;
		private CheckBox chk_X_Group;
		private CheckBox chk_X_Family;
		private CheckBox chk_Christmas;
		private MenuStrip mnu_Strip;
		private ToolStripMenuItem mnu_DbFunctions;
		private ToolStripMenuItem mnu_NewAddress;
		private ToolStripMenuItem mnu_InsertAddress;
		private ToolStripMenuItem mnu_UpdateAddress;
		protected ToolStripMenuItem mnu_FindAddress;
		private ToolStripMenuItem mnu_FirstAddress;
		private ToolStripMenuItem mnu_NextAddress;
		private ToolStripMenuItem mnu_PreviousAddress;
		private ToolStripMenuItem mnu_LastAddress;
		private ToolStripTextBox tbx_FindPk;
	}
}