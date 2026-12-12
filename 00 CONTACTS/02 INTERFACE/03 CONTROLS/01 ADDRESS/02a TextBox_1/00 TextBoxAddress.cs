//___________________________________________________________________________________________________________________________________________________
using System.Text.RegularExpressions;
//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using TBX_CONTROL		= CONTACTS.INTERFACE.CONTROLS.TextBoxControl;
using STREET			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col1_Street;
using CITY				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col2_City;
using METRO				= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col3_Metro;
using POSTAL			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col4_Postal;
using EXTENSIONS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col5_Extensions;
using COUNTRY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col7_Country;
using PK_ADDRESS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col0_PkAddress;
using PK_NATION			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col6_PkCountry;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.ADDRESS.REALISER.TEXTBOX
{
	//___________________________________________________________________________________________________________________________________________
	public partial class TextBoxAddress : TBX_CONTROL
	{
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
		public TextBoxAddress( ADDRESS_ROW address_row, TextBox text_box ) : base( text_box )
		{
			AddressRow = address_row;
			text_box.Multiline = true;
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
				InsertTextValues();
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
		private void InsertTextValues()
		{
			base.PutText( _Street.Text );
			base.PutText( _City.Text );
			base.PutText( _Metro.Text );
			base.PutText( _Postal.Text );
			base.PutText( _Extensions.Text );
			base.PutText( _Country.Text );
			base.PutText( _PkAddress.Text );
			base.PutText( _PkNation.Text );
		}
	}
}
	