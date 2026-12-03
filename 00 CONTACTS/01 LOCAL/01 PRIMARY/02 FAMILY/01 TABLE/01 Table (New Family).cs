//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using NULL_DATE		= CONTACTS.GLOBAL.DATABASE.COLUMN.TypeNullPair<System.DateTime>;
using NULL_TEXT		= CONTACTS.GLOBAL.DATABASE.COLUMN.TypeNullPair<string>;
using NULL_BOOL		= CONTACTS.GLOBAL.DATABASE.COLUMN.TypeNullPair<bool>;
//LOCAL
using FAMILY_CONST	= CONTACTS.LOCAL.PRIMARY.FAMILY.Constants;
using FAMILY_ROW	= CONTACTS.LOCAL.PRIMARY.FAMILY.Row;
using FIELD			= CONTACTS.LOCAL.PRIMARY.FAMILY.Column;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.PRIMARY.FAMILY
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class Table
	{
		//___________________________________________________________________________________________________________________________________________
		public FAMILY_ROW NewFamily
		{
			get
			{
				NULL_DATE null_date = new NULL_DATE();
				NULL_TEXT null_text = new NULL_TEXT();
				NULL_BOOL null_bool = new NULL_BOOL();

				FAMILY_ROW new_family = new FAMILY_ROW();

				new_family.Append( new FIELD.PK_Family 					( -1 ) );
				new_family.Append( new FIELD.FK_LeftPerson 				( FAMILY_CONST.PkPerson_NewLeft ) );
				new_family.Append( new FIELD.FK_RightPerson 			( FAMILY_CONST.PkPerson_NoRight ) );
				new_family.Append( new FIELD.ST_FamilyType 				( FAMILY_CONST.NO_R ) );
				new_family.Append( new FIELD.ST_FamilyName 				( null_text ) );
				new_family.Append( new FIELD.ST_SortableName 			( null_text ) );
				new_family.Append( new FIELD.ST_JointName 				( null_text ) );
				new_family.Append( new FIELD.ST_NaturalName 			( null_text ) );
				new_family.Append( new FIELD.ST_PostalName 				( null_text ) );
				new_family.Append( new FIELD.ST_Notes 					( null_text ) );
				new_family.Append( new FIELD.DT_WeddingDate 			( null_date ) );
				new_family.Append( new FIELD.DT_CurrencyDate 			( DateTime.Now ) );

				new_family.Append( new FIELD.IS_Selected 				( false ) );
				new_family.Append( new FIELD.IS_DefaultRow 				( false ) );
				new_family.Append( new FIELD.IS_Export					( true  ) );   //Matches the default value setting.
				new_family.Append( new FIELD.IS_Blocked 				( false ) );
				new_family.Append( new FIELD.IS_Inactive 				( false ) );
				new_family.Append( new FIELD.IS_Christmas 				( false ) );
				new_family.Append( new FIELD.IS_ExChristmas 			( true  ) );
				new_family.Append( new FIELD.IS_Dissolved 				( false ) );
				new_family.Append( new FIELD.IS_CorlettRd 				( false ) );
				new_family.Append( new FIELD.IS_StTheresa 				( false ) );

				new_family.Append( new FIELD.ST_LeftUpperSurname 		( null_text ) );
				new_family.Append( new FIELD.ST_LeftProperSurname 		( null_text ) );
				new_family.Append( new FIELD.ST_LeftGivenName 			( null_text ) );
				new_family.Append( new FIELD.ST_RightUpperSurname 		( null_text ) );
				new_family.Append( new FIELD.ST_RightProperSurname 		( null_text ) );
				new_family.Append( new FIELD.ST_RightGivenName			( null_text ) );

				return new_family;
			}
		}
	}
}
