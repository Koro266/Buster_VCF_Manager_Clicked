//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using PERSON_ROW		= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT		= CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;

using CONST				= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Constants;
using ORDINAL			= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Constants.OrdinalByName;
using FIELD				= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Column;

using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using ADDRESS_SELECT	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Row : BASE_ROW
	{
		//_______________________________________________________________________________________________________________________________________
		public Row() : base( CONST.ColumnCount )
		{ }

		//_____________________________________________________________(_CASTING TYPE_)______________________________________________________________
		public FIELD.PK_Person_X_Address PkPerson_X_Address	{ get { return ( FIELD.PK_Person_X_Address )	base.GetField( ORDINAL.PkPerson_X_Address ); } }
		public FIELD.FK_Person FkPerson						{ get { return ( FIELD.FK_Person )				base.GetField( ORDINAL.FkPerson ); } }
		public FIELD.FK_Address FkAddress					{ get { return ( FIELD.FK_Address )				base.GetField( ORDINAL.FkAddress ); } }
		public FIELD.IS_Selected Selected					{ get { return ( FIELD.IS_Selected )			base.GetField( ORDINAL.Selected ); } }

		//_______________________________________________________________________________________________________________________________________
		public PERSON_ROW AttachedPerson
		{
			get { return new PERSON_SELECT.ByPkPerson( FkPerson.Value ).Execute; }
		}
		//_______________________________________________________________________________________________________________________________________
		public ADDRESS_ROW AttachedAddress
		{
			get { return new ADDRESS_SELECT.ByPkAddress( FkAddress.Value ).Execute; }
		}
	}
}
