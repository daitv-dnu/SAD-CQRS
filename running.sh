COMMAND_SERVICE_PATH = "D:/OLD/TEACHING/Sofware Architechture and Design/LAB/CQRS/CQRS/CommandService"
EVENT_CONSUMER_SERVICE_PATH = "D:/OLD/TEACHING/Sofware Architechture and Design/LAB/CQRS/CQRS/EventConsumerService"
QUERY_SERVICE_PATH = "D:/OLD/TEACHING/Sofware Architechture and Design/LAB/CQRS/CQRS/QueryService"

RUNNING = "dotnet run"
run_service(){
  local path="$1"
  local cmd="$2"
  gnome-terminal --bash -c "cd '$path' && echo 'Running $path' && $cmd; exec bash"
}
run_service "$COMMAND_SERVICE_PATH" "$RUNNING"
run_service "$EVENT_CONSUMER_SERVICE_PATH" "$RUNNING"
run_service "$QUERY_SERVICE_PATH" "$RUNNING"

sleep 10

microsoft-edge "http://localhost:5179/swagger/index.html" "http://localhost:5262/swagger/index.html"