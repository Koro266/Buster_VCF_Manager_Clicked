//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using COUNT			= CONTACTS.GLOBAL.DATABASE.READ.Count;
//LOCAL
using FK_PERSON		= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Column.FK_Person;
using FK_DEVICE		= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Column.FK_Device;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//___________________________________________________________________________________________________________________________________________
		public partial class Count
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// Returns true if TDF_Persons_X_Devices contains a row connecting a defined person to a defined device.
			/// </summary>
			public class IsConnected : COUNT
			{
				private const string sql_text =
				@"
					SELECT 
					    Count(pk_Person_X_Device) 
					FROM 
						TDF_Persons_X_Devices 
					WHERE
					(
						((TDF_Persons_X_Devices.fk_Person) = @fk_person) 
						AND 
						((TDF_Persons_X_Devices.fk_Device) = @fk_device)
					);
				";

				//_______________________________________________________________________________________________________________________________
				public IsConnected( int fk_person, int fk_device ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new FK_PERSON( fk_person ).DbParameter );
					base.DbCommand.Parameters.Add( new FK_DEVICE( fk_device ).DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns TRUE if TDF_Persons_X_Devices contains a row with fk_Person == fk_person AND fk_Device == fk_device.
				/// </summary>
				public bool Execute 
				{
					get { return base.RowCount > 0; } 
				}
			}

		}
	}
}
