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
<img width="1919" height="880" alt="image" src="https://github.com/user-attachments/assets/e937a083-f02e-44e9-872b-29310c7131fe" />
<img width="1918" height="935" alt="image" src="https://github.com/user-attachments/assets/6a55abd3-4307-4965-b01d-8dac61c16046" />


    {
        Username: guest
         password : guest

      }



