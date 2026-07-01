#!/usr/bin/env python3
"""Generate flowchart PNG images for the GuestHouseBookings project report."""

from pathlib import Path
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, FancyArrowPatch

OUT_DIR = Path(__file__).resolve().parent / "report_diagrams"
OUT_DIR.mkdir(exist_ok=True)

NAVY = "#142850"
GOLD = "#C9A227"
LIGHT = "#EEF2F8"
WHITE = "#FFFFFF"
GRAY = "#666666"


def save(fig, name):
    path = OUT_DIR / name
    fig.savefig(path, dpi=180, bbox_inches="tight", facecolor=WHITE)
    plt.close(fig)
    print(f"Created {path}")


def box(ax, x, y, w, h, text, fc=LIGHT, ec=NAVY, fs=9, bold=False):
    patch = FancyBboxPatch(
        (x, y),
        w,
        h,
        boxstyle="round,pad=0.02,rounding_size=0.08",
        linewidth=1.4,
        edgecolor=ec,
        facecolor=fc,
    )
    ax.add_patch(patch)
    weight = "bold" if bold else "normal"
    ax.text(
        x + w / 2,
        y + h / 2,
        text,
        ha="center",
        va="center",
        fontsize=fs,
        color=NAVY,
        weight=weight,
        wrap=True,
    )


def arrow(ax, x1, y1, x2, y2):
    ax.add_patch(
        FancyArrowPatch(
            (x1, y1),
            (x2, y2),
            arrowstyle="-|>",
            mutation_scale=12,
            linewidth=1.2,
            color=NAVY,
            shrinkA=2,
            shrinkB=2,
        )
    )


def three_layer_architecture():
    fig, ax = plt.subplots(figsize=(8, 6))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 10)
    ax.axis("off")

    box(ax, 1.5, 8.0, 7, 1.2, "Browser\n(HTML, CSS, JavaScript)", fc="#DCE6F5", fs=10)
    arrow(ax, 5, 8.0, 5, 7.35)

    box(ax, 1.5, 6.2, 7, 1.0, "WEB LAYER\nGuestHouseBookings\nControllers | Views | Program.cs", fc="#B8CCE8", bold=True)
    arrow(ax, 5, 6.2, 5, 5.55)

    box(ax, 1.5, 4.4, 7, 1.0, "BLL LAYER\nGuestHouseBookings.BLL\nServices | PricingHelper | Interfaces", fc="#9BB5D8", bold=True)
    arrow(ax, 5, 4.4, 5, 3.75)

    box(ax, 1.5, 2.6, 7, 1.0, "DAL LAYER\nGuestHouseBookings.DAL\nEntities | Repositories | DbContext", fc="#7A9BC4", bold=True)
    arrow(ax, 5, 2.6, 5, 1.95)

    box(ax, 2.0, 0.8, 6, 1.0, "guesthouse.db\n(SQLite Database)", fc=GOLD, ec=NAVY, fs=10, bold=True)
    ax.text(5, 0.2, "Figure: Three Layer Architecture", ha="center", fontsize=10, color=GRAY, style="italic")
    save(fig, "01_three_layer_architecture.png")


def http_request_flow():
    fig, ax = plt.subplots(figsize=(8, 9))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 12)
    ax.axis("off")

    steps = [
        (10.5, "User opens URL e.g. /Room/Index"),
        (9.3, "Program.cs middleware\nRouting -> Authentication -> Authorization"),
        (8.1, "RoomController.Index()"),
        (6.9, "IRoomService.GetAll()\nIRoomService.GetAvailabilityByGuestHouse()"),
        (5.7, "RoomService calls RoomRepository"),
        (4.5, "ApplicationDbContext queries SQLite"),
        (3.3, "guesthouse.db returns rows"),
        (2.1, "Controller returns View(rooms)"),
        (0.9, "Views/Room/Index.cshtml rendered as HTML"),
    ]
    for y, text in steps:
        box(ax, 1.2, y, 7.6, 0.95, text, fs=8.5)
    for y in [10.5, 9.3, 8.1, 6.9, 5.7, 4.5, 3.3, 2.1]:
        arrow(ax, 5, y, 5, y - 0.15)
    ax.text(5, 0.1, "Figure: HTTP Request to Database and Back", ha="center", fontsize=10, color=GRAY, style="italic")
    save(fig, "02_http_request_flow.png")


def employee_booking_flow():
    fig, ax = plt.subplots(figsize=(8, 10))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 13)
    ax.axis("off")

    box(ax, 3.2, 11.8, 3.6, 0.7, "Start", fc=GOLD, fs=9, bold=True)
    arrow(ax, 5, 11.8, 5, 11.35)

    steps = [
        (10.5, "Login\nAccountController -> UserService -> Users table"),
        (9.3, "Open Rooms page\nRoomController.Index"),
        (8.1, "Click Book on available room"),
        (6.9, "Create: enter dates and purpose\nBookingController.Create"),
        (5.7, "Review: PricingHelper calculates GST\nBookingController.Review"),
        (4.5, "Payment: select Cash / UPI / Card\nBookingController.Payment"),
        (3.3, "Confirm: BookingService.CreateBooking\nInsert Booking, Room = Booked"),
        (2.1, "Redirect to My Bookings\nBookingController.MyBookings"),
    ]
    for y, text in steps:
        box(ax, 1.0, y, 8.0, 0.95, text, fs=8.5)
        arrow(ax, 5, y, 5, y - 0.15)

    box(ax, 3.0, 0.7, 4.0, 0.7, "End", fc=GOLD, fs=9, bold=True)
    arrow(ax, 5, 2.1, 5, 1.45)
    ax.text(5, 0.05, "Figure: Employee Booking Flow", ha="center", fontsize=10, color=GRAY, style="italic")
    save(fig, "03_employee_booking_flow.png")


def admin_workflow():
    fig, ax = plt.subplots(figsize=(8, 9))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 11)
    ax.axis("off")

    box(ax, 3.2, 9.8, 3.6, 0.7, "Admin Login", fc=GOLD, fs=9, bold=True)
    arrow(ax, 5, 9.8, 5, 9.35)

    box(ax, 1.0, 8.4, 8.0, 0.85, "AdminController.Dashboard\nView all bookings and availability", fs=8.5)
    arrow(ax, 5, 8.4, 5, 7.95)

    box(ax, 1.0, 6.8, 3.8, 1.0, "Cancel Booking\nEnter reason\nBookingService.CancelBooking\nRoom = Available", fs=8)
    box(ax, 5.2, 6.8, 3.8, 1.0, "Manage Rooms\nAdd / Delete rooms\nRoomService", fs=8)
    arrow(ax, 5, 7.95, 2.9, 7.85)
    arrow(ax, 5, 7.95, 7.1, 7.85)

    box(ax, 1.0, 4.8, 8.0, 0.85, "Create Guest House\nGuestHouseService.Add", fs=8.5)
    arrow(ax, 2.9, 6.8, 2.9, 5.7)
    arrow(ax, 7.1, 6.8, 7.1, 5.7)

    box(ax, 3.0, 3.5, 4.0, 0.7, "Employee sees cancel reason\non My Bookings page", fc="#DCE6F5", fs=8.5)
    arrow(ax, 5, 4.8, 5, 4.25)
    ax.text(5, 0.2, "Figure: Admin Workflow", ha="center", fontsize=10, color=GRAY, style="italic")
    save(fig, "04_admin_workflow.png")


def auth_flow():
    fig, ax = plt.subplots(figsize=(8, 8))
    ax.set_xlim(0, 10)
    ax.set_ylim(0, 10)
    ax.axis("off")

    box(ax, 1.0, 8.5, 8.0, 0.8, "Program.cs: AddAuthentication(Cookie)\nUseAuthentication + UseAuthorization", fs=8.5)
    arrow(ax, 5, 8.5, 5, 8.05)

    box(ax, 1.0, 7.0, 8.0, 0.9, "User submits Login form\nAccountController.Login POST", fs=8.5)
    arrow(ax, 5, 7.0, 5, 6.55)

    box(ax, 1.0, 5.5, 8.0, 0.9, "UserService.Login -> UserRepository\nCheck email and password in Users table", fs=8.5)
    arrow(ax, 5, 5.5, 5, 5.05)

    box(ax, 1.0, 4.0, 8.0, 0.9, "Create Claims: Name, Role, UserId\nSignInAsync -> encrypted cookie in browser", fs=8.5)
    arrow(ax, 5, 4.0, 5, 3.55)

    box(ax, 1.0, 2.5, 8.0, 0.9, "Next request: [Authorize] on controller\nASP.NET reads cookie and checks role", fs=8.5)
    arrow(ax, 5, 2.5, 5, 2.05)

    box(ax, 1.2, 0.9, 3.5, 0.9, "Employee\nBookingController", fs=8)
    box(ax, 3.75, 0.9, 2.5, 0.9, "Any logged in\nHome, Room", fs=8)
    box(ax, 6.3, 0.9, 2.5, 0.9, "Admin\nAdminController", fs=8)
    ax.text(5, 0.15, "Figure: Authentication and Authorization Flow", ha="center", fontsize=10, color=GRAY, style="italic")
    save(fig, "05_auth_flow.png")


def er_diagram():
    fig, ax = plt.subplots(figsize=(9, 7))
    ax.set_xlim(0, 12)
    ax.set_ylim(0, 10)
    ax.axis("off")

    def entity(x, y, title, fields):
        h = 0.35 + len(fields) * 0.32
        patch = FancyBboxPatch(
            (x, y),
            3.2,
            h,
            boxstyle="round,pad=0.02,rounding_size=0.06",
            linewidth=1.4,
            edgecolor=NAVY,
            facecolor=LIGHT,
        )
        ax.add_patch(patch)
        ax.text(x + 1.6, y + h - 0.22, title, ha="center", fontsize=9, weight="bold", color=NAVY)
        ax.plot([x, x + 3.2], [y + h - 0.38, y + h - 0.38], color=NAVY, linewidth=1)
        for i, f in enumerate(fields):
            ax.text(x + 0.15, y + h - 0.65 - i * 0.32, f, ha="left", fontsize=7.5, color=NAVY)
        return x + 1.6, y + h / 2

    u = entity(0.5, 6.5, "Users", ["UserId PK", "EmployeeId", "Name", "Email", "Password", "Role"])
    g = entity(4.4, 6.5, "GuestHouses", ["GuestHouseId PK", "Name", "Location", "FullAddress", "Facilities"])
    r = entity(8.3, 6.5, "Rooms", ["RoomId PK", "GuestHouseId FK", "RoomNumber", "RoomType", "Status", "PricePerNight"])
    b = entity(4.0, 1.5, "Bookings", ["BookingId PK", "UserId FK", "RoomId FK", "CheckInDate", "CheckOutDate", "Status", "TotalAmount"])

    arrow(ax, u[0] + 1.2, u[1], b[0] - 1.0, b[1] + 0.8)
    ax.text(3.0, 4.8, "1 : N", fontsize=8, color=GRAY)
    arrow(ax, r[0] - 1.2, r[1], b[0] + 1.0, b[1] + 0.8)
    ax.text(7.5, 4.8, "1 : N", fontsize=8, color=GRAY)
    arrow(ax, g[0] + 1.2, g[1], r[0] - 1.2, r[1])
    ax.text(6.2, 7.8, "1 : N", fontsize=8, color=GRAY)
    ax.text(6, 0.3, "Figure: Database ER Diagram", ha="center", fontsize=10, color=GRAY, style="italic")
    save(fig, "06_er_diagram.png")


def main():
    three_layer_architecture()
    http_request_flow()
    employee_booking_flow()
    admin_workflow()
    auth_flow()
    er_diagram()
    print(f"\nAll diagrams saved to: {OUT_DIR}")


if __name__ == "__main__":
    main()
