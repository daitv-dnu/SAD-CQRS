@echo off
start cmd /k "echo CommandService - RUNNING & cd D:\OLD\TEACHING\Sofware Architechture and Design\LAB\CQRS\CQRS\CommandService & start msedge http://localhost:5179/swagger/index.html & dotnet run"
timeout /t 10 >nul
start cmd /k "echo EventConsumerService - RUNNING & cd D:\OLD\TEACHING\Sofware Architechture and Design\LAB\CQRS\CQRS\EventConsumerService & dotnet run"
timeout /t 10 >nul
start cmd /k "echo QueryService - RUNNING & cd D:\OLD\TEACHING\Sofware Architechture and Design\LAB\CQRS\CQRS\QueryService & start msedge http://localhost:5262/swagger/index.html & dotnet run"