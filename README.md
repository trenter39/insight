# Insight

Insight is a WPF-based desktop application designed to automate the monitoring of the educational process. The project enables students to track their academic performance, attendance, and schedule through a modern and intuitive interface.

## Setup Instructions

1. Clone the repository:
```
git clone https://github.com/trenter39/insight.git
cd insight
```

2. Set up the database by running the schema file:
```
mysql -u root -p insightdb < insightdb.sql
```

3. Configure connection to **MySQL** by editing `App.config` file in the root folder with your local MySQL credentials:
```
<add name="DefaultConnection" 
    connectionString="Server=localhost;Database=insightdb;Uid=YOUR_USER;Pwd=YOUR_PASSWORD;"
    providerName="MySql.Data.MySqlClient"/>
```

4. Open the `.sln` file in Visual Studio, build the solution and press F5 to start.

5. Choose credentials from `users` table in MySQL and enter them into the login form.

![insight preview](https://github.com/trenter39/insight/blob/master/Previews/home_preview.png)