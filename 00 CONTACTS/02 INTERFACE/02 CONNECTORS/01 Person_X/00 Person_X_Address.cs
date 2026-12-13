//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using MESSENGER			= CONTACTS.GLOBAL.TOOLS.Messenger;
//LOCAL:PERSON
using PERSON_ROW		= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT		= CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:PERSON_X_ADDRESS
using XADDRESS_COUNT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Count.IsConnected;
using XADDRESS_INSERT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Insert.Persons_X_Address;
//INTERFACE
using FIND_ADDRESS		= CONTACTS.INTERFACE.DIALOGS.DlgFindAddress;
using LBX_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTBOX.ListBoxAddress;
using TBX_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.TEXTBOX.TextBoxAddress;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Address : Form
	{
		#region DECLARATIONS
		private static MESSENGER _Messenger;

		private PERSON_ROW _PersonRow = new PERSON_SELECT.DefaultPerson().Execute;
		private LBX_ADDRESS _LbxAddress;
		private TBX_ADDRESS _TbxAddress;

		private string _FormHeaderText = "Person_X_Address Connector";
		private string _MsgConnectionSuccess = "Connect Person to Address successful.";
		private string _MsgConnectionFailed = "Connect Person to Address failed.";
		private string _MsgAlreadyConnected = "Address already connected ... .";
		#endregion


		#region CONSTRUCTION
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Address()
		{
			//This constructor is not used in a 'production' context.
			InitializeComponent();
			Person = new PERSON_SELECT.DefaultPerson().Execute;
			InitialiseForm();
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Address( PERSON_ROW person_row )
		{
			InitializeComponent();
			Person = person_row;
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
		private MESSENGER Messenger
		{
			get { return _Messenger; }
		}
		//___________________________________________________________________________________________________________________________________________
		private LBX_ADDRESS LbxAddress
		{
			get { return _LbxAddress; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string FormHeader
		{
			set { this.Text = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string Message
		{
			set { Messenger.Message = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private string AddressCount
		{
			set { this.tbx_AddressCount.Text = value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private void FindAddress()
		{
			FIND_ADDRESS dlg_find_address = new FIND_ADDRESS();

			dlg_find_address.ShowDialog();
			if ( dlg_find_address.DialogResult == DialogResult.OK )
				LbxAddress.AddressRow = dlg_find_address.SelectedAddress;
		}
		//___________________________________________________________________________________________________________________________________________
		private void ConnectAddress()
		{
			if ( new XADDRESS_COUNT( PkPerson, LbxAddress.FkAddress ).Execute )
			{
				Message = _MsgAlreadyConnected;
				return;
			}

			if ( new XADDRESS_INSERT( PkPerson, LbxAddress.FkAddress ).Execute )
				Message = _MsgConnectionSuccess;
			else
				Message = _MsgConnectionFailed;
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisconnectAddress()
		{
		}
		#endregion


		#region DISPLAY PERSON

		//___________________________________________________________________________________________________________________________________________________
		private void DisplayPerson()
		{
			tbx_PkPerson.Text = PkPersonAsText;
			tbx_PersonName.Text = Person.NaturalName.AsIs;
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
			ConnectAddress();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void mnu_DisconnectPersonXAddress_Click( object sender, EventArgs e )
		{
			DisconnectAddress();
		}
		#endregion


		#region INITIALISATION
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseForm()
		{
			FormHeader = _FormHeaderText;
			_Messenger = new MESSENGER( this.tbx_Messages );
			_LbxAddress = new LBX_ADDRESS( lbx_Address, PkPerson );
			_TbxAddress = new TBX_ADDRESS( tbx_Address_1, LbxAddress.AddressRow.PkAddress.Value );
			AddressCount = LbxAddress.RowCountAsString;
			DisplayPerson();
			_TbxAddress.DisplayPersonAddressRows( PkPerson );
		}
		#endregion
	}
}
