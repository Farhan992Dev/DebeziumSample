# SQL Server CDC with Debezium Sample

A demonstration project showing real-time Change Data Capture (CDC) from SQL Server using Debezium and Apache Kafka.

## Prerequisites

- Docker Desktop
- SQL Server Management Studio (SSMS) or Azure Data Studio (optional for database visualization)
- curl (for running the connector setup)

## Project Structure

```
DebeaiumSample/
├── docker-compose.yml      # Container setup for Kafka, SQL Server, and Debezium
├── GenerateDatabase.sql    # Database and CDC setup script
├── AddSqlConnector.sh      # Debezium connector configuration script
│   
└── README.md
```

## Quick Start

1. Start the infrastructure:
```bash
docker-compose up -d
```

2. Wait for services to initialize (about 1-2 minutes), then set up the database:
```bash
docker exec -i debeaiumsample-sqlserver-1 /opt/mssql-tools/bin/sqlcmd \
    -S localhost -U sa -P Password123! -i /scripts/GenerateDatabase.sql
```

3. Create the Debezium connector:
```bash
 AddSqlConnector.bat

```

## Verify Setup

1. Check connector status:
```bash
curl -i -X GET -H "Accept:application/json" \
    localhost:8083/connectors/sqlserver-connector/status
```

2. Monitor CDC events:
```bash
docker exec -it debeaiumsample-kafka-1 \
    kafka-console-consumer.sh \
    --bootstrap-server kafka:29092 \
    --topic sqlserver1.dbo.Customers \
    --from-beginning
```

## Testing CDC

1. Connect to SQL Server:
```bash
docker exec -it debeaiumsample-sqlserver-1 /opt/mssql-tools/bin/sqlcmd \
    -S localhost -U sa -P Password123!
```



You should see the change appear in the Kafka consumer output.

## Troubleshooting

1. If connector fails to start:
```bash
# Check connector logs
docker logs debeaiumsample-connect-1
```

2. If SQL Server is not accessible:
```bash
# Verify SQL Server is running
docker ps | grep sqlserver
```

3. Reset connector:
```bash
# Delete and recreate connector
curl -X DELETE localhost:8083/connectors/sqlserver-connector
AddSqlConnector.bat
```

## Additional Resources

- [Debezium SQL Server Connector Documentation](https://debezium.io/documentation/reference/stable/connectors/sqlserver.html)
- [SQL Server CDC Documentation](https://learn.microsoft.com/en-us/sql/relational-databases/track-changes/about-change-data-capture-sql-server)
