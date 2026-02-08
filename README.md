# Telecom Billing Management System 📱

A **Windows Forms desktop application** built in **C# (.NET Framework)** for managing telecom customers, tracking monthly usage, and generating billing statements with automatic cost and VAT calculations.

Developed as part of a **college software development project** to demonstrate practical skills in **object-oriented programming, file handling, and GUI application design**.

---

## ✨ Key Features

### 🔐 Authentication
- Secure admin login with validation  
- Simple and user-friendly login interface  

### 👥 Customer Management
- Add and store customer details (name, address, phone, plan)  
- View existing customer records  
- Support for **3G, 4G, and 5G pricing plans**  
- Input validation and error handling  

### 💰 Billing & Statements
- Generate **monthly usage statements**  
- Track:
  - Call minutes  
  - SMS texts  
  - Mobile data (MB)  
- Automatic calculation of:
  - Base plan cost  
  - Overage charges  
  - **20% VAT**  
  - Total bill amount  
- Printable billing statements  
- Month-by-month billing history  

### 📊 Data Persistence
- File-based storage using structured **text serialization**  
- Customer and billing data saved between sessions  
- Error-safe file operations  

---

## 🛠️ Tech Stack

- **Language:** C#  
- **Framework:** .NET Framework 4.7.2  
- **UI:** Windows Forms  
- **IDE:** Visual Studio  
- **Storage:** Text-file persistence (System.IO)  
- **Printing:** System.Drawing.Printing  

---

## 📁 Project Structure

Telecom-Billing-Management-System/
│
├── Forms/
│ ├── LoginForm.cs
│ ├── MainForm.cs
│ ├── CustomerForm.cs
│ └── StatementForm.cs
│
├── Support Classes/
│ ├── SupportFile.cs
│ └── LogClass.cs
│
├── Program.cs
├── App.config
└── WindowsFormsApp4.sln

---

## 🚀 Getting Started

### Requirements
- Windows OS  
- .NET Framework 4.7.2+  
- Visual Studio 2019 or later  

### Run the App

```bash
git clone https://github.com/javadnoori1718/Telecom-Billing-Management-System.git
Open WindowsFormsApp4.sln in Visual Studio
Build and run (F5)
Default Login
Username: admin
Password: admin01
🧠 Core Functionality
Plan Pricing
3G: £10/month
4G: £20/month
5G: £30/month
Includes 500 minutes, 500 texts, 500MB data.
Overage Charges
£0.20 per extra minute
£0.10 per extra text
£0.50 per extra MB
+20% VAT applied to total
🎯 Learning Outcomes
This project demonstrates:
Object-oriented programming in C#
Windows desktop UI development
File handling & custom serialization
Billing logic and calculations
Input validation & error handling
Modular application structure
🔮 Future Improvements
SQL database integration
Role-based user accounts
Email billing notifications
Payment gateway support
Analytics dashboard
Cloud backup & mobile companion app
👨‍💻 Author
Jawad Noori
Computer Science Student & Aspiring Software Engineer
GitHub:
https://github.com/javadnoori1718

📄 License
This project is for educational purposes and is released under the MIT License.

---

If you want, I can also make you:

- a **perfect GitHub portfolio description** for this repo  
- a **CV project description** (very important for internships)  
- a **LinkedIn project post** that sounds professional  

Just tell me which one you want next.
