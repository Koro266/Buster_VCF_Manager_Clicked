//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using SCOPE				= CONTACTS.GLOBAL.VALUES.CONSTANT.Scope;
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using INT_32			= CONTACTS.GLOBAL.DATABASE.COLUMN.Integer_32;

//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using BASE_ADDRESS		= CONTACTS.LOCAL.TERTIARY.ADDRESS.REALISER.BaseAddress;
using ADDRESS_SELECT	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select;
//
using STREET			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index01_Street;
using CITY				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index02_City;
using METRO				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index03_Metro;
using POSTAL			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index04_Postal;
using EXTENSIONS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index05_Extensions;
using COUNTRY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index06_Country;
using PK_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index07_PkAddress;
using PK_NATION			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX.Index08_PkNation;
//LOCAL:PERSON_X_ADDRESS
using XADDRESS			= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS;
using XADDRESS_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
using XADDRESS_COUNT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Count.IsConnected;
using XADDRESS_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.VERTICAL.LISTBOX
{
	//___________________________________________________________________________________________________________________________________________
	public class ListBoxAddress : BASE_ADDRESS
	{
		private ListBox _ListBoxAddress;
		private int _FkPerson;
		private int _FkAddress;

		private SCOPE _Scope = SCOPE.Zero;
		private Dictionary<int, BASE_ROW> _BaseRows;
		private XADDRESS_ROW _XAddressRow;
		private ADDRESS_ROW _AddressRow;

		private STREET		_Street;
		private CITY		_City;
		private METRO		_Metro;
		private POSTAL		_Postal;
		private EXTENSIONS	_Extensions;
		private COUNTRY		_Country;
		private PK_ADDRESS	_PkAddress;
		private PK_NATION	_PkNation;

		//___________________________________________________________________________________________________________________________________________
		public ListBoxAddress( ListBox list_box, int fk_person ) : base()
		{
			LbxAddress = list_box;
			FkPerson = fk_person;
			BaseRows = RetrieveBaseRows;
			Scope = DetermineScope;
			AddressRow = RetrieveAddressRow;
			InitialiseAddressComponents();
			InsertLineValues();
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/sets ListBox control.
		/// </summary>
		private ListBox LbxAddress
		{
			get { return _ListBoxAddress; }
			set { _ListBoxAddress = value; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets FK_Person which determines the x_address row(s) that the control handles.
		/// </summary>
		public int FkPerson
		{
			get { return _FkPerson; }
			private set { _FkPerson = value; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets FK_Address which isolates the address row that the control handles.
		/// </summary>
		public int FkAddress
		{
			get { return _FkAddress; }
			private set { _FkAddress = value; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets the base rows row count , returns it as a string.
		/// </summary>
		public string RowCountAsString
		{
			get { return new INT_32(BaseRows.Count).AsString; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets the extent of person_x_address connections.
		/// </summary>
		private SCOPE Scope
		{
			get { return _Scope; }
			set { _Scope = value; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets the person_x_address rows attached to a person.
		/// </summary>
		private Dictionary<int, BASE_ROW> BaseRows
		{
			get { return _BaseRows; }
			set { _BaseRows = value; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets the specific person_x_address row that the control is presenting.
		/// </summary>
		private XADDRESS_ROW XAddressRow
		{
			get { return _XAddressRow; }
			set { _XAddressRow = value; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets the Address row defined by the x_address_row.
		/// </summary>
		public ADDRESS_ROW AddressRow
		{
			get { return _AddressRow; }
			set 
			{
				_AddressRow = value;
				InitialiseAddressComponents();
				InsertLineValues();
			}
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Retrieves 0, 1, or more P_X_A rows attached to a person from the DB.
		/// </summary>
		private Dictionary<int, BASE_ROW> RetrieveBaseRows
		{
			get { return new XADDRESS_SELECT.ByPkPerson( FkPerson ).Execute; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Defines the 'breadth' of the job that the control has to deal with.
		/// </summary>
		private SCOPE DetermineScope
		{
			get
			{
				switch ( _BaseRows.Count )
				{
					case 0:
						//There are no addresses attached to the person.
						return SCOPE.Zero;

					case 1:
						//There is exactly 1 address attached to the person, retrieve and recast that row.
						XAddressRow = ( XADDRESS_ROW )_BaseRows.Values.First();
						return SCOPE.One;

					case > 1:
						//There are 2+ addresses attached to the person, retrieve and recast the first row. 
						XAddressRow = ( XADDRESS_ROW )_BaseRows.Values.First();
						return SCOPE.Many;
				}

				return SCOPE.Zero;
			}
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Scope defines the 'breadth' of the job that the control has to deal with.
		/// </summary>
		private ADDRESS_ROW RetrieveAddressRow
		{
			get
			{
				if ( _Scope == SCOPE.Zero )
					return new ADDRESS_SELECT.DefaultAddress().Execute;
				else
					return new ADDRESS_SELECT.ByPkAddress( _XAddressRow.FkAddress.Value ).Execute;
			}
		}
		//___________________________________________________________________________________________________________________________________________
		private void InitialiseAddressComponents()
		{
			_Street		= new STREET( AddressRow );
			_City		= new CITY( AddressRow );
			_Metro		= new METRO( AddressRow );
			_Postal		= new POSTAL( AddressRow );
			_Extensions	= new EXTENSIONS( AddressRow );
			_Country	= new COUNTRY( AddressRow );
			_PkAddress	= new PK_ADDRESS( AddressRow );
			_PkNation	= new PK_NATION( AddressRow );
		}
		//___________________________________________________________________________________________________________________________________________
		private void InsertLineValues()
		{
			LbxAddress.Items.Clear();
			_Street.InsertLineValue( LbxAddress );
			_City.InsertLineValue( LbxAddress );
			_Metro.InsertLineValue( LbxAddress );
			_Postal.InsertLineValue( LbxAddress );
			_Extensions.InsertLineValue( LbxAddress );
			_Country.InsertLineValue( LbxAddress );
			_PkAddress.InsertLineValue( LbxAddress );
			_PkNation.InsertLineValue( LbxAddress );
		}
	}
}
