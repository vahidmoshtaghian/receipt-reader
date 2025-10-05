# RabbitMq and OCR Test

This repository is a learning project focused on integrating RabbitMQ message queuing and OCR (Optical Character Recognition) using IranOcr. The solution demonstrates how to build distributed .NET applications that communicate via RabbitMQ and process receipts using OCR technology.

## Project Structure

- **Core.Domain/**: Contains domain models, contracts, DTOs, enums, and settings.
- **Core.Application/**: Application layer with business logic and service interfaces.
- **Infrastructure.RabbitMq/**: Implements RabbitMQ integration and related services.
- **Infrastructure.IranOcr/**: Implements IranOcr integration for OCR processing.
- **Presentation.Consumer.Api/**: API project that consumes messages from RabbitMQ.
- **Presentation.ReceiptReader.Worker/**: Worker service that reads receipts and sends messages to RabbitMQ.

## Technologies Used

- **.NET** (C#)
- **RabbitMQ** (via Docker Compose)
- **IranOcr** (OCR library)
- **Docker** (for containerization)

## How It Works

1. **ReceiptReader.Worker** reads receipt images and sends them to RabbitMQ.
2. **Consumer.Api** receives messages from RabbitMQ and processes them using IranOcr.
3. The OCR results are handled and can be stored or further processed as needed.

## Getting Started

1. **Clone the repository**
2. **Start RabbitMQ** using Docker Compose:
   ```cmd
   docker-compose up -d
   ```
3. **Configure connection strings and settings** in `appsettings.json` files.
4. **Build and run the solution** using your preferred IDE (e.g., JetBrains Rider, Visual Studio).

## Learning Goals

- Understand RabbitMQ message queuing in .NET applications.
- Integrate and use IranOcr for OCR tasks.
- Build distributed systems with clear separation of concerns.

## License

This project is for educational purposes.

