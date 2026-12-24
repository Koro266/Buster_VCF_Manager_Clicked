//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using PERSON_ROW		= CONTACTS.LOCAL.PRIMARY.PERSON.Row;
using PERSON_SELECT		= CONTACTS.LOCAL.PRIMARY.PERSON.Database.Select;

using CONST				= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Constants;
using ORDINAL			= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Constants.OrdinalByName;
using FIELD				= CONTACTS.LOCAL.SECONDARY.PERSON.XTAG.Column;

using TAG_ROW			= CONTACTS.LOCAL.TERTIARY.TAG.Row;
using TAG_SELECT		= CONTACTS.LOCAL.TERTIARY.TAG.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XTAG
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Row : BASE_ROW
	{
		//_______________________________________________________________________________________________________________________________________
		public Row() : base( CONST.ColumnCount )
		{
		}
		//_________________________________________________________(_CASTING TYPE_)______________________________________________________________
		public FIELD.PK_Person_X_Tag PkPerson_X_Tag	{ get { return ( FIELD.PK_Person_X_Tag )	base.GetField( ORDINAL.PkPerson_X_Tag ); } }
		public FIELD.FK_Person FkPerson				{ get { return ( FIELD.FK_Person )			base.GetField( ORDINAL.FkPerson ); } }
		public FIELD.FK_Tag FkTag					{ get { return ( FIELD.FK_Tag )				base.GetField( ORDINAL.FkTag ); } }
		public FIELD.ST_ExpandedTag ExpandedTag		{ get { return ( FIELD.ST_ExpandedTag )		base.GetField( ORDINAL.ExpandedTag ); } }
		public FIELD.ST_Note Note					{ get { return ( FIELD.ST_Note )			base.GetField( ORDINAL.Note ); } }
		public FIELD.IS_Selected Selected			{ get { return ( FIELD.IS_Selected )		base.GetField( ORDINAL.Selected ); } }

		//_______________________________________________________________________________________________________________________________________
		public PERSON_ROW AttachedPerson
		{
			get { return new PERSON_SELECT.ByPkPerson( FkPerson.Value ).Execute; }
		}
		//_______________________________________________________________________________________________________________________________________
		public TAG_ROW AttachedTag
		{
			get { return new TAG_SELECT.ByPkTag( FkTag.Value ).Execute; }
		}
	}
}
