//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using XADDRESS_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
//INTERFACE
using TBX_CONTROL		= CONTACTS.INTERFACE.CONTROLS.TextBoxControl;
using PK_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col0_PkAddress;
using STREET			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col1_Street;
using CITY				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col2_City;
using COUNTRY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col7_Country;
using EXTENSIONS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col5_Extensions;
using METRO				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col3_Metro;
using PK_NATION			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col6_PkCountry;
using POSTAL			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col4_Postal;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.TEXTBOX
{
	//___________________________________________________________________________________________________________________________________________
	public partial class TextBoxAddress : TBX_CONTROL
	{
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
		public TextBoxAddress( TextBox text_box, int fk_address ) : base( text_box )
		{
			AddressRow = GetAddressRow( fk_address );
		}
		//___________________________________________________________________________________________________________________________________
		public void DisplayAddressRow()
		{
			base.GetControl.Multiline = false;
			InitialiseAddressComponents();
			InsertLinearText();
		}
		//___________________________________________________________________________________________________________________________________
		public void DisplayPersonAddressRows(int pk_person)
		{
			base.GetControl.Multiline = true;

			//This assembles a collection of Person_X_Address row
			Dictionary<int, BASE_ROW> rows = GetPersonAddressRows( pk_person );
			foreach ( KeyValuePair<int, BASE_ROW> kvp in rows )
			{
				//This converts them to Address rows & display them.
				XADDRESS_ROW xaddress_row = ( XADDRESS_ROW )kvp.Value;
				AddressRow = GetAddressRow( xaddress_row.FkAddress.Value );
				InitialiseAddressComponents();
				InsertLinearText();
			}
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets the Address row defined by the x_address_row.
		/// </summary>
		private ADDRESS_ROW AddressRow
		{
			get { return _AddressRow; }
			set { _AddressRow = value; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Gets/Sets the Address row defined by the x_address_row.
		/// </summary>
		private XADDRESS_ROW XAddressRow
		{
			get { return _XAddressRow; }
			set { _XAddressRow = value; }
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
		private void InsertLinearText()
		{
			string s =
				$"{_Street.Text} " +
				$"{_City.Text} " +
				$"{_Metro.Text} " +
				$"{_Postal.Text} " +
				$"{_Extensions.Text} " +
				$"{_Country.Text}   " +
				$"(PK Address = {_PkAddress.Text} " +
				$"PK Nation = {_PkNation.Text})";

			base.PutLine( s );
		}
	}
}
	