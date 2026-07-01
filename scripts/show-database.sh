#!/bin/bash
# Print guesthouse.db contents for review/demo.
# Usage: ./scripts/show-database.sh

set -e
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
WEB="$ROOT/GuestHouseBookings"
DB="$WEB/guesthouse.db"

echo "=============================================="
echo " GuestHouseBookings — Database Demo"
echo "=============================================="
echo ""
echo "Database file: $DB"
echo ""

if [ ! -f "$DB" ]; then
  echo "Database not found. Create it first:"
  echo "  cd GuestHouseBookings"
  echo "  dotnet build"
  echo "  dotnet ef database update"
  echo "  dotnet run"
  exit 1
fi

echo ">> File size: $(ls -lh "$DB" | awk '{print $5}')"
echo ""
echo ">> Table summary:"
sqlite3 "$DB" "SELECT 'Users' AS tbl, COUNT(*) AS rows FROM Users
UNION ALL SELECT 'GuestHouses', COUNT(*) FROM GuestHouses
UNION ALL SELECT 'Rooms', COUNT(*) FROM Rooms
UNION ALL SELECT 'Bookings', COUNT(*) FROM Bookings;"
echo ""
echo ">> Full report (scripts/queries.sql):"
echo ""

sqlite3 "$DB" < "$ROOT/scripts/queries.sql"

echo ""
echo "=============================================="
echo " Rider: View → Tool Windows → Database → guesthouse"
echo " File:  $DB"
echo "=============================================="
