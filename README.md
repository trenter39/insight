# Insight

Insight is a WPF-based desktop application designed to automate the monitoring of the educational process. The project enables students to track their academic performance, attendance, and schedule through a modern and intuitive interface.

## Prerequisites

- OS: Windows 10 or Windows 11
- Runtime: [.NET 11.0 SDK](https://dotnet.microsoft.com/download)
- Database: MySQL 8.0+

## Setup Instructions

1. Clone the repository:
```
git clone https://github.com/trenter39/insight.git
cd insight
```

2. Create the database in **MySQL**:
```
mysql -u root -p -e "CREATE DATABASE insightdb"
```

3. Import the schema and sample data:
```
mysql -u root -p insightdb < insightdb.sql
```

4. Create `.env` file in the project root and add your **MySQL** connection string:
```
INSIGHT_DB_CONNECTION_STRING="Server=localhost;Database=insightdb;Uid=YOUR_USER;Pwd=YOUR_PASSWORD;"
```

5. Run the application:
```
dotnet run
```

6. Query the `users` table in `insightdb` to pick a test account, then enter those credentials into the login screen

![insight preview](./Previews/home_preview.png)