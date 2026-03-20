using CustomerSupportAPI.Data;
using CustomerSupportAPI.Models;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace CustomerSupportAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly DapperContext _context;

        public TicketsController(DapperContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest ticket)
        {
            try {

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                using var connection = _context.CreateConnection();

                // Step 1: Get last ticket number
                var lastTicket = await connection.QueryFirstOrDefaultAsync<string>(
                "SELECT TicketNumber FROM Tickets ORDER BY TicketId DESC LIMIT 1");

                int nextNumber = 1;

                if (!string.IsNullOrEmpty(lastTicket))
                {
                    var numberPart = int.Parse(lastTicket.Split('-')[1]);
                    nextNumber = numberPart + 1;
                }

                // Step 2: Generate new ticket number
                string newTicketNumber = $"TKT-{nextNumber.ToString("D3")}";

                // Step 3: Insert ticket
                var query = @"INSERT INTO Tickets 
                (TicketNumber, Subject, Description, Priority, Status, CreatedBy)
                 VALUES 
                (@TicketNumber, @Subject, @Description, @Priority, 'Open', @CreatedBy)";

             await connection.ExecuteAsync(query, new
             {
                TicketNumber = newTicketNumber,
                ticket.Subject,
                ticket.Description,
                ticket.Priority,
                ticket.CreatedBy
              });

                return Ok(new { success = true, message = "Ticket created", ticketNumber = newTicketNumber });
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTickets([FromQuery] int userId, [FromQuery] string role)
        {
            try { 
                using var connection = _context.CreateConnection();

                string query = role == "Admin"
                ? "SELECT * FROM Tickets"
                : "SELECT * FROM Tickets WHERE CreatedBy = @UserId";

                var tickets = await connection.QueryAsync<Ticket>(query, new { UserId = userId });

                 return Ok(new {success = true, data = tickets });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("assign")]
        public async Task<IActionResult> AssignTicket([FromQuery] int ticketId, [FromQuery] int adminId)
        {
            try
            {
                if (ticketId <= 0 || adminId <= 0)
                    return BadRequest(new { success = false, message = "Invalid input" });

                using var connection = _context.CreateConnection();

                var oldStatus = await connection.QueryFirstOrDefaultAsync<string>(
                    "SELECT Status FROM Tickets WHERE TicketId = @TicketId",
                    new { TicketId = ticketId });

                if (oldStatus == null)
                    return NotFound(new { success = false, message = "Ticket not found" });

                if (oldStatus == "Closed")
                    return BadRequest(new { success = false, message = "Cannot assign a closed ticket" });

                if (oldStatus == "In Progress")
                    return BadRequest(new { success = false, message = "Ticket already in progress" });

                await connection.ExecuteAsync(
                    @"UPDATE Tickets 
              SET AssignedTo = @AdminId, Status = 'In Progress'
              WHERE TicketId = @TicketId",
                    new { TicketId = ticketId, AdminId = adminId });

                await connection.ExecuteAsync(
                    @"INSERT INTO TicketStatusHistory
              (TicketId, OldStatus, NewStatus, UpdatedBy)
              VALUES (@TicketId, @OldStatus, @NewStatus, @UpdatedBy)",
                    new
                    {
                        TicketId = ticketId,
                        OldStatus = oldStatus,
                        NewStatus = "In Progress",
                        UpdatedBy = adminId
                    });

                return Ok(new { success = true, message = "Ticket assigned" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("addcomment")]
        public async Task<IActionResult> AddComment([FromBody] TicketComment comment)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                using var connection = _context.CreateConnection();

                var query = @"INSERT INTO TicketComments
                      (TicketId, CommentText, CommentedBy)
                      VALUES (@TicketId, @CommentText, @CommentedBy)";

                await connection.ExecuteAsync(query, comment);

                return Ok(new { success = true, message = "Comment added" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPut("update-status")]
        public async Task<IActionResult> UpdateTicketStatus([FromQuery] int ticketId, [FromQuery] string status, [FromQuery] int userId)
        {
            try
            {
                if (ticketId <= 0 || userId <= 0 || string.IsNullOrEmpty(status))
                    return BadRequest(new { success = false, message = "Invalid input" });

                using var connection = _context.CreateConnection();

                var oldStatus = await connection.QueryFirstOrDefaultAsync<string>(
                    "SELECT Status FROM Tickets WHERE TicketId = @TicketId",
                    new { TicketId = ticketId });

                if (oldStatus == null)
                    return NotFound(new { success = false, message = "Ticket not found" });

                if (oldStatus == "Closed")
                    return BadRequest(new { success = false, message = "Cannot update closed ticket" });

                bool isValid = (oldStatus == "Open" && status == "In Progress") ||
                               (oldStatus == "In Progress" && status == "Closed");

                if (!isValid)
                    return BadRequest(new { success = false, message = $"Invalid transition {oldStatus} → {status}" });

                await connection.ExecuteAsync(
                    "UPDATE Tickets SET Status=@Status WHERE TicketId=@TicketId",
                    new { Status = status, TicketId = ticketId });

                await connection.ExecuteAsync(
                    @"INSERT INTO TicketStatusHistory
              (TicketId, OldStatus, NewStatus, UpdatedBy)
              VALUES (@TicketId,@OldStatus,@NewStatus,@UpdatedBy)",
                    new
                    {
                        TicketId = ticketId,
                        OldStatus = oldStatus,
                        NewStatus = status,
                        UpdatedBy = userId
                    });

                return Ok(new { success = true, message = "Status updated" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("ticket-history/{ticketId}")]
        public async Task<IActionResult> GetTicketHistory(int ticketId)
        {
            try
            {
                if (ticketId <= 0)
                    return BadRequest(new { success = false, message = "Invalid ticketId" });

                using var connection = _context.CreateConnection();

                var sql = @"SELECT * FROM TicketStatusHistory
                    WHERE TicketId = @TicketId
                    ORDER BY UpdatedDate DESC";

                var history = await connection.QueryAsync<TicketStatusHistory>(sql, new { TicketId = ticketId });

                return Ok(new { success = true, data = history });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTicketById(int id)
        {
            try
            {
                if (id <= 0)
                    return BadRequest(new { success = false, message = "Invalid ticketId" });

                using var connection = _context.CreateConnection();

                var query = "SELECT * FROM Tickets WHERE TicketId = @Id";

                var ticket = await connection.QueryFirstOrDefaultAsync<Ticket>(query, new { Id = id });

                if (ticket == null)
                    return NotFound(new { success = false, message = "Ticket not found" });

                return Ok(new { success = true, data = ticket });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("comments/{ticketId}")]
        public async Task<IActionResult> GetComments(int ticketId)
        {
            try
            {
                using var connection = _context.CreateConnection();

                var query = @"SELECT * FROM TicketComments
                      WHERE TicketId = @TicketId
                      ORDER BY CreatedDate DESC";

                var comments = await connection.QueryAsync<TicketComment>(query, new { TicketId = ticketId });

                return Ok(new { success = true, data = comments });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }


    }

}
