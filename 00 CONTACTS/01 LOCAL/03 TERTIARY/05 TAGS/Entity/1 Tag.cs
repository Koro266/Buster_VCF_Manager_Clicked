//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using CONTACT.GLOBAL.TYPE;
//LOCAL Tag
using LOCAL_ENTITY = CONTACT.LOCAL.TDF.TAG.ENTITY.Tag;
using LOCAL_SELECT = CONTACT.LOCAL.TDF.TAG.SQL.Select;
using LOCAL_FACETS = CONTACT.LOCAL.TDF.TAG.CONST.Factors;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACT.LOCAL.TDF.TAG.ENTITY
{
	//___________________________________________________________________________________________________________________________________________
	public class Tag : Entity
	{
		#region Declarations
		private PK_Tag pk_Tag;
		private ST_TagText st_TagText;
		private IS_Selected is_Selected;
		private IS_Deletable is_Deletable;
		private IS_DataIssue is_DataIssue;
		private IS_DefaultRow is_DefaultRow;
		private IS_NewRow is_NewRow;
		private IS_NullRow is_NullRow;
		#endregion

		#region Constructors
		//_______________________________________________________________________________________________________________________________________
		public Tag
		(
			PK_Tag pk_tag,
			ST_TagText st_tagtext,
			IS_Selected is_selected,
			IS_Deletable is_deletable,
			IS_DataIssue is_dataissue,
			IS_DefaultRow is_defaultrow,
			IS_NewRow is_newrow,
			IS_NullRow is_nullrow
		)
		{
			pk_Tag = pk_tag;
			st_TagText = st_tagtext;
			is_Selected = is_selected;
			is_Deletable = is_deletable;
			is_DataIssue = is_dataissue;
			is_DefaultRow = is_defaultrow;
			is_NewRow = is_newrow;
			is_NullRow = is_nullrow;

			base.SetRowType( is_defaultrow, is_newrow, is_nullrow );
		}
		#endregion

		//_______________________________________________________________________________________________________________________________________
		public override string ToString() { return st_TagText.Value; }

		//_______________________________________________________________________________________________________________________________________
		public PK_Tag PkTag { get => pk_Tag; }
		public ST_TagText StTagText { get => st_TagText; }
		public IS_Selected IsSelected { get => is_Selected; }
		public IS_Deletable IsDeletable { get => is_Deletable; }
		public IS_DataIssue IsDataIssue { get => is_DataIssue; }
		public IS_DefaultRow IsDefaultRow { get => is_DefaultRow; }
		public IS_NewRow IsNewRow { get => is_NewRow; }
		public IS_NullRow IsNullRow { get => is_NullRow; }


		#region Field Definitions
		//___________________________________________________________________________________________________________________________________________
		public class PK_Tag : PK
		{
			public PK_Tag( int value ) : base( value, LOCAL_FACETS.PkTag )
			{
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public class ST_TagText : ST
		{
			public ST_TagText( string value ) : base( value, LOCAL_FACETS.StTagText )
			{
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public class IS_Selected : IS
		{
			public IS_Selected( bool value ) : base( value, LOCAL_FACETS.IsSelected )
			{
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public class IS_Deletable : IS
		{
			public IS_Deletable( bool value ) : base( value, LOCAL_FACETS.IsDeletable )
			{
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public class IS_DataIssue : IS
		{
			public IS_DataIssue( bool value ) : base( value, LOCAL_FACETS.IsDataIssue )
			{
			}
		}
		//_______________________________________________________________________________________________________________________________________
		public class IS_DefaultRow : IS
		{
			public IS_DefaultRow( bool value ) : base( value ) { }
		}
		//_______________________________________________________________________________________________________________________________________
		public class IS_NewRow : IS
		{
			public IS_NewRow( bool value ) : base( value ) { }
		}
		//_______________________________________________________________________________________________________________________________________
		public class IS_NullRow : IS
		{
			public IS_NullRow( bool value ) : base( value ) { }
			public override bool IsNotNull => this.Value == false;
		}
		#endregion
	}
}
