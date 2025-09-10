**Municipal Services Portal (ASP.NET Core MVC)**

- Report local service issues with transparent status & SLAs

- A polished, responsive ASP.NET Core MVC web app that lets residents report municipal issues, then track progress through clear stages (Received → Assigned → In Progress → Resolved). The app implements a user-engagement strategy focused on status visibility + SLA expectations and stores reports with a custom singly linked list (no built-in lists/arrays), meeting the rubric for custom data structures.

## Table of Contents

1. Introduction
2.Features
3.Engagement Strategy
4.Technology Stack
5.Project Structure
6.Prerequisites
7.Installation & Setup
8.Build & Run
9.How to Use
10.Demo Video
11.Troubleshooting
12.Reference List


🟢 Introduction

This portal enables residents to submit municipal issues (e.g., water, electricity, sanitation, roads, safety) with an optional attachment, then view a live status timeline with indicative SLAs. The UI is intentionally not “three plain buttons”: it uses cards, toasts, and micro-animations to look professional and support engagement.

🟠 Features

- *Report Issue*: Location, Category, Description, optional media upload (.jpg/.png/.pdf).
- *Transparent Status* : Clear four-step lifecycle (Received → Assigned → In Progress → Resolved), SLA hint, and timeline on the Details page.
- *Responsive UI* : Bootstrap 5 grid, mobile-first design, hover card lifts, animated progress.
- *Feedback* : Success/error toasts for immediate user feedback.
- *View Reports* : Table with colour-coded status badges.
- *Coming Soon Tiles* : “Local Events & Announcements” and “Service Request Status” tiles visible but disabled (per brief).

🟢 Engagement Strategy

Transparent Status & SLAs reduce uncertainty and drive repeat usage. This aligns with inclusive-innovation concerns in South African municipalities, where residents often lack feedback after submission and feel excluded from processes. By making the journey visible with predictable windows, the UI builds trust and accountability without heavy back-office changes (Hart, Booyens & Sinyolo, 2020).

🟠 Technology Stack

## Framework: ASP.NET Core MVC (C#)
## UI: Bootstrap 5 + custom CSS (micro-animations, toasts)
## Persistence: NDJSON (1 report per line) on disk
## Custom Data Structure: ReportLinkedList + ReportNode (no List<>/arrays)
## Target: Windows / macOS / Linux (.NET SDK)

🟢 Project Structure

MunicipalServicesMvc/
├─ Controllers/
│  └─ IssuesController.cs               # Create, Details, Index, Advance
├─ Models/
│  ├─ IssueReport.cs                    # DataAnnotations for validation
│  ├─ IssueCategory.cs                  # Enum (Water/Electricity/...)
│  └─ ValidationHelpers.cs              # File extension checks
├─ DataStructures/
│  ├─ ReportNode.cs                     # Node for singly linked list
│  └─ ReportLinkedList.cs               # Custom singly linked list
├─ Services/
│  └─ IssueRepository.cs                # Thread-safe IO + custom list
├─ Views/
│  ├─ Home/Index.cshtml                 # Main menu tiles
│  ├─ Issues/Create.cshtml              # Submit form + SLA cue + spinner
│  ├─ Issues/Details.cshtml             # Timeline + “Simulate Next Step” (demo)
│  ├─ Issues/Index.cshtml               # Reports table + status badges
│  └─ Shared/_Layout.cshtml             # Navbar, toasts, modal, scripts
│     └─ _Toasts.cshtml                 # Bootstrap toasts (success/error)
├─ wwwroot/
│  ├─ css/site.css                      # Styling + animations
│  ├─ img/logo.png                      # Placeholder logo
│  └─ uploads/                          # Saved attachments at runtime
└─ Program.cs                            # Pipeline + Session-backed TempData


Save path for data
Windows: %APPDATA%\MunicipalServicesMvc\issues.ndjson
Linux/macOS: ~/.config/MunicipalServicesMvc/issues.ndjson

🧪  Prerequisites

-.NET 8 SDK (or your targeted SDK)
-Visual Studio 2022 (Windows) or VS Code/Rider



🟠 Installation & Setup

1. Clone the repo

git clone https://github.com/VCDN-2025/prog7312-poe-part-1-ST10258766.git


▶️ Build & Run
Option A — Visual Studio (recommended)

Open the folder/solution in Visual Studio 2022.

In the run dropdown, select the Project profile (not IIS Express).

Press F5.

The app opens at http(s)://localhost:<port>/.

Option B — dotnet CLI
dotnet build
dotnet run


Open the URL printed in the console (e.g., http://localhost:5251).

Static files are served via app.UseStaticFiles() (already configured).

🧭 How to Use

Home (Main Menu)

Click Report Issue to open the submission form.

Note the Coming Soon tiles for “Local Events & Announcements” and “Service Request Status” (per brief).

Report a New Issue

Enter Location, select Category, and write a Description (≥ 10 chars).

Optionally attach media (.jpg/.png/.pdf).

Click Submit. You will see success toasts, then be redirected to the Details page.

Track Status

On Details, view the four steps: Received → Assigned → In Progress → Resolved.

A typical review SLA note is displayed (e.g., ~3 working days).

For demos, use Simulate Next Step to advance the status.

View Reports

See a table of logged issues with colour-coded badges.

Click Open to view a specific report.

Navigation

Use Back to Menu buttons or the top navbar to return to the main page.

🎥 Demo Video



Suggested flow:

Home → Report Issue

Fill form + attach image → Submit

See toasts → Details timeline + SLA

Click Simulate Next Step twice

Open View Reports → show badges

Back to Menu → show Coming Soon tiles



🧾 Reference List

Hart, T.G.B., Booyens, I. & Sinyolo, S., 2020. Innovation for development in South Africa: experiences with basic service technologies in distressed municipalities. Forum for Development Studies, 47(1), pp.23–47. https://doi.org/10.1080/08039410.2019.1654543

Use in-text citations in your report where relevant, e.g. “…participation gaps in distressed municipalities (Hart, Booyens & Sinyolo, 2020).”
