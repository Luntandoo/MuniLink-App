# 🧾 Service Request Status – Part 3

## Overview
This part of the project focuses on implementing the **Service Request Status** feature using the MVC pattern.  
Users can view, search, and track the progress of submitted service requests using unique identifiers.  
The application also includes an analytics dashboard for visual insights.
---
## System Requirements
Before running the project, ensure you have the following:
Software:
•	Visual Studio 2022 (Community or Professional Edition)
•	.NET 6.0 SDK or higher
•	Microsoft SQL Server (optional if you plan to use a database later)
Hardware:
•	Minimum 4 GB RAM
•	At least 500 MB free disk space
---
## How to Compile and Run the Program
Step 1: Clone or Download the Project:
If using Git:
git clone https://github.com/YourRepository/MunicipalServiceApp.git
Or download the ZIP file and extract it to your local machine.
Step 2: Open in Visual Studio
1.	Launch Visual Studio 2022
2.	Click File → Open → Project/Solution
3.	Navigate to the project folder and open the .sln file.
Step 3: Restore Dependencies
•	In Visual Studio, open the Package Manager Console
•	Run:
•	dotnet restore
Step 4: Build the Project
•	Click Build → Build Solution or press Ctrl + Shift + B
•	Ensure there are no build errors.
Step 5: Run the Application
•	Press F5 or click the green Run ▶️ button.
•	The app will launch in your default browser (e.g., https://localhost:7000/).
---
## How to Use the Application
When the program starts, it presents a main menu with the following options:
- **Report Issues** (Part 1)
- **Local Events & Announcements** (Part 2)
- **Service Request Status** (Part 3)

Step 1: Access Service Request Portal
•	On the homepage, click the "Service Request Status" button
→ Redirects to service request landing page
Step 2: Choose Your Action
You’ll see two options:
Option 	Purpose 	link
Create New Request	Submit a new service issue (e.g., pothole, water leak)	/ServiceRequests/Create
Track My Request	View status of an existing request using its ID	/ServiceRequests/Status

### Create a New Service Request
1.	Select “Create Service Request”.
2.	Fill in the form:
o	Title – e.g., “Burst Water Pipe”
o	Description – details of the issue
o	Location – e.g., “Sandton View”
o	Category – e.g., “Water”, “Electricity”, “Roads”
o	Priority – Low / Medium / High
3.	Click Submit.
4.	You’ll be redirected to a Submission Success page showing a unique Request ID.
This ID can be used later to track the status of your service request.

### Track Service Request Status
1.	From the main page, click “Track My Request”.
2.	Type your Request ID into the search bar.
3.	The table automatically filters and displays your request details:
o	Request ID
o	Title
o	Category
o	Priority
o	Location
o	Current Status (Pending, In Progress, Approved, or Rejected)
You’ll also see 10 pre-seeded requests in the table for demonstration.

### Analytics Dashboard (/ServiceRequests/Analytics)
Access via "View Analytics Dashboard" link on status page.
See metrics powered by your data structures:
•	Total requests
•	High-priority count
•	Resolved percentage
•	Requests by category (with bars)
•	Issue clusters (via MST)
---
## Technical Implementation
Core Features:
Feature	Description
MVC Architecture	Separation of concerns between Model, View, and Controller.
Unique ID Generation	Automatically generated when a user submits a new request.
Seeding Sample Data	10 pre-seeded requests stored in the controller for demonstration.
Status Filtering	Real-time client-side search by Request ID (JavaScript filtering).
Analytics	Displays key metrics based on seeded and user-generated data.

Data Structures Used:
Data Structure	Purpose
Graph (Adjacency List)	Model’s clusters of related service issues.
Binary Search Tree (BST / AVL Tree)	Efficient lookup and sorting by Request ID.
Heap (Min-Heap)	Prioritizes service requests based on urgency.

---
## Project Structure (Relevant to Part 3)
MuniLink/
├── Controllers/
│   └── ServiceRequestsController.cs       ← Handles all Part 3 routes
├── Models/
│   ├── ServiceRequest.cs                   ← New model (isolated)
│   ├── ServiceRequestStatusViewModel.cs
│   └── ServiceRequestAnalyticsViewModel.cs
├── Views/
│   └── ServiceRequests/
│       ├── Index.cshtml                    ← Landing page (choose action)
│       ├── Create.cshtml                   ← Submission form
│       ├── SubmissionSuccess.cshtml        ← Confirmation page
│       ├── Status.cshtml                   ← Tracking page
│       └── Analytics.cshtml                ← Data insights
├── Services/
│   └── ServiceRequestManager.cs            ← Core logic (AVL, Heap, Graph, MST)
└── DataStructures/                         ← Custom implementations
    ├── AVLTree.cs
    ├── MinHeap.cs
    ├── Graph.cs
    └── Mystics
---
## Test submission:
•	Fill all fields → should redirect to success page
•	If error appears, check all fields are filled
2.	Test tracking:
•	Use ID from success page → should show your request
3.	Test auto-status:
•	Submit a request
•	Wait 2+ minutes → refresh status → should show "In Progress"
4.	Test analytics:
•	Submit multiple requests → visit analytics → see counts update
---
## Developer Notes
•	The application currently uses in-memory data for simplicity.
•	It can be extended later with a database (e.g., Entity Framework + SQL Server).
•	All pages are responsive and built with standard HTML, CSS, and Razor syntax.
---	
 ## Troubleshooting
Issue	Possible Fix
“The value is invalid” on submit	Ensure all form inputs have correct data types.
App not starting	Rebuild the project or check port conflicts.
No requests appearing	Check that SeedSampleData() runs in the controller constructor.

---	

## License
This project is licensed under the **MIT License**.

You are free to use, modify, and distribute this software, provided that proper credit is given to the original author.
---

