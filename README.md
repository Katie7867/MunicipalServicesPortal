<p align="center">
  <img src="https://cdn.careers24.com/_resx/imageresource/59E02E60944DB5CB5F1D40C8F0BFAC0E94CE09A1-314753-1024-300-0" width="220" alt="EThekwini Logo"/>
</p>

# 🌍 Municipal Services Portal — ASP.NET MVC (PROG7312)

**Author:** Khatija Moosa Amod (ST10258766)  
**Institution:** IIE Varsity College — Durban North  
**Module:** Programming 3B (PROG7312)  
**Project:** Full Functioning Municipal Services Application (POE Part 3)  
**Framework:** ASP.NET MVC (C# / .NET 8)  

---

## 📖 Table of Contents
1. [Introduction](#introduction)
2. [Purpose](#purpose)
3. [System Overview](#system-overview)
4. [Data Structures Implemented](#data-structures-implemented)
5. [Key Features](#key-features)
6. [User Guide](#user-guide)
7. [Installation & Setup](#installation--setup)
8. [Technical Stack](#technical-stack)
9. [Change Log (Part 1 → 3)](#change-log-part13)
10. [Repository Links](#repository-links)
11. [Demo Videos](#demo-videos)
12. [References](#references)
13. [AI Usage Declaration](#ai-usage-declaration)

---

## 🟢 Introduction
The **Municipal Services Portal** is a web-based application designed to help residents of **EThekwini Municipality** report service issues, track their progress, and stay informed through announcements and events.  
It was developed as part of the **PROG7312 Portfolio of Evidence**, evolving over three phases that reflect realistic municipal innovation aligned with civic engagement goals (Hart et al., 2020).

---

## 🟠 Purpose
The portal demonstrates how **information systems can improve transparency and accountability** in local government.  
Citizens can submit issues (e.g., leaks or power faults), monitor progress through four SLA stages, and explore local events or updates from the municipality.

---

## ⚙️ System Overview
The application follows the **Model–View–Controller (MVC)** pattern for maintainability:

| Layer | Description |
|-------|--------------|
| **Model** | Defines entities such as `IssueReport`, `EventItem`, and repositories. |
| **View** | Razor Views styled with Bootstrap 5 + custom CSS. |
| **Controller** | Connects user input to backend logic, e.g., `IssuesController`, `StatusController`. |

All modules integrate into one coherent dashboard:
- **Report Issues**
- **View Status**
- **Events and Announcements**
- **Ward Clustering Analysis**

---

## 🧠 Data Structures Implemented
Part 3 introduces advanced data structures to manage, analyse, and visualise service request data efficiently.

| Data Structure | Implementation | Purpose / Benefit |
|----------------|----------------|-------------------|
| **Priority Queue** | Ranks issues by urgency (In Progress > Assigned > Received). | Ensures municipal staff handle the most critical cases first (Sedgewick & Wayne, 2016). |
| **SortedDictionary** | Stores issues by `DateOnly`. | Provides a chronological **timeline** for SLA tracking and accountability. |
| **Graph (Adjacency List)** | Connects issues sharing common ward/location tokens. | Enables **ward-based clustering** and hotspot analysis for repeated faults. |
| **Breadth-First Search (BFS)** | Traverses graph from seed node. | Identifies clusters of inter-related issues for data-driven planning. |

Each structure supports the “Service Request Status” dashboard, improving analytical insight and efficiency (Pressman & Maxim, 2020).

---

## 🌟 Key Features
- 🧾 **Service Reporting:** Citizens submit structured issue forms with validation.  
- 🧭 **Status Dashboard:** Visualises **Top Urgent**, **Timeline**, and **Ward Clusters**.  
- 🗓 **Events & Announcements:** Separate pages for community events and official notices.  
- 💬 **Smart Recommendations:** Suggests relevant upcoming events based on previous search patterns.  
- 🛠 **Ward Validation:** Location dropdown ensures accurate geographic categorisation.  
- 🎨 **Responsive Design:** Modern, clean interface compatible across devices.  

---

## 👩‍💻 User Guide
1. **Home Page:** Navigate to *Report Issue*, *View Status*, or *Events & Announcements*.  
2. **Report Issue:** Complete the form with ward, category, and description.  
3. **Track Progress:** View your issue under **Service Request Status** with colour-coded badges (Received → Assigned → In Progress → Resolved).  
4. **View Clusters:** The “Clusters by Location” section shows related reports within the same ward.  
5. **Events Page:** Browse, search, or filter upcoming events; recommendations appear automatically.  

---

## ⚙️ Installation & Setup
### 🧾 Prerequisites
- **Windows 10/11**
- **Visual Studio 2022** with **.NET 8 SDK**
- **Git**

### 🔧 Steps
```bash
# 1. Clone repository
git clone https://github.com/VCDN-2025/prog7312-poe-part-2-ST10258766.git
cd prog7312-poe-part-2-ST10258766```

```bash
# 2. Open and run
# Open MunicipalServicesMvc.sln in Visual Studio
# Set 'MunicipalServicesMvc' as Startup Project
# Run with IIS Express or Ctrl + F5
```
When launched, demo data for issues, events, and announcements will automatically seed.

----



## 🧰 Technical Stack

| **Component** | **Technology** |
|----------------|----------------|
| **Framework** | ASP.NET MVC (.NET 8 / C#) |
| **Frontend** | Razor Views + Bootstrap 5 + Custom CSS |
| **Architecture** | Model–View–Controller |
| **IDE** | Visual Studio 2022 |
| **Version Control** | Git + GitHub |
| **Data Structures** | Priority Queue, SortedDictionary, Graph, BFS |

---

## 🔄 Change Log (Part 1 → 3)

| **Phase** | **Description of Improvements** |
|------------|---------------------------------|
| **Part 1** | Implemented user engagement strategy — transparent status updates with SLAs. |
| **Part 2** | Added Events & Announcements modules; introduced smart recommendations. |
| **Part 3** | Integrated advanced data structures (Priority Queue, SortedDictionary, Graph BFS), ward validation, improved dashboard visuals, and complete documentation. |

---

## 🔗 Repository Links

- **Part 1:** [prog7312-poe-part-1-ST10258766](https://github.com/VCDN-2025/prog7312-poe-part-1-ST10258766.git)  
- **Part 2 & 3:** [prog7312-poe-part-2-ST10258766](https://github.com/VCDN-2025/prog7312-poe-part-2-ST10258766.git)

---

## 🎥 Demo Videos

- **Part 1 Demo:** [Watch Here](https://youtu.be/mHIzIFvs3Ms)  
- **Part 2 Demo:** [Watch Here](https://youtube.com/shorts/5G4xbcQse6I)  
- **Part 3 Demo:** [Watch Here](https://youtu.be/3-CCS5hYAB0)

---

## 📚 References

Microsoft, 2024. *ASP.NET Core MVC Documentation.* [online] Available at: <https://learn.microsoft.com/aspnet/core/mvc/> [Accessed 16 Nov 2025].  
Microsoft, 2024. *PriorityQueue\<TElement, TPriority> Class.* [online] Available at: <https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2> [Accessed 16 Nov 2025].  
Microsoft, 2024. *SortedDictionary\<TKey, TValue> Class.* [online] Available at: <https://learn.microsoft.com/dotnet/api/system.collections.generic.sorteddictionary-2> [Accessed 16 Nov 2025].  
Pressman, R.S. & Maxim, B.R., 2020. *Software Engineering: A Practitioner’s Approach.* 9th edn. New York: McGraw-Hill.  
Sedgewick, R. & Wayne, K., 2016. *Algorithms.* 4th edn. Boston: Addison-Wesley.  
Sommerville, I., 2016. *Software Engineering.* 10th edn. Boston: Pearson.  
Hart, T.G.B., Booyens, I. & Sinyolo, S., 2020. ‘Innovation for development in South Africa: experiences with basic service technologies in distressed municipalities.’ *Forum for Development Studies,* 47(1), pp. 23–47. https://doi.org/10.1080/08039410.2019.1654543  

---

## 🤖 AI Usage Declaration

Artificial Intelligence (OpenAI ChatGPT GPT-5) was used **ethically** to:

- Refine README language and academic tone.  
- Suggest structural organization and Markdown formatting.  
- Correct two syntax errors in `ServiceStatusManager` and `StatusController`.  

All core coding, architecture, UI design, and logic were personally developed by **Khatija Moosa Amod**.  
AI acted only as an editorial assistant — not as a developer or decision-maker — ensuring the project remains original and authentic.

---

<p align="center"><b>© 2025 Khatija Moosa Amod | Varsity College — PROG7312 POE Part 3</b></p>
