<p align="center">
  <img src="https://upload.wikimedia.org/wikipedia/en/thumb/5/54/EThekwini_Municipality_logo.svg/640px-EThekwini_Municipality_logo.svg.png" width="220" alt="EThekwini Logo"/>
</p>

# 🌆 Municipal Services Portal

The **Municipal Services Portal** is an **ASP.NET MVC web application** developed in **C#** for the **EThekwini Municipality**.  
It allows citizens to **report service issues**, **view community events**, **read official announcements**, and **track municipal activities** in a clean, responsive, and user-friendly interface.

---

## 📖 Table of Contents

1. [Introduction](#introduction)  
2. [Purpose](#purpose)  
3. [Objectives](#objectives)  
4. [System Overview](#system-overview)  
5. [Features](#features)  
6. [User Guide](#user-guide)  
7. [Technical Stack](#technical-stack)  
8. [Installation & Setup](#installation--setup)  
9. [Repository Links](#repository-links)  
10. [Demo Videos](#demo-videos)  
11. [References](#references)  
12. [AI Usage Disclosure](#ai-usage-disclosure)

---

## 🟢 Introduction

In South Africa’s growing digital governance landscape, **Municipal Services Portal** bridges the communication gap between **citizens and local municipalities**.  
Developed for the **IIE Varsity College PROG7312** project, it demonstrates real-world municipal service management using **ASP.NET MVC** architecture.

This system is part of a two-phase development:
- **Part 1:** Foundational MVC structure and issue reporting.
- **Part 2:** Extended functionality — announcements, recommendations, event publishing, and UI/UX polish.

---

## 🟠 Purpose

The purpose of the system is to create a **centralized online platform** where users can:
- Log municipal issues (e.g., water leaks, power outages).  
- Track the progress of their submissions.  
- Stay informed on local events and announcements.  
- Interact with an accessible, reliable, and visually appealing web interface.

---

## 🎯 Objectives

- Build an **interactive ASP.NET MVC** application using **C#** and **Razor Views**.  
- Store and manage events, reports, and announcements dynamically.  
- Provide **search, filtering, and sorting** functionality for municipal data.  
- Demonstrate use of **data structures** like queues, dictionaries, and linked lists.  
- Implement **clean UI/UX** using custom **CSS** and **Bootstrap 5**.  
- Ensure accessibility and responsiveness across devices.

---

## ⚙️ System Overview

The project follows the **Model–View–Controller (MVC)** architectural pattern:

| Layer | Description |
|-------|--------------|
| **Model** | Defines data entities such as `EventItem` and `IssueReport`. |
| **View** | Razor Pages render dynamic HTML using Bootstrap and custom CSS. |
| **Controller** | Handles logic for events, announcements, and issue submissions. |

### 🧠 Data Handling
- Event data is stored in **NDJSON files** (Newline-Delimited JSON).  
- Uses **Queues** for issue submissions and **PriorityQueues** for event scheduling.  
- Automatically **seeds demo data** for announcements and events.  

---

## 🧩 Features

### Citizen Services
- 🛠 **Report an Issue** — submit service complaints with category and attachments.  
- 📊 **View Logged Reports** — track progress across four SLA stages (Received → Assigned → In Progress → Resolved).  

### Community Information
- 🎪 **Events & Announcements** — view, search, and filter local events and official notices.  
- 📰 **Official Announcements** — displayed with a gold badge and left border highlight.  
- 💡 **Recommendation Section** — suggests relevant upcoming events.

### Admin & Demo Tools
- ⚡ **Publish Next (Demo)** — simulate publishing queued events for testing.  
- 🟡 **Announcements Rail** — distinct styling for municipal alerts.  

---

## 🖥 User Guide

### 🏠 Home Dashboard
- Navigate to **Report Issue**, **View Reports**, **Events & Announcements**, or **Contact Municipality**.  
- Interactive cards provide clear entry points for each module.

### 🧾 Reporting an Issue
1. Go to **Report an Issue**.  
2. Fill in location, category, and description.  
3. Optionally upload an image or PDF.  
4. Submit to queue and track under **View Reports**.

### 🗓 Viewing Events
- Use filters for **date**, **category**, or **search**.  
- Click **Open** for detailed information.  
- **Publish Next (Demo)** seeds a new event from queue.

### 🗣 Announcements
- Automatically seeded municipal notices (e.g., outages, maintenance).  
- Highlighted visually with **gold badges and left accent**.

---

## 🧰 Technical Stack

| Component | Technology |
|------------|-------------|
| **Framework** | ASP.NET MVC (.NET 8, C#) |
| **Frontend** | Razor Views, Bootstrap 5, Custom CSS |
| **Database** | NDJSON (lightweight file persistence) |
| **IDE** | Visual Studio 2022 |
| **Version Control** | Git + GitHub |
| **Architecture** | MVC (Model–View–Controller) |
| **Data Structures** | Queue, Linked List, Dictionary, SortedDictionary, PriorityQueue |

---

## 🧑‍💻 Installation & Setup

### 🧾 Prerequisites
- **Windows 10/11**  
- **Visual Studio 2022** with **.NET 8 SDK**  
- **Git** installed and configured  

### ⚙️ Steps to Clone and Run
```bash
# 1. Clone the repository
git clone https://github.com/VCDN-2025/prog7312-poe-part-2-ST10258766.git

# 2. Open in Visual Studio
cd prog7312-poe-part-2-ST10258766

## 🧑‍💻 Running the Application

1. Open the solution file `.sln` in **Visual Studio**.  
2. Set **MunicipalServicesMvc** as the **Startup Project**.  
3. Run using **IIS Express** or press **Ctrl + F5**.  
4. The system will automatically **seed demo events and announcements**.  
5. Use the **navbar** to explore all modules including:  
   - Report Issues  
   - View Reports  
   - Events & Announcements  
   - Contact Municipality  

---

## 🔗 Repository Links

- **GitHub (Part 1):** [prog7312-poe-part-1-ST10258766](https://github.com/VCDN-2025/prog7312-poe-part-1-ST10258766.git)  
- **GitHub (Part 2):** [prog7312-poe-part-2-ST10258766](https://github.com/VCDN-2025/prog7312-poe-part-2-ST10258766.git)

---

## 🎥 Demo Videos

- **Part 1 Demo:** [Watch on YouTube](https://youtu.be/mHIzIFvs3Ms)  
- **Part 2 Demo:** [Watch on YouTube](https://youtube.com/shorts/5G4xbcQse6I)

---

## 📚 References

Microsoft, 2024. *ASP.NET Core MVC Documentation.* [online] Available at: <https://learn.microsoft.com/aspnet/core/mvc/> [Accessed 16 October 2025].  
Microsoft, 2024. *PriorityQueue\<TElement,TPriority> Class.* [online] Available at: <https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2> [Accessed 16 October 2025].  
Microsoft, 2024. *SortedDictionary\<TKey,TValue> Class.* [online] Available at: <https://learn.microsoft.com/dotnet/api/system.collections.generic.sorteddictionary-2> [Accessed 16 October 2025].  
Bootstrap, 2024. *Bootstrap v5 Documentation.* [computer program] Available at: <https://getbootstrap.com/> [Accessed 16 October 2025].  
Bootstrap Icons, 2024. *Bootstrap Icons.* [icon set] Available at: <https://icons.getbootstrap.com/> [Accessed 16 October 2025].  
EThekwini Municipality, 2025. *Official Logo & Brand Assets.* [image] Available at: <https://www.durban.gov.za/> [Accessed 16 October 2025].

---

## 🤖 AI Usage Disclosure

AI tools (**ChatGPT**) were used to:  
- Enhance the **readability and styling** of the README.  
- Assist with **error handling and CSS adjustments**.  
- Generate **placeholder demo data** for events and announcements.  

All **core development, debugging, and structure** were completed manually in **C#** and **ASP.NET MVC**.

<p align="center">
  <img src="https://media4.giphy.com/media/v1.Y2lkPWFkZWE2ZTUyOHlhOWRwd204N2poZ2NjMjhnNGwwbTZqbnJ6Mmt3aWg2OGNoY21oaSZlcD12MV9naWZzX3NlYXJjaCZjdD1n/NFgM484nJxhYpvDz9C/giphy.gif" width="420"/>
</p>

