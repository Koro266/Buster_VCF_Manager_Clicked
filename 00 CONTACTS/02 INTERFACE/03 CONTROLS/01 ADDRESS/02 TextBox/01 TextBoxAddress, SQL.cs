//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using ADDRESS_SELECT	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select;
using XADDRESS_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
using XADDRESS_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.TEXTBOX
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class TextBoxAddress
	{
		//___________________________________________________________________________________________________________________________________
		private ADDRESS_ROW GetAddressRow( int fk_address )
		{
			return new ADDRESS_SELECT.ByPkAddress( fk_address ).Execute;
		}
		//___________________________________________________________________________________________________________________________________
		private Dictionary<int, BASE_ROW> GetPersonAddressRows( int fk_person )
		{
			return new XADDRESS_SELECT.ByPkPerson( fk_person ).Execute;
		}
	}
}
