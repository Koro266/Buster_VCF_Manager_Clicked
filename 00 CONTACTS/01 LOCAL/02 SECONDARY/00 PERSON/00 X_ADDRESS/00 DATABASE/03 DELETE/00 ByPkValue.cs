//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using DB_CONNECTION		= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;
//LOCAL
using PERSON_X_ADDRESS	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public partial class Delete
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// DELETEs the Person_X_Address row defined by pk_Person_X_Address. Returns TRUE iff DELETE succeeds.
			/// </summary>
			public class ByPkValue : DB_CONNECTION
			{
				private const string sql_text =
				@"
					DELETE 
						FROM 
							TDF_Persons_X_Addresses
						WHERE
						(
							((TDF_Persons_X_Addresses.pk_Person_X_Address) = @pk_person_x_address)
						);
				";
				//_______________________________________________________________________________________________________________________________
				public ByPkValue( int pk_person_x_address ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new Column.PK_Person_X_Address( pk_person_x_address ).DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				public ByPkValue( PERSON_X_ADDRESS person_x_address ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( person_x_address.PkPerson_X_Address.DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns true iff DELETE succeeds.
				/// </summary>
				public bool Execute
				{
					get
					{
						try
						{
							base.Connection.Open();
							base.DbCommand.ExecuteNonQuery();
							base.Connection.Close();
							return true;
						}
						catch ( Exception e )
						{
							Connection.Close();
							return false;
						}
					}
				}
			}
		}
	}
}
