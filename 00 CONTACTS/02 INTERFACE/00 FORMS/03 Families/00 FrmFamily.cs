//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using static CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
using DATE_TIME		= CONTACTS.GLOBAL.DATABASE.COLUMN.Date_Time;
using EVENT_STATE	= CONTACTS.GLOBAL.TOOLS.EventState;
//LOCAL FAMILY
using FAMILY		= CONTACTS.LOCAL.PRIMARY.FAMILY.Row;
using FAMILYS		= CONTACTS.LOCAL.PRIMARY.FAMILY.Table;
using GLOBAL_DB		= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnector;
using GLOBAL_LIKE	= CONTACTS.GLOBAL.DATABASE.ROW.LikeRow;
using GLOBAL_PRESET = CONTACTS.GLOBAL.VALUES.CONSTANT.Preset;
using IS_FAMILY		= CONTACTS.LOCAL.PRIMARY.FAMILY.Database.Count.IsFamilyExtant;
using MATCH_FAMILYS = CONTACTS.LOCAL.PRIMARY.FAMILY.Database.Like.MatchingFamilies;
using MESSENGER		= CONTACTS.GLOBAL.TOOLS.Messenger;
//LOCAL PERSON
using PERSON		= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using TXT_GATHER	= CONTACTS.GLOBAL.TOOLS.TextAccumulator;

#region TODO LIST
#endregion

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.FORMS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class FrmFamily : Form
	{
		#region DECLARATIONS
		private GLOBAL_DB db_Connector = new GLOBAL_DB();
		private static FAMILYS all_Familys = new FAMILYS();
		private FAMILY one_Family;
		private GLOBAL_LIKE[] matching_Familys;

		private TXT_GATHER txt_Accumulator;
		private static EVENT_STATE _EventState;
		private static MESSENGER _Messenger;
		#endregion


		#region CONSTANTS
		private const string _PkPrefix = "PK = ";
		#endregion


		#region CONSTRUCTION
		//___________________________________________________________________________________________________________________________________________
		public FrmFamily()
		{
			InitializeComponent();

			_EventState = new EVENT_STATE();
			_Messenger = new MESSENGER( this.tbx_Messages );

			InitialiseForm();
		}
		//___________________________________________________________________________________________________________________________________________
		public FrmFamily( int family_pk )
		{
			InitializeComponent();

			_EventState = new EVENT_STATE();
			_Messenger = new MESSENGER( this.tbx_Messages );

			InitialiseForm( family_pk );
		}
		#endregion


		#region DISPLAY
		//___________________________________________________________________________________________________________________________________________
		private void DisplayFamily()
		{
			_EventState.DisableEvents();

			tbx_PkFamily.Text = PkFamilyAsText;
			tbx_LeftPersonName.Text = LeftPerson.SortableName.AsIs;
			tbx_RightPersonName.Text = RightPerson.SortableName.AsIs;
			tbx_PkFamily.Text = PkFamilyAsText;
			cbx_FamilyType.Text = FamilyType;
			tbx_Notes.Text = Notes;

			//Derived names.
			tbx_FamilyName.Text = FamilyName;
			tbx_SortableName.Text = SortableName;
			tbx_JointName.Text = JointName;
			tbx_NaturalName.Text = NaturalName;
			tbx_PostalName.Text = PostalName;

			chk_IsSelected.Checked = Selected;
			chk_IsDefaultFamily.Checked = DefaultFamily;
			chk_IsExport.Checked = Export;
			chk_IsBlocked.Checked = Blocked;
			chk_IsInactive.Checked = Inactive;
			chk_IsChristmas.Checked = Christmas;
			chk_IsExChristmas.Checked = ExChristmas;
			chk_IsDissolved.Checked = Dissolved;
			chk_IsCorlettRd.Checked = CorlettRd;
			chk_IsStTheresa.Checked = StTheresa;

			ValuateWeddingDateboxes();

			_EventState.EnableEvents();
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisplayMatchingFamilies()
		{
			this.lbx_MatchingFamilies.Items.Clear();
			this.lbx_MatchingFamilies.Items.AddRange( matching_Familys.ToArray() );
		}
		#endregion


		#region 02 RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		private FAMILY Family
		{
			get { return one_Family; }
			set
			{
				one_Family = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkFamily
		{
			get { return Family.PkFamily.Value; }
			set 
			{
				if ( new IS_FAMILY( value ).Execute )
					Family = all_Familys.FamilyByKey( value );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private string PkFamilyAsText
		{
			get { return _PkPrefix + Family.PkFamily.AsString; }
			set { PkFamily = Convert.ToInt32( value ); }
		}
		//___________________________________________________________________________________________________________________________________________
		private PERSON LeftPerson
		{
			get { return Family.LeftPerson; }
			set
			{
				Family.NewLeftPerson = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private PERSON RightPerson
		{
			get { return Family.RightPerson; }
			set
			{
				Family.NewRightPerson = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private GLOBAL_LIKE SelectedFamily
		{
			set
			{
				GLOBAL_LIKE selected_row = ( GLOBAL_LIKE )lbx_MatchingFamilies.SelectedItem;
				if ( selected_row == null )
					return;

				PkFamily = selected_row.PkRow;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private string FamilyMatch
		{
			set
			{
				matching_Familys = new MATCH_FAMILYS( value ).Execute;
				if ( matching_Familys.Count() > 0 )
					DisplayMatchingFamilies();

			}
		}
		//___________________________________________________________________________________________________________________________________________
		private int FamilySelectedIndex
		{
			set
			{
				if ( value == GLOBAL_PRESET.NoItemSelected )
				{
					Family = all_Familys.DefaultFamily;
					_Messenger.NoItemSelected();
				}
				else
				{
					GLOBAL_LIKE like_row = ( GLOBAL_LIKE )( this.lbx_MatchingFamilies.SelectedItem );
					_Messenger.ValidSelection( like_row.LikeValue );
					this.PkFamily = like_row.PkRow;
				}

				this.tbx_LeftPersonName.Focus();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private string FamilyType
		{
			get { return Family.FamilyType.AsIs; }
			set
			{
				Family.NewFamilyType = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private string FamilyName
		{
			get { return Family.FamilyName.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string SortableName
		{
			get { return Family.SortableName.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string JointName
		{
			get { return Family.JointName.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string NaturalName
		{
			get { return Family.NaturalName.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string PostalName
		{
			get { return Family.PostalName.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string Notes
		{
			get { return Family.Notes.Value; }
			set
			{
				Family.NewNotes = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private DateTime Wedding_DateTime
		{
			get { return Family.WeddingDate.Value; }
			set
			{
				Family.NewWeddingDate = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private DATE_TIME Wedding_DATETIME
		{
			get { return Family.WeddingDate; }
			set
			{
				Family.NewWeddingDate = value.Value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private DateTime Currency_DateTime
		{
			get { return Family.CurrencyDate.Value; }
			set
			{
				Family.NewCurrencyDate = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private DATE_TIME Currency_DATETIME
		{
			get { return Family.CurrencyDate; }
			set
			{
				Family.NewCurrencyDate = value.Value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool Selected
		{
			get { return Family.Selected.Value; }
			set
			{
				Family.NewIsSelected = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool DefaultFamily
		{
			get { return Family.DefaultRow.Value; }
			set
			{
				Family.NewIsDefaultRow = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool Export
		{
			get { return Family.Export.Value; }
			set
			{
				Family.NewIsExport = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool Blocked
		{
			get { return Family.Blocked.Value; }
			set
			{
				Family.NewIsBlocked = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool Inactive
		{
			get { return Family.Inactive.Value; }
			set
			{
				Family.NewIsInactive = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool Christmas
		{
			get { return Family.Christmas.Value; }
			set
			{
				Family.NewIsChristmas = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool ExChristmas
		{
			get { return Family.ExChristmas.Value; }
			set
			{
				Family.NewIsExChristmas = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool Dissolved
		{
			get { return Family.Dissolved.Value; }
			set
			{
				Family.NewIsDissolved = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool CorlettRd
		{
			get { return Family.CorlettRd.Value; }
			set
			{
				Family.NewIsCorlettRd = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private bool StTheresa
		{
			get { return Family.StTheresa.Value; }
			set
			{
				Family.NewIsStTheresa = value;
				DisplayFamily();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void InsertFamily()
		{
			if ( all_Familys.InsertFamily( Family ) )
			{
				Family = all_Familys.CurrentFamily;
				_Messenger.InsertSucceeded();
			}
			else
			{
				_Messenger.InsertFailed();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void UpdateFamily()
		{
			if ( all_Familys.UpdateFamily( Family ) )
				_Messenger.UpdateSucceeded();
			else
				_Messenger.UpdateFailed();
		}
		//___________________________________________________________________________________________________________________________________________
		private void Accumulator( string s )
		{
			txt_Accumulator = new TXT_GATHER( s );
		}
		#endregion


		#region ENTER / CHANGE / LEAVE
		//___________________________________________________________________________________________________________________________________________
		private void tbx_Matches_TextChanged( object sender, EventArgs e )
		{
			FamilyMatch = this.tbx_Matches.Text;
		}

		#region 05 FAMILY TYPE
		//___________________________________________________________________________________________________________________________________________
		private void cbx_FamilyType_SelectedIndexChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				FamilyType = cbx_FamilyType.Text;
		}
		#endregion


		#region 06 NOTES
		//___________________________________________________________________________________________________________________________________________
		private void tbx_Notes_Enter( object sender, EventArgs e )
		{
			Accumulator( tbx_Notes.Text );
		}
		//___________________________________________________________________________________________________________________________________________
		private void tbx_Notes_TextChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Accumulator( tbx_Notes.Text );
		}
		//___________________________________________________________________________________________________________________________________________
		private void tbx_Notes_Leave( object sender, EventArgs e )
		{
			Notes = txt_Accumulator.AsIs;
		}
		#endregion


		#region 07 WEDDING DATE
		//___________________________________________________________________________________________________________________________________________
		private void dbx_WeddingDate_ValueChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Wedding_DateTime = dbx_WeddingDate.Value;
		}
		#endregion


		#region 08 CURRENCY DATE
		//___________________________________________________________________________________________________________________________________________
		private void dbx_CurrencyDate_ValueChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Currency_DateTime = dbx_CurrencyDate.Value;
		}
		#endregion


		#region CHECK_CHANGED IS_SELECTED (12) thru IS_ST_THERESA (21)
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsSelected_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Selected = chk_IsSelected.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsDefaultFamily_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				DefaultFamily = chk_IsDefaultFamily.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsExport_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Export = chk_IsExport.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsBlocked_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Blocked = chk_IsBlocked.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsInactive_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Inactive = chk_IsInactive.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsChristmas_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Christmas = chk_IsChristmas.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsExChristmas_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				ExChristmas = chk_IsExChristmas.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsDissolved_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				Dissolved = chk_IsDissolved.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsCorlettRd_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				CorlettRd = chk_IsCorlettRd.Checked;
		}
		//___________________________________________________________________________________________________________________________________________
		private void chk_IsStTheresa_CheckedChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				StTheresa = chk_IsStTheresa.Checked;
		}
		#endregion

		#endregion


		#region 04 CLICK
		//___________________________________________________________________________________________________________________________________________
		private void lbx_MatchingFamilies_Click( object sender, EventArgs e )
		{
			FamilySelectedIndex = lbx_MatchingFamilies.SelectedIndex;
		}
		//___________________________________________________________________________________________________________________________________________
		private void lbx_MatchingFamilies_DoubleClick( object sender, EventArgs e )
		{
			// TODO:Review what to do about in the context of Messenger.
			SelectedFamily = ( GLOBAL_LIKE )lbx_MatchingFamilies.SelectedItem;
		}
		//___________________________________________________________________________________________________________________________________________
		private void btn_TriggerDerivation_Click( object sender, EventArgs e )
		{
			Family.SetDerivedNames();
			DisplayFamily();
		}
		//___________________________________________________________________________________________________________________________________________
		private void btn_CurrencyNow_Click( object sender, EventArgs e )
		{
			Currency_DateTime = DateTime.Now;
		}
		//___________________________________________________________________________________________________________________________________________
		private void btn_ClearWeddingDate_Click( object sender, EventArgs e )
		{
			dbx_WeddingDate.CustomFormat = DATE_TIME.NullDateFormat;
			Wedding_DateTime = DATE_TIME.DbNullDate;
		}
		//___________________________________________________________________________________________________________________________________________
		private void btn_CloseForm_Click( object sender, EventArgs e )
		{
			this.Close();
		}
		#endregion


		#region MENU BAR CLICKS
		//___________________________________________________________________________________________________________________________________________
		private void mnu_NewFamily_Click( object sender, EventArgs e )
		{
			Family = all_Familys.NewFamily;
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_InsertFamily_Click( object sender, EventArgs e )
		{
			InsertFamily();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_UpdateFamily_Click( object sender, EventArgs e )
		{
			UpdateFamily();
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_FindFamily_Click( object sender, EventArgs e )
		{
			//TODO Do we need this?
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ExportCurrentFamily_Click( object sender, EventArgs e )
		{
			Family.ExportFamily();
			_Messenger.FamilyExported( Family.SortableName.Value );
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ExportRecentFamily_1_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ExportRecentFamily_7_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ExportRecentFamily_30_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_ExportAllFamilys_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_FirstFamily_Click( object sender, EventArgs e )
		{
			Family = all_Familys.FirstFamily;
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_NextFamily_Click( object sender, EventArgs e )
		{
			Family = all_Familys.NextFamily;
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_PreviousFamily_Click( object sender, EventArgs e )
		{
			Family = all_Familys.PreviousFamily;
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_LastFamily_Click( object sender, EventArgs e )
		{
			Family = all_Familys.LastFamily;
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_Family_X_Addresses_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_Family_X_Devices_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_Family_X_Tags_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_Family_X_Eddresses_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_Family_X_Websites_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void mnu_Family_X_Notes_Click( object sender, EventArgs e )
		{
		}
		//___________________________________________________________________________________________________________________________________________
		private void tbx_FindPk_TextChanged( object sender, EventArgs e )
		{
			if ( _EventState.IsEnabled )
				PkFamilyAsText = tbx_FindPk.Text;
		}
		#endregion



		#region INITIALISATION
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseForm()
		{
			Initial_Family = all_Familys.DefaultFamily;
			CommonInitialisers();
			DisplayFamily();
		}
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseForm( int family_pk )
		{
			Initial_Family = all_Familys.FamilyByKey( family_pk );
			CommonInitialisers();
			DisplayFamily();
		}
		//___________________________________________________________________________________________________________________________________________
		private FAMILY Initial_Family
		{
			set { one_Family = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private void CommonInitialisers()
		{
			PutHeader();
			SetTabIndices();
			ValuateWeddingDateboxes();
		}
		//___________________________________________________________________________________________________________________________________________
		private void PutHeader()
		{
			this.Text = db_Connector.PartiallyQualifiedFileName;
		}
		//___________________________________________________________________________________________________________________________________________
		private void ValuateWeddingDateboxes()
		{
			dbx_WeddingDate.CustomFormat = Family.WeddingDate.DatePickerFormat;
			dbx_WeddingDate.Value = Family.WeddingDate.DatePickerValue;
			this.dbx_CurrencyDate.Value = Family.CurrencyDate.Value;
		}
		//___________________________________________________________________________________________________________________________________________
		private void SetTabIndices()
		{
			tbx_Matches.TabIndex = 0;
			tbx_LeftPersonName.TabIndex = 1; //LeftPersonName.TabStop = false
			tbx_RightPersonName.TabIndex = 2; //RightPersonName.TabStop = false
			cbx_FamilyType.TabIndex = 3;
			tbx_Notes.TabIndex = 4;
			dbx_WeddingDate.TabIndex = 5;
			btn_ClearWeddingDate.TabIndex = 6;
			dbx_CurrencyDate.TabIndex = 7;
			btn_CurrencyNow.TabIndex = 8;
			chk_IsSelected.TabIndex = 9;
			chk_IsDefaultFamily.TabIndex = 10;
			chk_IsExport.TabIndex = 11;
			chk_IsBlocked.TabIndex = 12;
			chk_IsInactive.TabIndex = 13;
			chk_IsChristmas.TabIndex = 14;
			chk_IsExChristmas.TabIndex = 15;
			chk_IsDissolved.TabIndex = 16;
			chk_IsCorlettRd.TabIndex = 17;
			chk_IsStTheresa.TabIndex = 18;
			btn_TriggerDerivation.TabIndex = 19;
			btn_CloseForm.TabIndex = 30;

		}
		#endregion
	}
}
