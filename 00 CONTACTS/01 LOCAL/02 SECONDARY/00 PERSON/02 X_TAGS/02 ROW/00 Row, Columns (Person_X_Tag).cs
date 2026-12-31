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
		#region CONSTANTS
		private const string zeros = "000";
		private const string prefix = "NodeKey_";
		#endregion

		//_______________________________________________________________________________________________________________________________________
		public Row() : base( CONST.ColumnCount )
		{
		}
		//_________________________________________________________(_CASTING TYPE_)______________________________________________________________
		public FIELD.PK_Person_X_Tag PkPerson_X_Tag	{ get { return ( FIELD.PK_Person_X_Tag )	base.GetField( ORDINAL.PkPerson_X_Tag );	} }
		public FIELD.FK_Person FkPerson				{ get { return ( FIELD.FK_Person )			base.GetField( ORDINAL.FkPerson );			} }
		public FIELD.FK_Tag FkTag					{ get { return ( FIELD.FK_Tag )				base.GetField( ORDINAL.FkTag );				} }
		public FIELD.ST_TagText TagText				{ get { return ( FIELD.ST_TagText )			base.GetField( ORDINAL.TagText );			} }
		public FIELD.ST_TagNote TagNote				{ get { return ( FIELD.ST_TagNote )			base.GetField( ORDINAL.TagNote );			} }
		public FIELD.ST_X_TagNote X_TagNote			{ get { return ( FIELD.ST_X_TagNote )		base.GetField( ORDINAL.X_TagNote );			} }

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
		//_______________________________________________________________________________________________________________________________________
		public string NodeName
		{
			get
			{
				string prefixed = zeros + FkTag.AsString;
				return prefix + prefixed[^3..]; ;
			}
		}
	}
}
