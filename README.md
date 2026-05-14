# TodoList Console App

## Giới thiệu

TodoList Console App là một ứng dụng quản lý công việc được xây dựng bằng C# Console Application.

Mục tiêu của dự án:

* Luyện tập lập trình hướng đối tượng (OOP)
* Làm quen với kiến trúc phần mềm cơ bản
* Thực hành xử lý dữ liệu JSON
* Xây dựng ứng dụng CRUD hoàn chỉnh
* Áp dụng LINQ vào filtering, searching và sorting

---

# Công nghệ sử dụng

| Công nghệ        | Mô tả                     |
| ---------------- | ------------------------- |
| C#               | Ngôn ngữ lập trình chính  |
| .NET Console App | Framework ứng dụng        |
| JSON             | Lưu trữ dữ liệu           |
| LINQ             | Xử lý dữ liệu             |
| OOP              | Kiến trúc hướng đối tượng |

---

# Tính năng chính

## Quản lý Task

* Thêm task
* Xem danh sách task
* Cập nhật task
* Xóa task
* Đánh dấu hoàn thành task

## Priority System

* Low
* Medium
* High

## Deadline System

* Thiết lập ngày hết hạn
* Phát hiện task overdue

## Search System

* Tìm kiếm task theo keyword

## Filter System

* Completed Tasks
* Pending Tasks
* Overdue Tasks
* High Priority Tasks

## Sorting System

* Sort by Name
* Sort by Due Date
* Sort by Priority

## Dashboard

* Tổng số task
* Số task hoàn thành
* Số task pending
* Số task overdue
* Completion rate

## Logging System

* Ghi log hoạt động
* Theo dõi thao tác người dùng

---

# Cấu trúc thư mục

```text
TodoListConsoleApp
│
├── Models
│   └── TaskItem.cs
│
├── DTOs
│   └── DashboardStats.cs
│
├── Enums
│   └── PriorityLevel.cs
│
├── Services
│   ├── TaskService.cs
│   ├── JsonStorageService.cs
│   └── LoggerService.cs
│
├── Helpers
│   └── InputHelper.cs
│
├── Data
│   └── tasks.json
│
├── Logs
│   └── logs.txt
│
└── Program.cs
```

---

# Kiến trúc dự án

## TaskService

Xử lý business logic:

* CRUD task
* Search
* Filter
* Sort
* Dashboard statistics

## JsonStorageService

Xử lý lưu trữ dữ liệu:

* Save JSON
* Load JSON

## LoggerService

Xử lý logging:

* Ghi log hoạt động
* Audit trail

## InputHelper

Xử lý:

* Validation
* Input user
* Message UI

---

# Luồng hoạt động

```text
User Input
    ↓
Program.cs
    ↓
TaskService
    ↓
JsonStorageService
    ↓
JSON File
```

---

# Các kỹ thuật đã áp dụng

## OOP

* Class
* Object
* Enum
* Encapsulation

## LINQ

* Where()
* OrderBy()
* ThenBy()
* Count()
* Any()

## JSON Serialization

* JsonSerializer
* Deserialize
* WriteIndented

## Error Handling

* try-catch
* Validation
* Safe file handling

## Clean Architecture

* Separation of Concerns
* Service-based structure
* Reusable methods

---

# Ví dụ giao diện

## Main Menu

```text
╔══════════════════════════════╗
║        TODO LIST APP         ║
║      Console Edition         ║
╚══════════════════════════════╝

1. View Tasks
2. Add Task
3. Delete Task
4. Update Task
5. Complete Task
6. Search Tasks
7. Filter Tasks
8. Sort Tasks
9. Dashboard
10. View Logs
0. Exit
```

---

# Ví dụ Dashboard

```text
===== DASHBOARD =====

Total Tasks: 15
Completed Tasks: 8
Pending Tasks: 7
Overdue Tasks: 2
High Priority Tasks: 5
Completion Rate: 53.33%
```

---

# Ví dụ Logs

```text
[2026-05-13 10:30:15] Task Added: Learn C#
[2026-05-13 10:31:22] Task Completed: ID 2
[2026-05-13 10:32:05] Task Deleted: ID 3
```

---

# Hướng phát triển trong tương lai

* SQLite Database
* Entity Framework Core
* ASP.NET Core Web API
* Authentication
* GUI Version
* Cloud Sync
* Reminder System
* Multi-user support

---
