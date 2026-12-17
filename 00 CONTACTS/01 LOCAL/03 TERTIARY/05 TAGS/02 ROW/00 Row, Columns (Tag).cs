//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW	= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using CONST		= CONTACTS.LOCAL.TERTIARY.TAGS.Constants;
using ORDINAL	= CONTACTS.LOCAL.TERTIARY.TAGS.Constants.OrdinalByName;
using FIELD		= CONTACTS.LOCAL.TERTIARY.TAGS.Column;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.TAGS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Row : BASE_ROW
	{
		//_______________________________________________________________________________________________________________________________________
		public Row() : base( CONST.ColumnCount )
		{ }

		//_____________________________________________________________(_CASTING_)_______________________________________________________________
		public FIELD.PK_Tag				PkTag			{ get { return ( FIELD.PK_Tag )				base.GetField( ORDINAL.PkTag ); } }
		public FIELD.FK_ParentTag		FkParentTag		{ get { return ( FIELD.FK_ParentTag )		base.GetField( ORDINAL.FkParentTag ); } }
		public FIELD.ST_TagText			TagText			{ get { return ( FIELD.ST_TagText )			base.GetField( ORDINAL.TagText ); } }
		public FIELD.ST_Notes			Notes			{ get { return ( FIELD.ST_Notes )			base.GetField( ORDINAL.Notes ); } }
		public FIELD.IS_Selected		Selected		{ get { return ( FIELD.IS_Selected )		base.GetField( ORDINAL.Selected ); } }
		public FIELD.IS_DirectAccess	DirectAccess	{ get { return ( FIELD.IS_DirectAccess )	base.GetField( ORDINAL.DirectAccess ); } }
		public FIELD.IS_RootTag			RootTag			{ get { return ( FIELD.IS_RootTag )			base.GetField( ORDINAL.RootTag ); } }
		public FIELD.IS_RootChild		RootChild		{ get { return ( FIELD.IS_RootChild )		base.GetField( ORDINAL.RootChild ); } }
	}
}
