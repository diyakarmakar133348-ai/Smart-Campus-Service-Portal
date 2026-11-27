
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Encodings.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<CampusDbContext>(options =>
    options.UseSqlite("Data Source=campus.db"));

var app = builder.Build();

// Create database and insert sample records
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CampusDbContext>();

    db.Database.EnsureCreated();

    if (!db.ServiceRequests.Any())
    {
        db.ServiceRequests.AddRange(
            new ServiceRequest
            {
                StudentName = "Aarav Patel",
                Category = "IT Support",
                Description = "Wi-Fi is not connecting in the library.",
                Status = "Pending"
            },
            new ServiceRequest
            {
                StudentName = "Diya Shah",
                Category = "Maintenance",
                Description = "Classroom projector needs checking.",
                Status = "In Progress"
            }
        );

        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();


// ============================================
// MODEL CLASS
// ============================================

public class ServiceRequest
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string StudentName { get; set; } = "";

    [Required]
    public string Category { get; set; } = "IT Support";

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = "";

    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}


// ============================================
// DATABASE CONTEXT
// ============================================

public class CampusDbContext : DbContext
{
    public CampusDbContext(DbContextOptions<CampusDbContext> options)
        : base(options)
    {
    }

    public DbSet<ServiceRequest> ServiceRequests =>
        Set<ServiceRequest>();
}


// ============================================
// HTML PAGE HELPER
// ============================================

public static class PageHelper
{
    public static string E(string? value)
    {
        return HtmlEncoder.Default.Encode(value ?? "");
    }

    public static string Layout(string title, string body)
    {
        return $$"""
        <!DOCTYPE html>
        <html lang="en">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>{{E(title)}} - Smart Campus</title>

            <style>
                * {
                    box-sizing: border-box;
                }

                body {
                    margin: 0;
                    font-family: Arial, sans-serif;
                    background: #f4f6fb;
                    color: #253047;
                }

                header {
                    background: white;
                    padding: 20px 8%;
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                    flex-wrap: wrap;
                    gap: 15px;
                    border-bottom: 1px solid #ddd;
                }

                header a {
                    color: #5548d9;
                    text-decoration: none;
                    font-weight: bold;
                    margin-right: 15px;
                }

                .container {
                    max-width: 1050px;
                    margin: 35px auto;
                    padding: 0 20px;
                }

                .hero {
                    background: linear-gradient(120deg,#202c50,#5548d9);
                    color: white;
                    padding: 35px;
                    border-radius: 15px;
                }

                .stats {
                    display: grid;
                    grid-template-columns: repeat(3,1fr);
                    gap: 15px;
                    margin: 20px 0;
                }

                .stat, .panel {
                    background: white;
                    padding: 22px;
                    border-radius: 12px;
                    margin-bottom: 18px;
                    box-shadow: 0 3px 12px #00000008;
                }

                .stat strong {
                    display: block;
                    font-size: 30px;
                    margin-top: 10px;
                }

                .btn {
                    display: inline-block;
                    background: #5548d9;
                    color: white;
                    padding: 11px 16px;
                    border: none;
                    border-radius: 7px;
                    text-decoration: none;
                    cursor: pointer;
                    font-weight: bold;
                }

                .danger {
                    background: #dc3545;
                }

                table {
                    width: 100%;
                    border-collapse: collapse;
                    min-width: 650px;
                }

                th, td {
                    padding: 13px;
                    text-align: left;
                    border-bottom: 1px solid #eee;
                }

                th {
                    background: #f7f8fc;
                }

                .table-wrap {
                    overflow-x: auto;
                }

                input, select, textarea {
                    width: 100%;
                    padding: 12px;
                    margin: 8px 0 17px;
                    border: 1px solid #d5dbea;
                    border-radius: 7px;
                    font-size: 14px;
                }

                label {
                    font-weight: bold;
                }

                .status {
                    padding: 6px 10px;
                    border-radius: 15px;
                    background: #fff1d9;
                    font-size: 12px;
                }

                footer {
                    text-align: center;
                    padding: 25px;
                    color: #777;
                    background: white;
                }

                @media(max-width:650px) {
                    .stats {
                        grid-template-columns: 1fr;
                    }

                    header {
                        padding: 18px;
                    }

                    .hero {
                        padding: 23px;
                    }
                }
            </style>
        </head>

        <body>

            <header>
                <h2>🎓 Smart Campus</h2>

                <nav>
                    <a href="/">Dashboard</a>
                    <a href="/Requests">Requests</a>
                    <a href="/Requests/Create">New Request</a>
                    <a href="/api/requests">API JSON</a>
                </nav>
            </header>

            <main class="container">
                {{body}}
            </main>

            <footer>
                Smart Campus Service Portal
                <br>
                ASP.NET Core MVC + SQLite + REST API
                <br><br>
                All Rights Reserved by Diya
            </footer>

        </body>
        </html>
        """;
    }
}


// ============================================
// HOME CONTROLLER
// ============================================

[Route("")]
public class HomeController : Controller
{
    private readonly CampusDbContext db;

    public HomeController(CampusDbContext context)
    {
        db = context;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        int total = await db.ServiceRequests.CountAsync();

        int pending = await db.ServiceRequests
            .CountAsync(r => r.Status == "Pending");

        int completed = await db.ServiceRequests
            .CountAsync(r => r.Status == "Completed");

        var recent = await db.ServiceRequests
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .ToListAsync();

        string rows = "";

        foreach (var r in recent)
        {
            rows += $$"""
            <tr>
                <td>
                    <b>{{PageHelper.E(r.StudentName)}}</b><br>
                    {{PageHelper.E(r.Description)}}
                </td>
                <td>{{PageHelper.E(r.Category)}}</td>
                <td>{{r.CreatedAt:dd MMM yyyy}}</td>
                <td>{{PageHelper.E(r.Status)}}</td>
            </tr>
            """;
        }

        if (recent.Count == 0)
        {
            rows = "<tr><td colspan='4'>No requests found.</td></tr>";
        }

        string body = $$"""
        <section class="hero">
            <h1>Good Day! 👋</h1>
            <p>Welcome to Smart Campus Service Portal.</p>
            <p>Raise a request and track your campus service progress.</p>
            <a class="btn" href="/Requests/Create">+ Create Request</a>
        </section>

        <section class="stats">
            <div class="stat">
                Total Requests
                <strong>{{total}}</strong>
            </div>

            <div class="stat">
                Pending Requests
                <strong>{{pending}}</strong>
            </div>

            <div class="stat">
                Completed Requests
                <strong>{{completed}}</strong>
            </div>
        </section>

        <section class="panel">
            <h2>📋 Recent Requests</h2>

            <div class="table-wrap">
                <table>
                    <tr>
                        <th>Student / Description</th>
                        <th>Category</th>
                        <th>Created</th>
                        <th>Status</th>
                    </tr>

                    {{rows}}
                </table>
            </div>

            <br>
            <a class="btn" href="/Requests">View All Requests</a>
        </section>

        <section class="panel">
            <h3>🔌 REST API</h3>
            <p>View database records in JSON format.</p>
            <a href="/api/requests">Open API</a>
        </section>
        """;

        return Content(
            PageHelper.Layout("Dashboard", body),
            "text/html"
        );
    }
}


// ============================================
// REQUESTS CONTROLLER
// ============================================

[Route("Requests")]
public class RequestsController : Controller
{
    private readonly CampusDbContext db;

    public RequestsController(CampusDbContext context)
    {
        db = context;
    }

    // Display all requests
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var requests = await db.ServiceRequests
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        string rows = "";

        foreach (var r in requests)
        {
            string pendingSelected =
                r.Status == "Pending" ? "selected" : "";

            string progressSelected =
                r.Status == "In Progress" ? "selected" : "";

            string completedSelected =
                r.Status == "Completed" ? "selected" : "";

            rows += $$"""
            <tr>
                <td>
                    <b>{{PageHelper.E(r.StudentName)}}</b><br>
                    {{PageHelper.E(r.Description)}}
                </td>

                <td>{{PageHelper.E(r.Category)}}</td>

                <td>{{r.CreatedAt:dd MMM yyyy}}</td>

                <td>
                    <span class="status">
                        {{PageHelper.E(r.Status)}}
                    </span>
                </td>

                <td>
                    <form action="/Requests/UpdateStatus" method="post">

                        <input type="hidden" name="id" value="{{r.Id}}">

                        <select name="status">
                            <option value="Pending" {{pendingSelected}}>
                                Pending
                            </option>

                            <option value="In Progress" {{progressSelected}}>
                                In Progress
                            </option>

                            <option value="Completed" {{completedSelected}}>
                                Completed
                            </option>
                        </select>

                        <button class="btn" type="submit">Save</button>
                    </form>

                    <br>

                    <form action="/Requests/Delete" method="post"
                          onsubmit="return confirm('Delete this request?')">

                        <input type="hidden" name="id" value="{{r.Id}}">

                        <button class="btn danger" type="submit">
                            Delete
                        </button>
                    </form>
                </td>
            </tr>
            """;
        }

        if (requests.Count == 0)
        {
            rows = "<tr><td colspan='5'>No requests found.</td></tr>";
        }

        string body = $$"""
        <section class="panel">

            <h1>📋 Service Requests</h1>

            <p>View, manage and update campus service requests.</p>

            <a class="btn" href="/Requests/Create">+ New Request</a>

            <br><br>

            <div class="table-wrap">
                <table>
                    <tr>
                        <th>Student / Description</th>
                        <th>Category</th>
                        <th>Created</th>
                        <th>Status</th>
                        <th>Actions</th>
                    </tr>

                    {{rows}}
                </table>
            </div>

        </section>
        """;

        return Content(
            PageHelper.Layout("Service Requests", body),
            "text/html"
        );
    }


    // Display create request form
    [HttpGet("Create")]
    public IActionResult Create()
    {
        string body = """
        <section class="panel">

            <h1>📝 Submit a Request</h1>

            <form action="/Requests/Create" method="post">

                <label>Student Name</label>
                <input name="StudentName" maxlength="80"
                       required placeholder="Enter your name">

                <label>Category</label>

                <select name="Category" required>
                    <option>IT Support</option>
                    <option>Maintenance</option>
                    <option>Library</option>
                    <option>Hostel</option>
                    <option>Transport</option>
                    <option>Other</option>
                </select>

                <label>Description</label>

                <textarea name="Description" rows="4"
                          maxlength="500" required
                          placeholder="Describe your issue"></textarea>

                <button class="btn" type="submit">
                    Submit Request →
                </button>

                <a class="btn" href="/Requests">Cancel</a>

            </form>

        </section>
        """;

        return Content(
            PageHelper.Layout("New Request", body),
            "text/html"
        );
    }


    // Save new request
    [HttpPost("Create")]
    public async Task<IActionResult> Create(
        [FromForm] ServiceRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("Please enter valid request details.");
        }

        request.Id = 0;
        request.Status = "Pending";
        request.CreatedAt = DateTime.Now;

        db.ServiceRequests.Add(request);

        await db.SaveChangesAsync();

        return Redirect("/Requests");
    }


    // Update request status
    [HttpPost("UpdateStatus")]
    public async Task<IActionResult> UpdateStatus(
        int id, string status)
    {
        var allowed = new[]
        {
            "Pending",
            "In Progress",
            "Completed"
        };

        var request = await db.ServiceRequests.FindAsync(id);

        if (request == null || !allowed.Contains(status))
        {
            return NotFound();
        }

        request.Status = status;

        await db.SaveChangesAsync();

        return Redirect("/Requests");
    }


    // Delete request
    [HttpPost("Delete")]
    public async Task<IActionResult> Delete(int id)
    {
        var request = await db.ServiceRequests.FindAsync(id);

        if (request != null)
        {
            db.ServiceRequests.Remove(request);

            await db.SaveChangesAsync();
        }

        return Redirect("/Requests");
    }
}


// ============================================
// REST API CONTROLLER
// ============================================

[ApiController]
[Route("api/requests")]
public class ServiceRequestsApiController : ControllerBase
{
    private readonly CampusDbContext db;

    public ServiceRequestsApiController(CampusDbContext context)
    {
        db = context;
    }

    // GET: api/requests
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceRequest>>> GetAll()
    {
        var requests = await db.ServiceRequests
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(requests);
    }


    // GET: api/requests/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ServiceRequest>> GetById(int id)
    {
        var request = await db.ServiceRequests.FindAsync(id);

        if (request == null)
        {
            return NotFound();
        }

        return Ok(request);
    }


    // POST: api/requests
    [HttpPost]
    public async Task<ActionResult<ServiceRequest>> Create(
        ServiceRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        request.Id = 0;
        request.Status = "Pending";
        request.CreatedAt = DateTime.Now;

        db.ServiceRequests.Add(request);

        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = request.Id },
            request
        );
    }
}
