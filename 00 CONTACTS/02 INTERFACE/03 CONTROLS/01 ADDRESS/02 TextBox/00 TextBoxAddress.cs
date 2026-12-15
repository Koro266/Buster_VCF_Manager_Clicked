//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using XADDRESS_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
//INTERFACE
using TBX_CONTROL		= CONTACTS.INTERFACE.CONTROLS.TextBoxControl;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.TEXTBOX
{
	//___________________________________________________________________________________________________________________________________________
	public partial class TextBoxAddress : TBX_CONTROL
	{
		private XADDRESS_ROW _XAddressRow;
		private ADDRESS_ROW _AddressRow;

		//___________________________________________________________________________________________________________________________________________
		public TextBoxAddress( TextBox text_box, int fk_address ) : base( text_box )
		{
			AddressRow = GetAddressRow( fk_address );
		}
		//___________________________________________________________________________________________________________________________________
		public void DisplayAddressRow()
		{
			base.GetControl.Multiline = false;
			base.PutLine( AddressRow.LinearText );
		}
		//___________________________________________________________________________________________________________________________________
		public void DisplayPersonAddressRows(int pk_person)
		{
			base.GetControl.Multiline = true;

			Dictionary<int, BASE_ROW> rows = GetPersonAddressRows( pk_person );
			foreach ( KeyValuePair<int, BASE_ROW> kvp in rows )
			{
				//This converts them to Address rows & display them.
				XADDRESS_ROW xaddress_row = ( XADDRESS_ROW )kvp.Value;
				AddressRow = GetAddressRow( xaddress_row.FkAddress.Value );
				base.PutLine( AddressRow.LinearText );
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
	}
}
	