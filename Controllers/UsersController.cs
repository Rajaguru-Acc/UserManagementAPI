using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repo;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserRepository repo, ILogger<UsersController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 50;
                var skip = (page - 1) * pageSize;
                var items = _repo.GetPaged(skip, pageSize).ToList();
                var total = _repo.Count();
                // provide total count for clients
                Response.Headers["X-Total-Count"] = total.ToString();
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users");
                var pd = new ProblemDetails { Title = "Error retrieving users", Status = 500, Detail = "An unexpected error occurred while retrieving users." };
                return StatusCode(500, pd);
            }
        }

        [HttpGet("{id}")]
        public ActionResult<User> Get(Guid id)
        {
            try
            {
                var user = _repo.Get(id);
                if (user == null)
                {
                    var pd = new ProblemDetails { Title = "User not found", Status = 404, Detail = $"No user with id '{id}' was found.", Type = "https://httpstatuses.com/404" };
                    return NotFound(pd);
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user {UserId}", id);
                var pd = new ProblemDetails { Title = "Error retrieving user", Status = 500, Detail = "An unexpected error occurred while retrieving the user." };
                return StatusCode(500, pd);
            }
        }

        [HttpPost]
        public ActionResult<User> Create([FromBody] User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                // Ignore any client-provided Id — server assigns Id and CreatedAt
                user.Id = Guid.Empty;
                var created = _repo.Add(user);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (DuplicateEmailException dex)
            {
                _logger.LogWarning(dex, "Duplicate email attempted: {Email}", user.Email);
                var pd = new ProblemDetails { Title = "Duplicate email", Status = 409, Detail = dex.Message };
                return Conflict(pd);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                var pd = new ProblemDetails { Title = "Error creating user", Status = 500, Detail = "An unexpected error occurred while creating the user." };
                return StatusCode(500, pd);
            }
        }

        [HttpPut("{id}")]
        public ActionResult Update(Guid id, [FromBody] User user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                // Use route id as the source of truth for the resource being updated
                user.Id = id;
                if (!_repo.Update(user))
                {
                    var pd = new ProblemDetails { Title = "User not found", Status = 404, Detail = $"No user with id '{id}' was found.", Type = "https://httpstatuses.com/404" };
                    return NotFound(pd);
                }
                return NoContent();
            }
            catch (DuplicateEmailException dex)
            {
                _logger.LogWarning(dex, "Duplicate email on update: {Email}", user.Email);
                var pd = new ProblemDetails { Title = "Duplicate email", Status = 409, Detail = dex.Message };
                return Conflict(pd);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                var pd = new ProblemDetails { Title = "Error updating user", Status = 500, Detail = "An unexpected error occurred while updating the user." };
                return StatusCode(500, pd);
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(Guid id)
        {
            try
            {
                if (!_repo.Delete(id))
                {
                    var pd = new ProblemDetails { Title = "User not found", Status = 404, Detail = $"No user with id '{id}' was found.", Type = "https://httpstatuses.com/404" };
                    return NotFound(pd);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                var pd = new ProblemDetails { Title = "Error deleting user", Status = 500, Detail = "An unexpected error occurred while deleting the user." };
                return StatusCode(500, pd);
            }
        }
    }
}
