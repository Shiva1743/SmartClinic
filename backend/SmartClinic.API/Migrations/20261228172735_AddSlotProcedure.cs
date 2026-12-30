using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartClinic.API.Migrations
{
    /// <inheritdoc />
    public partial class AddSlotProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetAvailableSlots
                 @DoctorId INT,
                 @Date DATE
                AS
                BEGIN
                 SET NOCOUNT ON;
                 DECLARE @day INT = (DATEPART(WEEKDAY, @Date) + @@DATEFIRST - 1) % 7;
                ;with Slots as
                (
	                select s.StartTime as slotStart,dateadd(minute,s.SlotDurationMinutes,s.StartTime) as slotEnd,
	                s.EndTime as scheduleEnd,s.SlotDurationMinutes as dur
	                from DoctorSchedules as s
	                where DoctorId = @doctorid and DayOfWeek = @day and IsActive = 1

	                UNION ALL
	                    SELECT SlotEnd, DATEADD(MINUTE, Dur, SlotEnd), ScheduleEnd, Dur
	                    FROM Slots
	                    WHERE DATEADD(MINUTE, Dur, SlotEnd) <= ScheduleEnd 
                )
                SELECT sl.SlotStart,
                sl.SlotEnd,
                CAST(CASE WHEN a.Id IS NULL THEN 1 ELSE 0 END AS BIT) AS IsAvailable
                FROM Slots sl
                left join Appointments as a on a.DoctorId = @doctorid and a.AppointmentDate = @date 
                and a.StartTime = sl.slotStart and a.Status <> 'Cancelled'
                where @date > CAST(getdate() as date) OR (@Date = CAST(GETDATE() AS DATE) AND
                sl.slotStart > CAST(getdate() as time))
                order by sl.slotStart
                OPTION (MAXRECURSION 500);
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE sp_GetAvailableSlots");
        }
    }
}
