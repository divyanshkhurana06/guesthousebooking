function updateAvailabilityPanel(guestHouses) {
    var panel = document.getElementById('availability-list');
    if (!panel || !guestHouses) return;

    panel.innerHTML = '';

    guestHouses.forEach(function (gh) {
        var countClass = gh.availableRooms === 0 ? 'none' : gh.availableRooms <= 2 ? 'low' : '';
        panel.innerHTML +=
            '<div class="availability-item">' +
            '<div><div class="gh-name">' + gh.name + '</div>' +
            '<div class="gh-location">' + gh.location + '</div></div>' +
            '<div class="availability-count"><span class="count ' + countClass + '">' + gh.availableRooms + '</span>' +
            '<div class="total">of ' + gh.totalRooms + '</div></div></div>';
    });
}

function updateRoomTable(rooms) {
    if (!rooms) return;

    rooms.forEach(function (room) {
        var row = document.querySelector('tr[data-room-id="' + room.roomId + '"]');
        if (!row) return;

        var statusCell = row.querySelector('.room-status');
        var actionCell = row.querySelector('.room-action');

        if (room.status === 'Available') {
            statusCell.innerHTML = '<span class="badge-available">Available</span>';
            actionCell.innerHTML = '<a class="btn btn-sm btn-pg-accent" href="/Booking/Create?roomId=' + room.roomId + '">Book</a>';
        } else {
            statusCell.innerHTML = '<span class="badge-booked">Booked</span>';
            actionCell.innerHTML = '<span class="text-muted small">Unavailable</span>';
        }
    });
}

function refreshAvailability() {
    fetch('/Room/Availability')
        .then(function (r) { return r.json(); })
        .then(function (data) {
            updateAvailabilityPanel(data.guestHouses);
            updateRoomTable(data.rooms);
        })
        .catch(function () { });
}

document.addEventListener('DOMContentLoaded', function () {
    if (document.getElementById('availability-list')) {
        setInterval(refreshAvailability, 8000);
    }
});
