#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd -P)"
PID_FILE="$ROOT_DIR/.rentalmoto.pid"
LOG_FILE="$ROOT_DIR/.rentalmoto.log"
CONTAINER_NAME="rentalmoto_sql"
APP_URL="http://localhost:5120"
DB_NAME="RentalMotoDb_De9"

prepare_db_and_conn() {
  echo "Dang khoi dong SQL Server container ($CONTAINER_NAME)..."
  docker start "$CONTAINER_NAME" >/dev/null

  local sa_password
  sa_password="$(docker inspect "$CONTAINER_NAME" --format '{{range .Config.Env}}{{println .}}{{end}}' | sed -n 's/^MSSQL_SA_PASSWORD=//p')"
  if [[ -z "$sa_password" ]]; then
    echo "Khong tim thay MSSQL_SA_PASSWORD tu container $CONTAINER_NAME." >&2
    exit 1
  fi

  CONN_STR="Server=127.0.0.1,1434;Database=${DB_NAME};User Id=sa;Password=${sa_password};TrustServerCertificate=True;MultipleActiveResultSets=true"

  echo "Dang cho SQL Server san sang..."
  for i in {1..30}; do
    if docker exec "$CONTAINER_NAME" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$sa_password" -C -Q "SELECT 1" >/dev/null 2>&1; then
      echo "SQL Server da san sang!"
      return 0
    fi
    sleep 1
  done

  echo "SQL Server khong san sang sau 30 giay." >&2
  exit 1
}

run_foreground() {
  prepare_db_and_conn
  echo "Dang chay RentalMoto (che do xem log truc tiep) tai $APP_URL — nhan Ctrl+C de dung web app..."
  cd "$ROOT_DIR/RentalMoto"
  exec env \
    ConnectionStrings__DefaultConnection="$CONN_STR" \
    ASPNETCORE_ENVIRONMENT="Development" \
    dotnet run --urls "$APP_URL"
}

start_background() {
  if [[ -f "$PID_FILE" ]] && kill -0 "$(cat "$PID_FILE")" 2>/dev/null; then
    echo "RentalMoto dang chay (PID $(cat "$PID_FILE")) tai $APP_URL"
    exit 0
  fi

  prepare_db_and_conn

  echo "Dang build va chay ngam RentalMoto tai $APP_URL..."
  (
    cd "$ROOT_DIR/RentalMoto"
    nohup env \
      ConnectionStrings__DefaultConnection="$CONN_STR" \
      ASPNETCORE_ENVIRONMENT="Development" \
      dotnet run --urls "$APP_URL" \
      >"$LOG_FILE" 2>&1 &
    echo $! > "$PID_FILE"
  )

  local app_pid
  app_pid="$(cat "$PID_FILE")"

  for _ in {1..30}; do
    if ! kill -0 "$app_pid" 2>/dev/null; then
      echo "Khoi dong that bai. Xem log tai: $LOG_FILE" >&2
      tail -n 30 "$LOG_FILE" >&2 || true
      rm -f "$PID_FILE"
      exit 1
    fi
    if grep -q "Now listening on:" "$LOG_FILE" 2>/dev/null; then
      echo "RentalMoto da chay ngam thanh cong!"
      echo "  URL : $APP_URL"
      echo "  PID : $app_pid"
      echo "  Xem log: ./rentalmoto.sh logs"
      exit 0
    fi
    sleep 1
  done

  echo "Ung dung dang khoi dong (PID $app_pid). Xem tien trinh bang: ./rentalmoto.sh logs"
}

stop_app() {
  echo "Dang dung RentalMoto..."
  if [[ -f "$PID_FILE" ]]; then
    local app_pid
    app_pid="$(cat "$PID_FILE")"
    if kill -0 "$app_pid" 2>/dev/null; then
      kill "$app_pid" 2>/dev/null || true
      sleep 1
      kill -9 "$app_pid" 2>/dev/null || true
    fi
    rm -f "$PID_FILE"
  fi

  pkill -f "$ROOT_DIR/RentalMoto" 2>/dev/null || true
  pkill -f "RentalMoto.dll" 2>/dev/null || true

  if docker ps --format '{{.Names}}' | grep -qx "$CONTAINER_NAME"; then
    echo "Dang dung SQL Server container ($CONTAINER_NAME)..."
    docker stop "$CONTAINER_NAME" >/dev/null
  fi

  echo "Da dung toan bo RentalMoto va SQL Server."
}

status_app() {
  if ([[ -f "$PID_FILE" ]] && kill -0 "$(cat "$PID_FILE")" 2>/dev/null) || pgrep -f "RentalMoto.dll" >/dev/null 2>&1; then
    echo "Web app : RUNNING -> $APP_URL"
  else
    echo "Web app : STOPPED"
  fi

  if docker ps --format '{{.Names}}' | grep -qx "$CONTAINER_NAME"; then
    echo "SQL DB  : RUNNING ($CONTAINER_NAME)"
  else
    echo "SQL DB  : STOPPED ($CONTAINER_NAME)"
  fi
}

case "${1:-}" in
  run)
    run_foreground
    ;;
  start)
    start_background
    ;;
  stop)
    stop_app
    ;;
  restart)
    stop_app
    start_background
    ;;
  status)
    status_app
    ;;
  logs)
    tail -f "$LOG_FILE"
    ;;
  *)
    echo "Cach dung: $0 {run|start|stop|restart|status|logs}"
    echo "  run     : Chay truc tiep va hien thi log realtime (Ctrl+C de dung web)"
    echo "  start   : Chay ngam (xem log bang '$0 logs')"
    echo "  stop    : Dung ca web app va SQL Server container"
    echo "  status  : Xem trang thai web app va SQL Server"
    echo "  logs    : Theo doi log khi chay ngam"
    exit 1
    ;;
esac
