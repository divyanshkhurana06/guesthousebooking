#!/usr/bin/env python3
"""Generate PowerGrid internship project report PDF for GuestHouseBookings."""

from fpdf import FPDF
from fpdf.enums import XPos, YPos
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUTPUT = ROOT / "GuestHouseBookings_Project_Report_Divyansh_Khurana.pdf"
DIAGRAMS = Path(__file__).resolve().parent / "report_diagrams"


class ReportPDF(FPDF):
    def header(self):
        if self.page_no() > 1:
            self.set_font("Helvetica", "I", 8)
            self.set_text_color(100, 100, 100)
            self.cell(0, 8, "PowerGrid Guest House Booking Portal | Project Report", align="C")
            self.ln(10)

    def footer(self):
        self.set_y(-15)
        self.set_font("Helvetica", "I", 8)
        self.set_text_color(120, 120, 120)
        self.cell(0, 10, f"Page {self.page_no()}", align="C")

    def section_title(self, num, title):
        self.ln(4)
        self.set_font("Helvetica", "B", 13)
        self.set_text_color(20, 40, 80)
        self.multi_cell(0, 8, f"{num}  {title}", new_x=XPos.LMARGIN, new_y=YPos.NEXT)
        self.ln(2)

    def sub_title(self, title):
        self.ln(2)
        self.set_font("Helvetica", "B", 11)
        self.set_text_color(30, 60, 100)
        self.multi_cell(0, 7, title, new_x=XPos.LMARGIN, new_y=YPos.NEXT)
        self.ln(1)

    def body(self, text):
        self.set_font("Helvetica", "", 10)
        self.set_text_color(30, 30, 30)
        self.multi_cell(0, 5.5, text, new_x=XPos.LMARGIN, new_y=YPos.NEXT)
        self.ln(2)

    def bullet(self, text):
        self.set_font("Helvetica", "", 10)
        self.set_text_color(30, 30, 30)
        self.multi_cell(0, 5.5, f"    *  {text}", new_x=XPos.LMARGIN, new_y=YPos.NEXT)

    def placeholder_box(self, label, height=55):
        self.ln(3)
        self.set_font("Helvetica", "I", 9)
        self.set_text_color(80, 80, 80)
        y = self.get_y()
        self.set_draw_color(180, 180, 180)
        self.set_fill_color(245, 247, 250)
        self.rect(15, y, 180, height, style="DF")
        self.set_xy(15, y + height / 2 - 4)
        self.cell(180, 8, label, align="C")
        self.set_xy(15, y + height)
        self.ln(6)

    def diagram_image(self, filename, width=170):
        path = DIAGRAMS / filename
        if not path.exists():
            self.placeholder_box(f"[ Missing diagram: {filename} ]", 50)
            return
        self.ln(2)
        if self.get_y() > 240:
            self.add_page()
        x = (210 - width) / 2
        self.image(str(path), x=x, w=width)
        self.ln(4)


def build():
    pdf = ReportPDF()
    pdf.set_auto_page_break(auto=True, margin=20)
    pdf.set_margins(20, 20, 20)

    # Cover page
    pdf.add_page()
    pdf.ln(35)
    pdf.set_font("Helvetica", "B", 22)
    pdf.set_text_color(15, 35, 75)
    pdf.multi_cell(0, 12, "POWER GRID SUMMER INTERNSHIP", align="C")
    pdf.ln(4)
    pdf.set_font("Helvetica", "B", 18)
    pdf.multi_cell(0, 10, "PROJECT REPORT", align="C")
    pdf.ln(18)
    pdf.set_font("Helvetica", "B", 16)
    pdf.set_text_color(180, 140, 40)
    pdf.multi_cell(0, 9, "Guest House Booking Portal", align="C")
    pdf.ln(6)
    pdf.set_font("Helvetica", "", 13)
    pdf.set_text_color(50, 50, 50)
    pdf.multi_cell(0, 8, "ASP.NET Core MVC Web Application\nfor Employee Room Reservations", align="C")
    pdf.ln(30)
    pdf.set_font("Helvetica", "", 12)
    pdf.cell(0, 8, "Submitted by:  Divyansh Khurana", align="C", new_x=XPos.LMARGIN, new_y=YPos.NEXT)
    pdf.ln(6)
    pdf.cell(0, 8, "Submitted To:  Abhishek Kumar Srivastava", align="C", new_x=XPos.LMARGIN, new_y=YPos.NEXT)
    pdf.ln(6)
    pdf.cell(0, 8, "Duration:  May 2026  to  July 2026", align="C", new_x=XPos.LMARGIN, new_y=YPos.NEXT)
    pdf.ln(6)
    pdf.cell(0, 8, "Date:  July 31, 2026", align="C", new_x=XPos.LMARGIN, new_y=YPos.NEXT)

    # Table of contents
    pdf.add_page()
    pdf.set_font("Helvetica", "B", 16)
    pdf.set_text_color(20, 40, 80)
    pdf.cell(0, 10, "Contents", new_x=XPos.LMARGIN, new_y=YPos.NEXT)
    pdf.ln(6)
    toc = [
        ("1", "Abstract", "2"),
        ("2", "Problem Statement", "2"),
        ("3", "Overview", "3"),
        ("4", "Objectives", "3"),
        ("5", "System Architecture", "4"),
        ("6", "Functional Modules", "5"),
        ("7", "User Flow and Screens", "7"),
        ("8", "Authentication and Authorization", "8"),
        ("9", "Database Design", "9"),
        ("10", "Technologies Used", "10"),
        ("11", "Use Cases", "11"),
        ("12", "Evaluation and Testing", "11"),
        ("13", "Limitations", "12"),
        ("14", "Suggested Improvements", "12"),
        ("15", "Conclusion", "13"),
        ("16", "Code Files and Repository", "13"),
    ]
    pdf.set_font("Helvetica", "", 11)
    pdf.set_text_color(30, 30, 30)
    for num, title, page in toc:
        pdf.cell(12, 7, num)
        pdf.cell(130, 7, title)
        pdf.cell(0, 7, page, align="R", new_x=XPos.LMARGIN, new_y=YPos.NEXT)

    # 1 Abstract
    pdf.add_page()
    pdf.section_title("1", "Abstract")
    pdf.body(
        "PowerGrid maintains guest houses at multiple locations for employees travelling on official duty. "
        "Room allocation is often handled through manual registers, phone calls, or informal coordination. "
        "This leads to duplicate bookings, unclear availability, and extra work for administrative staff."
    )
    pdf.body(
        "This project is a web based Guest House Booking Portal built using ASP.NET Core MVC. "
        "Employees can browse guest houses, check room availability, book rooms with date selection, "
        "view pricing with GST, and complete payment confirmation. Administrators manage guest houses "
        "and rooms, view all bookings on a dashboard, and cancel bookings with a recorded reason."
    )
    pdf.body(
        "The application follows a three layer structure: Web (presentation), BLL (business logic), "
        "and DAL (data access). SQLite is used as the database with Entity Framework Core Code First migrations."
    )
    pdf.set_font("Helvetica", "I", 9)
    pdf.multi_cell(
        0,
        5,
        "Keywords: ASP.NET Core MVC, Guest House Booking, SQLite, Entity Framework Core, "
        "Cookie Authentication, Three Layer Architecture, Room Availability, GST Billing",
        new_x=XPos.LMARGIN,
        new_y=YPos.NEXT,
    )

    # 2 Problem Statement
    pdf.section_title("2", "Problem Statement")
    pdf.body(
        "When guest house bookings are tracked manually, staff and employees face several difficulties. "
        "Two people may attempt to book the same room. Admin staff spend time answering availability queries. "
        "There is no single place to see which rooms are free across locations. Payment details and booking "
        "purpose are often not stored in a structured form."
    )
    pdf.body(
        "The portal addresses these issues by keeping room status in a central database, showing live availability "
        "on the rooms page, restricting booking to registered employees, and giving admins a dashboard to "
        "monitor and manage all reservations."
    )

    # 3 Overview
    pdf.section_title("3", "Overview")
    pdf.body("The Guest House Booking Portal allows:")
    pdf.bullet("Employee registration and login with role based access")
    pdf.bullet("Browsing guest houses with address, facilities, and contact details")
    pdf.bullet("Viewing all rooms with type, capacity, rate per night, and current status")
    pdf.bullet("Four step booking: dates and purpose, price review with 12% GST, payment method, confirmation")
    pdf.bullet("My Bookings page for employees to track their reservations")
    pdf.bullet("Admin dashboard with booking statistics and cancellation with reason")
    pdf.bullet("Admin tools to add guest houses, add rooms, and delete available rooms")
    pdf.ln(3)
    pdf.body(
        "The application runs locally at http://localhost:5200 during development. "
        "Demo accounts are seeded on first run for testing admin and employee roles."
    )

    # 4 Objectives
    pdf.section_title("4", "Objectives")
    pdf.bullet("Build a structured web portal for guest house room booking within PowerGrid")
    pdf.bullet("Separate presentation, business rules, and database access into distinct layers")
    pdf.bullet("Store bookings with pricing, GST breakdown, payment method, and purpose")
    pdf.bullet("Keep room status synchronized when bookings are created or cancelled")
    pdf.bullet("Provide admin visibility into all bookings and room inventory")
    pdf.bullet("Use Code First migrations so the database schema evolves with the codebase")
    pdf.ln(3)

    # 5 System Architecture
    pdf.section_title("5", "System Architecture")
    pdf.sub_title("5.1 Three Layer Solution Structure")
    pdf.body(
        "The solution contains three C# projects. GuestHouseBookings is the web layer with Controllers, "
        "Views, Models, Migrations, and static assets. GuestHouseBookings.BLL holds services and business "
        "rules such as pricing and booking validation. GuestHouseBookings.DAL holds entities, "
        "ApplicationDbContext, and repositories that read and write to SQLite."
    )
    pdf.diagram_image("01_three_layer_architecture.png")

    pdf.sub_title("5.2 MVC Request Flow")
    pdf.body(
        "When a user opens a page, ASP.NET Core routes the URL to a Controller action. The controller "
        "calls a BLL service. The service applies business rules and uses a DAL repository. The repository "
        "queries guesthouse.db through Entity Framework Core. The controller then returns a Razor view "
        "as HTML or a JSON response for live updates."
    )
    pdf.add_page()
    pdf.diagram_image("02_http_request_flow.png")

    pdf.sub_title("5.3 Solution Folder Layout")
    pdf.body(
        "GuestHouseBookings/Controllers, Views, Models, Data, Helpers, Migrations, wwwroot, Program.cs. "
        "GuestHouseBookings.BLL/Interfaces, Services, Models. "
        "GuestHouseBookings.DAL/Entities, Data, Repositories."
    )

    # 6 Functional Modules
    pdf.add_page()
    pdf.section_title("6", "Functional Modules")

    pdf.sub_title("6.1 Account Module")
    pdf.body(
        "Files: Controllers/AccountController.cs, Views/Account/Login.cshtml, Register.cshtml, "
        "Models/LoginViewModel.cs, RegisterViewModel.cs, BLL/Services/UserService.cs, "
        "DAL/Repositories/UserRepository.cs."
    )
    pdf.bullet("Register creates a new employee with Role set to Employee")
    pdf.bullet("Login validates email and password against the Users table")
    pdf.bullet("On success, a cookie is issued with Name, Role, and UserId claims")
    pdf.bullet("Logout clears the authentication cookie")

    pdf.sub_title("6.2 Guest House Module")
    pdf.body(
        "Files: Controllers/GuestHouseController.cs, Views/GuestHouse/Index.cshtml, Details.cshtml, "
        "BLL/Services/GuestHouseService.cs, DAL/Entities/GuestHouse.cs, Helpers/GuestHouseViewHelper.cs."
    )
    pdf.bullet("Index lists all guest houses with room count summary")
    pdf.bullet("Details shows full address, facilities, check in/out times, and rooms at that location")

    pdf.sub_title("6.3 Room Module")
    pdf.body(
        "Files: Controllers/RoomController.cs, Views/Room/Index.cshtml, Details.cshtml, "
        "BLL/Services/RoomService.cs, wwwroot/js/site.js."
    )
    pdf.bullet("Index displays all rooms in a table with status badges")
    pdf.bullet("Side panel shows available room count per guest house")
    pdf.bullet("Availability JSON endpoint at /Room/Availability polled every 8 seconds by site.js")
    pdf.bullet("GetAvailabilityByGuestHouse in RoomService groups rooms and counts Available status")

    pdf.sub_title("6.4 Booking Module")
    pdf.body(
        "Files: Controllers/BookingController.cs, Views/Booking/Create, Review, Payment, MyBookings, "
        "BLL/Services/BookingService.cs, BLL/Services/PricingHelper.cs, Models/BookingReviewViewModel.cs."
    )
    pdf.bullet("Create: employee selects check in, check out, and purpose for an available room")
    pdf.bullet("Review: PricingHelper calculates nights, base amount, 12% GST, and total")
    pdf.bullet("Payment: employee selects Cash, UPI, or Card")
    pdf.bullet("Confirm: BookingService saves booking and marks room as Booked")
    pdf.bullet("My Bookings: lists bookings for the logged in employee including cancel reason if applicable")

    pdf.sub_title("6.5 Admin Module")
    pdf.body(
        "Files: Controllers/AdminController.cs, Views/Admin/Dashboard, Cancel, Rooms, "
        "CreateGuestHouse, CreateRoom."
    )
    pdf.bullet("Dashboard shows all bookings with employee name, room, purpose, payment, and amounts")
    pdf.bullet("Cancel booking requires a reason; room returns to Available status")
    pdf.bullet("Create guest house and create room forms for inventory management")
    pdf.bullet("Delete room allowed only when room status is Available")

    pdf.sub_title("6.6 Database and Startup")
    pdf.body(
        "Files: Program.cs, Data/DbSeeder.cs, DAL/Data/ApplicationDbContext.cs, Migrations/, guesthouse.db."
    )
    pdf.bullet("Program.cs registers services, cookie auth, DbContext, and applies pending migrations")
    pdf.bullet("DbSeeder inserts demo admin and employee users plus sample guest houses if database is empty")

    # 7 User Flow
    pdf.add_page()
    pdf.section_title("7", "User Flow and Screens")
    pdf.sub_title("7.1 Employee Booking Flow")
    pdf.body(
        "Login at /Account/Login. Navigate to Rooms via navbar. Click Book on an available room. "
        "Fill dates and purpose on Create page. Submit to Review page for GST breakdown. "
        "Continue to Payment page. Confirm booking. Redirected to My Bookings with success message."
    )
    pdf.add_page()
    pdf.diagram_image("03_employee_booking_flow.png")

    pdf.sub_title("7.2 Admin Flow")
    pdf.body(
        "Login with admin credentials. Open Dashboard to see all bookings. Cancel a booking with reason if needed. "
        "Use Manage Rooms to add or delete rooms. Use Create Guest House to register a new location."
    )
    pdf.diagram_image("04_admin_workflow.png")

    pdf.sub_title("7.3 Application Screens")
    pdf.placeholder_box("Figure 1: Login Page  [ INSERT SCREENSHOT ]", 50)
    pdf.placeholder_box("Figure 2: Room Listing with Availability Panel  [ INSERT SCREENSHOT ]", 50)
    pdf.placeholder_box("Figure 3: Booking Review with GST  [ INSERT SCREENSHOT ]", 50)
    pdf.placeholder_box("Figure 4: Admin Dashboard  [ INSERT SCREENSHOT ]", 50)

    # 8 Auth
    pdf.add_page()
    pdf.section_title("8", "Authentication and Authorization")
    pdf.sub_title("8.1 Where Authentication is Configured")
    pdf.body(
        "Program.cs registers cookie authentication with AddAuthentication and AddCookie. "
        "LoginPath and AccessDeniedPath point to /Account/Login. "
        "UseAuthentication and UseAuthorization run in the middleware pipeline before controllers execute."
    )
    pdf.sub_title("8.2 Where Login Happens")
    pdf.body(
        "AccountController Login POST action calls UserService.Login. If credentials match a row in Users table, "
        "claims are created for Name, Role, and UserId. HttpContext.SignInAsync stores an encrypted cookie in the browser."
    )
    pdf.sub_title("8.3 Where Authorization is Enforced")
    pdf.body("Controller level attributes control access:")
    pdf.bullet("[AllowAnonymous] on AccountController login and register actions")
    pdf.bullet("[Authorize] on HomeController, GuestHouseController, RoomController")
    pdf.bullet("[Authorize(Roles = Employee)] on entire BookingController")
    pdf.bullet("[Authorize(Roles = Admin)] on entire AdminController")
    pdf.ln(2)
    pdf.diagram_image("05_auth_flow.png")

    # 9 Database
    pdf.section_title("9", "Database Design")
    pdf.body(
        "SQLite database file guesthouse.db stores four main tables: Users, GuestHouses, Rooms, Bookings. "
        "Foreign keys link Room to GuestHouse and Booking to User and Room. "
        "ApplicationDbContext in DAL defines DbSet properties and relationships in OnModelCreating."
    )
    pdf.sub_title("9.1 Entity Summary")
    pdf.bullet("Users: UserId, EmployeeId, Name, Email, Password, Role")
    pdf.bullet("GuestHouses: name, location, full address, facilities, check in/out times, contact phone")
    pdf.bullet("Rooms: room number, type, capacity, status, price per night, GuestHouseId")
    pdf.bullet("Bookings: dates, purpose, status, payment method, cancel reason, base/GST/total amounts")
    pdf.ln(2)
    pdf.diagram_image("06_er_diagram.png")
    pdf.sub_title("9.2 Migrations Applied")
    pdf.bullet("InitialCreate: core tables")
    pdf.bullet("AddPricingAndGst: PricePerNight, BaseAmount, GstAmount, TotalAmount")
    pdf.bullet("AddPaymentAndCancelFields: PaymentMethod, CancelReason")
    pdf.bullet("AddGuestHouseDetails: FullAddress, CheckInTime, CheckOutTime, Facilities, ContactPhone")

    # 10 Technologies
    pdf.add_page()
    pdf.section_title("10", "Technologies Used")
    pdf.set_font("Helvetica", "B", 10)
    pdf.set_fill_color(230, 235, 245)
    pdf.cell(55, 8, "Component", border=1, fill=True)
    pdf.cell(55, 8, "Technology", border=1, fill=True)
    pdf.cell(70, 8, "Purpose", border=1, fill=True, new_x=XPos.LMARGIN, new_y=YPos.NEXT)
    rows = [
        ("Web Framework", "ASP.NET Core MVC", "Controllers, routing, views"),
        ("Language", "C# (.NET 10)", "Application code"),
        ("Database", "SQLite", "Local file based storage"),
        ("ORM", "Entity Framework Core", "Code First, migrations, LINQ"),
        ("Auth", "Cookie Authentication", "Login sessions and roles"),
        ("Frontend", "Razor, Bootstrap, CSS", "HTML pages and styling"),
        ("Client Script", "JavaScript (site.js)", "Live room availability refresh"),
        ("IDE", "JetBrains Rider", "Development and debugging"),
    ]
    pdf.set_font("Helvetica", "", 9)
    for c, t, p in rows:
        pdf.cell(55, 7, c, border=1)
        pdf.cell(55, 7, t, border=1)
        pdf.cell(70, 7, p, border=1, new_x=XPos.LMARGIN, new_y=YPos.NEXT)
    pdf.ln(4)

    pdf.sub_title("10.1 ASP.NET Core MVC")
    pdf.body(
        "Model holds data structures. View renders HTML through Razor templates. "
        "Controller handles HTTP requests and connects views to services."
    )
    pdf.sub_title("10.2 Entity Framework Core Code First")
    pdf.body(
        "C# entity classes in DAL define table structure. Migrations in the web project track schema changes. "
        "Migrate() on startup applies pending changes to guesthouse.db."
    )
    pdf.sub_title("10.3 Repository and Service Pattern")
    pdf.body(
        "Repositories perform database operations. Services contain business rules. "
        "Controllers depend on service interfaces registered in Program.cs dependency injection."
    )

    # 11 Use Cases
    pdf.section_title("11", "Use Cases")
    pdf.bullet("Employee travelling on duty books a room at a PowerGrid guest house")
    pdf.bullet("Admin views occupancy and booking purpose across all locations")
    pdf.bullet("Admin cancels a booking when plans change and employee sees the reason")
    pdf.bullet("Admin adds a new guest house or room when inventory expands")
    pdf.bullet("Multiple employees viewing the rooms page see updated status without manual refresh")

    # 12 Evaluation
    pdf.section_title("12", "Evaluation and Testing")
    pdf.body(
        "The application was tested through manual flows on local development environment. "
        "Build succeeds on .NET 10. Login, registration, booking, payment confirmation, admin cancel, "
        "and room deletion were verified. Live availability polling was confirmed on the rooms page."
    )
    pdf.bullet("Employee login and booking end to end: working")
    pdf.bullet("Admin dashboard and cancellation with reason: working")
    pdf.bullet("Room status updates on book and cancel: working")
    pdf.bullet("GST calculation at 12% on base amount: working")
    pdf.bullet("Database inspection via DB Browser for SQLite: verified table data")
    pdf.ln(2)
    pdf.placeholder_box("[ INSERT TABLE: Test Cases and Results ]", 45)

    # 13 Limitations
    pdf.section_title("13", "Limitations")
    pdf.bullet("Passwords stored as plain text suitable for internship demo only")
    pdf.bullet("No email notification on booking or cancellation")
    pdf.bullet("Payment is recorded as method selection without payment gateway integration")
    pdf.bullet("Single SQLite file limits concurrent write scaling")
    pdf.bullet("No date range overlap check if same room booked for different periods in future versions")

    # 14 Improvements
    pdf.section_title("14", "Suggested Improvements")
    pdf.bullet("Hash passwords using ASP.NET Core Identity")
    pdf.bullet("Add email alerts to employee and admin on booking events")
    pdf.bullet("Integrate UPI or card payment gateway for actual transactions")
    pdf.bullet("Deploy to IIS or Azure with SQL Server for production use")
    pdf.bullet("Add booking history reports and export to Excel")
    pdf.bullet("Support multi night overlap validation and waiting list")

    # 15 Conclusion
    pdf.add_page()
    pdf.section_title("15", "Conclusion")
    pdf.body(
        "The Guest House Booking Portal provides a working foundation for managing PowerGrid guest house "
        "reservations through a browser. The three layer design keeps the codebase organized and easier "
        "to extend. Employees can complete bookings with transparent pricing. Administrators have central "
        "control over inventory and reservations."
    )
    pdf.body(
        "During the internship period from May to July 2026, the project moved from basic MVC structure "
        "to a complete booking flow with GST, payment recording, live availability, and admin cancellation. "
        "The work demonstrates practical use of ASP.NET Core, Entity Framework Core, and layered architecture "
        "for an internal organizational application."
    )

    # 16 Code Files
    pdf.section_title("16", "Code Files and Repository")
    pdf.body("Project location on development machine:")
    pdf.set_font("Helvetica", "", 10)
    pdf.multi_cell(
        0,
        5.5,
        "/Users/divyanshkhurana/RiderProjects/GuestHouseBookings",
        new_x=XPos.LMARGIN,
        new_y=YPos.NEXT,
    )
    pdf.ln(3)
    pdf.body("GitHub repository link:")
    pdf.placeholder_box("[ INSERT GITHUB REPOSITORY LINK HERE ]", 25)
    pdf.ln(2)
    pdf.body("Key project files:")
    pdf.bullet("GuestHouseBookings/Program.cs")
    pdf.bullet("GuestHouseBookings/Controllers/ (6 controllers)")
    pdf.bullet("GuestHouseBookings/Views/ (Razor pages per module)")
    pdf.bullet("GuestHouseBookings.BLL/Services/ (BookingService, RoomService, PricingHelper)")
    pdf.bullet("GuestHouseBookings.DAL/Entities/ and Repositories/")
    pdf.bullet("GuestHouseBookings/guesthouse.db")
    pdf.ln(4)
    pdf.set_font("Helvetica", "I", 10)
    pdf.multi_cell(
        0,
        6,
        "Report prepared by Divyansh Khurana\nSubmitted to Abhishek Kumar Srivastava\nPowerGrid Corporation of India Limited",
        align="C",
    )

    pdf.output(str(OUTPUT))
    print(f"PDF written to: {OUTPUT}")


if __name__ == "__main__":
    build()
