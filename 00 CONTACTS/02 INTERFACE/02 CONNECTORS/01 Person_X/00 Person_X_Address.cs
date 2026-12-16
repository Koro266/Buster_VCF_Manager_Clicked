//___________________________________________________________________________________________________________________________________________________
using MESSENGER			= CONTACTS.GLOBAL.TOOLS.Messenger;
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL:PERSON
using PERSON_ROW		= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT		= CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:PERSON_X_ADDRESS
using XADDRESS_COUNT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Count.IsConnected;
using XADDRESS_INSERT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Insert.Persons_X_Address;
using XADDRESS_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Select;
using XADDRESS_DELETE	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Delete.ByPkValue;
//LOCAL:ADDRESS
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using ADDRESS_SELECT	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select;
//INTERFACE
using FIND_ADDRESS		= CONTACTS.INTERFACE.DIALOGS.DlgFindAddress;
using LVW_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTVIEW.ConsolidatedAddress;


//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Address : Form
	{
		#region DECLARATIONS
		private static MESSENGER _Messenger;

		private PERSON_ROW _PersonRow;
		private LVW_ADDRESS _LvwAddress;
		private ADDRESS_ROW _ActiveAddress;

		private string _FormHeaderText			= "Person_X_Address Connector";
		private string _MsgAlreadyConnected		= "Address already connected ... .";
		private string _MsgConnectionSuccess	= "Connect Person to Address successful.";
		private string _MsgConnectionFailure	= "Connect Person to Address failed.";
		private string _MsgDeleteSuccess		= "Disconnect Person_X_Address successful.";
		private string _MsgDeleteFailure		= "Disconnect Person_X_Address failed.";
		#endregion


		#region CONSTRUCTION
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Address()
		{
			//This constructor is not used in a 'production' context.
			InitializeComponent();
			InitialiseForm();
			Person = new PERSON_SELECT.DefaultPerson().Execute;
			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Address( PERSON_ROW person_row )
		{
			InitializeComponent();
			InitialiseForm();
			Person = person_row;
			ReLoad();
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
		private ADDRESS_ROW ActiveAddress
		{
			get { return _ActiveAddress; }
			set
			{
				_ActiveAddress = value;
				tbx_ActiveAddress.Text = _ActiveAddress.LinearText;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkPerson
		{
			get { return Person.PkPerson.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkAddress
		{
			get { return _ActiveAddress.PkAddress.Value; }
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
		private LVW_ADDRESS LvwAddress
		{
			get { return _LvwAddress; }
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
		private void FindAddress()
		{
			FIND_ADDRESS dlg_find_address = new FIND_ADDRESS();

			dlg_find_address.ShowDialog();
			if ( dlg_find_address.DialogResult == DialogResult.OK )
				ActiveAddress = dlg_find_address.SelectedAddress;
		}
		//___________________________________________________________________________________________________________________________________________
		private void ConnectAddress()
		{
			if ( new XADDRESS_COUNT( PkPerson, PkAddress ).Execute )
			{
				Message = _MsgAlreadyConnected;
				return;
			}

			if ( new XADDRESS_INSERT( PkPerson, PkAddress ).Execute )
				Message = _MsgConnectionSuccess;
			else
				Message = _MsgConnectionFailure;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisconnectAddress()
		{
			XADDRESS_DELETE xaddress_delete = new XADDRESS_DELETE( PkPerson, PkAddress );
			if ( xaddress_delete.Execute )
				Message = _MsgDeleteSuccess;
			else
				Message = _MsgDeleteFailure;

			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void SelectedAddressChanged()
		{
			if ( lvw_AttachedAddresses.SelectedItems.Count == 0 )
				return;

			_ActiveAddress = ( ADDRESS_ROW )lvw_AttachedAddresses.SelectedItems[0].Tag;
			tbx_ActiveAddress.Text = _ActiveAddress.LinearText;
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
		//___________________________________________________________________________________________________________________________________________
		private void lvw_AttachedAddresses_SelectedIndexChanged( object sender, EventArgs e )
		{
			SelectedAddressChanged();
		}
		#endregion


		#region INITIALISATION
		//___________________________________________________________________________________________________________________________________________
		private void ReLoad()
		{
			Dictionary<int, BASE_ROW> person_x_address_rows = new XADDRESS_SELECT.ByPkPerson( PkPerson ).Execute;
			LvwAddress.DisplayAddresses( person_x_address_rows );

			_ActiveAddress = new ADDRESS_SELECT.DefaultAddress().Execute;
			tbx_ActiveAddress.Clear();
		}
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseForm()
		{
			FormHeader = _FormHeaderText;
			_Messenger = new MESSENGER( this.tbx_Messages );
			_LvwAddress = new LVW_ADDRESS( lvw_AttachedAddresses );
		}
		#endregion
	}
}
