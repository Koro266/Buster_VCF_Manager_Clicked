//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW		= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL 
using PK_ADDRESS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col0_PkAddress;
using STREET		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col1_Street;
using CITY			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col2_City;
using METRO			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col3_Metro;
using POSTAL		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col4_Postal;
using EXTENSIONS	= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col5_Extensions;
using PK_NATION		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col6_PkCountry;
using NATIONS		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col7_Country;
using ISOCODES		= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col8_IsoCodes;
using NOTES			= CONTACTS.INTERFACE.CONTROLS.ADDRESS.COLUMNS.Col9_Notes;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.ADDRESS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Row : BASE_ROW
	{
		private PK_ADDRESS _PkAddress;
		private STREET _Street;
		private CITY _City;
		private METRO _Metro;
		private POSTAL _Postal;
		private EXTENSIONS _Extensions;
		private PK_NATION _PkNation;
		private NATIONS _Country;
		private ISOCODES _IsoCodes;
		private NOTES _Notes;


		//___________________________________________________________________________________________________________________________________________
		private void ConstructColumns()
		{
			_PkAddress	= new PK_ADDRESS( this );
			_Street		= new STREET( this );
			_City		= new CITY( this );
			_Metro		= new METRO( this );
			_Postal		= new POSTAL( this );
			_Extensions	= new EXTENSIONS( this );
			_PkNation	= new PK_NATION( this );
			_Country	= new NATIONS( this );
			_IsoCodes	= new ISOCODES( this );
			_Notes		= new NOTES( this );
		}
		//___________________________________________________________________________________________________________________________________________
		public string LinearText
		{
			get
			{
				this.ConstructColumns();

				string s =
					$"{_Street.Text} " +
					$"{_City.Text} " +
					$"{_Metro.Text} " +
					$"{_Postal.Text} " +
					$"{_Extensions.Text} " +
					$"{_Country.Text}";
				//+
				//	$"(PK Address = {_PkAddress.Text} " +
				//	$"PK Nation = {_PkNation.Text})";

				return s;
			}
		}
	}
}
