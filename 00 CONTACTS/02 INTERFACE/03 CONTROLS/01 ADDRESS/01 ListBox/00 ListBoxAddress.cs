//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using SCOPE				= CONTACTS.GLOBAL.VALUES.CONSTANT.Scope;
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
using INT_32			= CONTACTS.GLOBAL.DATABASE.COLUMN.Integer_32;
//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
//INTERFACE
using LBX_CONTROL		= CONTACTS.INTERFACE.CONTROLS.ListBoxControl;
using STREET			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col1_Street;
using CITY				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col2_City;
using METRO				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col3_Metro;
using POSTAL			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col4_Postal;
using EXTENSIONS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col5_Extensions;
using COUNTRY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col7_Country;
using PK_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col0_PkAddress;
using PK_NATION			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col6_PkCountry;
//PERSON_X_ADDRESS
using XADDRESS_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTBOX
{
	//___________________________________________________________________________________________________________________________________________
	public partial class ListBoxAddress : LBX_CONTROL
	{
//		LBX_CONTROL _LbxControl;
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
		public ListBoxAddress( ListBox list_box, int fk_person ) : base( list_box )
		{
			FkPerson = fk_person;
			BaseRows = RetrieveBaseRows;
			Scope = DetermineScope;
			AddressRow = RetrieveAddressRow;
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
			get { return AddressRow.PkAddress.Value; }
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
			base.AddItem( _Street.Text );
			base.AddItem( _City.Text );
			base.AddItem( _Metro.Text );
			base.AddItem( _Postal.Text );
			base.AddItem( _Extensions.Text );
			base.AddItem( _Country.Text );
			base.AddItem( _PkAddress.Text );
			base.AddItem( _PkNation.Text );
		}
	}
}
