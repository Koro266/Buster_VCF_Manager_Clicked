//___________________________________________________________________________________________________________________________________________________
using MESSENGER			= CONTACTS.GLOBAL.TOOLS.Messenger;
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL:PERSON
using PERSON_ROW		= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT		= CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;
//LOCAL:PERSON_X_ADDRESS
using XDEVICE_COUNT = CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Database;//.Count.IsConnected;
using XDEVICE_INSERT	= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Database.Insert.Persons_X_Device;
using XDEVICE_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Database.Select;
using XDEVICE_DELETE	= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Database;//.Delete.ByPkValue;
//LOCAL:ADDRESS
using DEVICE_ROW		= CONTACTS.LOCAL.TERTIARY.DEVICE.Row;
//INTERFACE
using FIND_DEVICE		= CONTACTS.INTERFACE.DIALOGS.DlgFindDevice;
//using LVW_DEVICE		= CONTACTS.INTERFACE.CONTROLS.DEVICE..LISTVIEW.;//.ConsolidatedDevice;


//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONNECTORS
{
	//___________________________________________________________________________________________________________________________________________________
	public partial class Person_X_Device : Form
	{
		#region DECLARATIONS
		private static MESSENGER _Messenger;

		private PERSON_ROW _PersonRow;
		//private LVW_DEVICE _LvwDevice;
		private DEVICE_ROW _ActiveDevice;

		private string _FormHeaderText			= "Person_X_Device Connector";
		private string _MsgAlreadyConnected		= "Device already connected ... .";
		private string _MsgConnectionSuccess	= "Connect Person to Device successful.";
		private string _MsgConnectionFailure	= "Connect Person to Device failed.";
		private string _MsgDeleteSuccess		= "Disconnect Person_X_Device successful.";
		private string _MsgDeleteFailure		= "Disconnect Person_X_Device failed.";
		#endregion


		#region CONSTRUCTION
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Device()
		{
			//This constructor is not used in a 'production' context.
			InitializeComponent();
			InitialiseForm();
			Person = new PERSON_SELECT.DefaultPerson().Execute;
			ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________________
		public Person_X_Device( PERSON_ROW person_row )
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
		private int PkPerson
		{
			get { return Person.PkPerson.Value; }
		}
		//___________________________________________________________________________________________________________________________________________
		private int PkDevice
		{
			get { return _ActiveDevice.PkDevice.Value; }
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
		//private LVW_DEVICE LvwDevice
		//{
		//	get { return _LvwDevice; }
		//}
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
		private void FindDevice()
		{
			FIND_DEVICE dlg_find_address = new FIND_DEVICE();

			dlg_find_address.ShowDialog();
			if ( dlg_find_address.DialogResult == DialogResult.OK )
			{
				_ActiveDevice = dlg_find_address.SelectedDevice;
				tbx_ActiveDevice.Text = _ActiveDevice.DialNumber.AsIs;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void ConnectDevice()
		{
			//if ( new XDEVICE_COUNT( PkPerson, PkDevice ).Execute )
			//{
			//	Message = _MsgAlreadyConnected;
			//	return;
			//}

			//if ( new XDEVICE_INSERT( PkPerson, PkDevice ).Execute )
			//	Message = _MsgConnectionSuccess;
			//else
			//	Message = _MsgConnectionFailure;

			//ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void DisconnectDevice()
		{
			//XDEVICE_DELETE xaddress_delete = new XDEVICE_DELETE( PkPerson, PkDevice );
			//if ( xaddress_delete.Execute )
			//	Message = _MsgDeleteSuccess;
			//else
			//	Message = _MsgDeleteFailure;

			//ReLoad();
		}
		//___________________________________________________________________________________________________________________________________________
		private void SelectedDeviceChanged()
		{
			//if ( lvw_AttachedDevices.SelectedItems.Count == 0 )
			//	return;

			//_ActiveDevice = ( DEVICE_ROW )lvw_AttachedDevices.SelectedItems[0].Tag;
			//tbx_ActiveDevice.Text = _ActiveDevice.LinearText;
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
		private void mnu_FindDevice_Click( object sender, EventArgs e )
		{
			FindDevice();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void mnu_ConnectPersonXDevice_Click( object sender, EventArgs e )
		{
			ConnectDevice();
		}
		//___________________________________________________________________________________________________________________________________________________
		private void mnu_DisconnectPersonXDevice_Click( object sender, EventArgs e )
		{
			DisconnectDevice();
		}
		//___________________________________________________________________________________________________________________________________________
		private void lvw_AttachedDevices_SelectedIndexChanged( object sender, EventArgs e )
		{
			SelectedDeviceChanged();
		}
		#endregion


		#region INITIALISATION
		//___________________________________________________________________________________________________________________________________________
		private void ReLoad()
		{
			//Dictionary<int, BASE_ROW> person_x_address_rows = new XDEVICE_SELECT.ByPkPerson( PkPerson ).Execute;
			//LvwDevice.DisplayDevices( person_x_address_rows );

			//_ActiveDevice = null;
			//tbx_ActiveDevice.Clear();
		}
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseForm()
		{
			//FormHeader = _FormHeaderText;
			//_Messenger = new MESSENGER( this.tbx_Messages );
			//_LvwDevice = new LVW_DEVICE( lvw_AttachedDevices );
		}
		#endregion
	}
}
