# RabbitMQ Microservice Communication

This project demonstrates basic microservice communication using **RabbitMQ** with **.NET**.

## Requirements

Before running the project, make sure the following are installed:

- [.NET SDK](https://dotnet.microsoft.com/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

Docker must be installed and running before starting RabbitMQ.

## Install RabbitMQ Client Package

Run this command inside your project folder:

```bash
dotnet add package RabbitMQ.Client --version 6.5.0

docker ps

docker run -d --hostname rabbit-host --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management

docker start rabbitmq

#Open in the bowser : http://localhost:15672

If you access as Hostname = "localhost";

    {
        Username: guest
         password : guest

      }



