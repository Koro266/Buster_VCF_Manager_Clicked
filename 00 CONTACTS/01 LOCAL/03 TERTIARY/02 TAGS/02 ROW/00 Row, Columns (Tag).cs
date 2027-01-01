//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using BASE_ROW	= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow;
//LOCAL
using CONST		= CONTACTS.LOCAL.TERTIARY.TAG.Constants;
using ORDINAL	= CONTACTS.LOCAL.TERTIARY.TAG.Constants.OrdinalByName;
using FIELD		= CONTACTS.LOCAL.TERTIARY.TAG.Column;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.TERTIARY.TAG
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Row : BASE_ROW
	{
		#region CONSTANTS
		private const int RootPk = 1;
		private const string zeros = "000";
		private const string prefix = "NodeKey_";
		#endregion


		//_______________________________________________________________________________________________________________________________________
		public Row() : base( CONST.ColumnCount )
		{ }

		//_____________________________________________________________(_CASTING_)_______________________________________________________________
		public FIELD.PK_Tag				PkTag			{ get { return ( FIELD.PK_Tag )				base.GetField( ORDINAL.PkTag ); } }
		public FIELD.FK_ParentTag		FkParentTag		{ get { return ( FIELD.FK_ParentTag )		base.GetField( ORDINAL.FkParentTag ); } }
		public FIELD.ST_TagText			TagText			{ get { return ( FIELD.ST_TagText )			base.GetField( ORDINAL.TagText ); } }
		public FIELD.ST_Notes			Notes			{ get { return ( FIELD.ST_Notes )			base.GetField( ORDINAL.Notes ); } }
		public FIELD.IS_Selected		IsSelected		{ get { return ( FIELD.IS_Selected )		base.GetField( ORDINAL.Selected ); } }
		public FIELD.IS_RootTag			IsRootTag		{ get { return ( FIELD.IS_RootTag )			base.GetField( ORDINAL.RootTag ); } }
		public FIELD.IS_RootChild		IsRootChild		{ get { return ( FIELD.IS_RootChild )		base.GetField( ORDINAL.RootChild ); } }
		public FIELD.IS_DirectAccess	IsDirectAccess	{ get { return ( FIELD.IS_DirectAccess )	base.GetField( ORDINAL.DirectAccess ); } }
		//_______________________________________________________________________________________________________________________________________
		public string NodeName
		{
			get
			{
				string prefixed = zeros + PkTag.AsString;
				return prefix + prefixed[^3..]; ;
			}
		}
		//_______________________________________________________________________________________________________________________________________
		public string PkAttached
		{
			get { return TagText + ": " + PkTag.AsString; }
		}
	}
}
