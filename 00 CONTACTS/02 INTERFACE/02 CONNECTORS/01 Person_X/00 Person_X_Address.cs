//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using GLOBAL_DB			= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnector;
using MESSENGER			= CONTACTS.GLOBAL.TOOLS.Messenger;
//LOCAL:PERSON
using PERSON_ROW		= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT		= CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
using SELECT_ADDRESS	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select;
//LOCAL:PERSON_X_ADDRESS
using XADDRESS			= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS;
using XADDRESS_COUNT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Count.IsConnected;
using XADDRESS_INSERT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Insert.Persons_X_Address;
using XADDRESS_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
using XADDRESS_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Select;
//LOCAL:ADDRESS
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
//INTERFACE
using FIND_ADDRESS		= CONTACTS.INTERFACE.DIALOGS.DlgFindAddress;
using LBX_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.ListBoxAddress;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Address : Form
	{
		#region DECLARATIONS
		private GLOBAL_DB db_Connector = new GLOBAL_DB();
		private static MESSENGER _Messenger;

		private PERSON_ROW _PersonRow = new PERSON_SELECT.DefaultPerson().Execute;
		private ADDRESS_ROW _AddressRow = new SELECT_ADDRESS.DefaultAddress().Execute;
		private LBX_ADDRESS _LbxAddress;

		private string _MsgConnectionSuccess = "Connect Person to Address successful.";
		private string _MsgConnectionFailed = "Connect Person to Address failed.";
		#endregion


		#region CONSTRUCTION
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Address()
		{
			//This constructor is not used in a 'production' context.
			InitializeComponent();
			Person = new PERSON_SELECT.DefaultPerson().Execute;
			_LbxAddress = new LBX_ADDRESS( lbx_Address, PkPerson );
			_LbxAddress.InsertLineValues();

			InitialiseForm();
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Address( PERSON_ROW person_row )
		{
			InitializeComponent();
			Person = person_row;
			_LbxAddress = new LBX_ADDRESS( lbx_Address, PkPerson );
			_LbxAddress.InsertLineValues();
			InitialiseForm();
		}
		#endregion


		#region RESPONDERS
		//___________________________________________________________________________________________________________________________________________
		private PERSON_ROW Person
		{
			get { return _PersonRow; }
			set
			{
				_PersonRow = value;
				DisplayPerson();
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkPerson
		{
			get { return Person.PkPerson.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string PkPersonAsText
		{
			get { return Person.PkPerson.AsString; }
		}
		//___________________________________________________________________________________________________________________________________________
		private ADDRESS_ROW Address
		{
			get { return _AddressRow; }
			set
			{
				_AddressRow = value;
				//DisplayListBoxAddress();
			}
		}
		/*
		
		|Person_X_Address form	
		|receives	A Person row from the Person form
		|sends		PK_Person to the control

			|Address Control : base BaseAddress
			|receives pk_person & lbx control from P_X_A form
			|retrieves	P_X_Address rows (plural) using pk_person as an fk_person into the _X_ table.
			|retrieves	ADDRESS_ROW using the fk_address from a p_x_a row
			|Sends (via SQL) the ADDRESS_ROW to the base class


				|BaseAddress : base
				|receives ADDRESS_ROW from Address control
				|sends it into TheGiantSwitch

					| TheGiantSwitch 
					receives ADDRESS_ROW from BaseAddress
					converts it into actual address data but mixed with reconstruction coeds that were not replaced	

				|retrieves a raw, unstructured result string from TheGiantSwitch
				|Converts it into a string[]

			|retrieves a string[] from BaseAddress, sends it into the control

		|All done. Piece o' piss, mate ... .
		 
		*/
		//___________________________________________________________________________________________________________________________________________
		private int PkAddress
		{
			get { return Address.PkAddress.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string PkAddressAsText
		{
			get { return Address.PkAddress.AsString; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string Message
		{
			set { _Messenger.Message = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private void FindAddress()
		{
			FIND_ADDRESS dlg_find_address = new FIND_ADDRESS();

			dlg_find_address.ShowDialog();
			if ( dlg_find_address.DialogResult == DialogResult.OK )
			{
				Address = dlg_find_address.SelectedAddress;
				tbx_PkAddress.Text = PkAddressAsText;
				return;
			}
		}
		#endregion


		#region DISPLAY PERSON, ADDRESS, PERSON'S ADDRESSES, & ADDRESS' PERSONS
		//___________________________________________________________________________________________________________________________________________________
		private void DisplayPerson()
		{
			tbx_PkPerson.Text = PkPersonAsText;
			tbx_PersonName.Text = Person.NaturalName.AsIs;
		}
		//___________________________________________________________________________________________________________________________________________________
		private void DisplayAddress()
		{
			tbx_PkAddress.Text = PkAddressAsText;
			//listbox_address.InsertLineValues();
		}
		#endregion


		#region BUTTON/MENU CLICKS
		//___________________________________________________________________________________________________________________________________________________
		private void btn_Close_Click( object sender, EventArgs e )
		{
			this.Close();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void mnu_FindAddress_Click( object sender, EventArgs e )
		{
			FindAddress();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void mnu_ConnectPersonXAddress_Click( object sender, EventArgs e )
		{
			if ( new XADDRESS_COUNT( PkPerson, PkAddress ).Execute )
			{
				Message = "Address already connected ... .";
				return;
			}


			if ( new XADDRESS_INSERT( PkPerson, PkAddress ).Execute )
			{
				Message = _MsgConnectionSuccess;
			}
			else
			{
				Message = _MsgConnectionFailed;

			}
		}
		//___________________________________________________________________________________________________________________________________________________
		private void mnu_DisconnectPersonXAddress_Click( object sender, EventArgs e )
		{

		}
		#endregion


		#region INITIALISATION
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseForm()
		{
			this.Text = db_Connector.PartiallyQualifiedFileName;
			_Messenger = new MESSENGER( this.tbx_Messages );

			DisplayPerson();
		}
		#endregion
	}
}
