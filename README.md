# Roll To Chatt

---
## Description

This project is a simple web-based chat forum built with Blazor and a custom ASP.NET Core Web API. It was developed as part of a school assignment

The goal of this project was to gain experience building a full-stack web application where the frontend communicates with a self-developed API. The application allows users to create and browse forum posts, with all data handled by the separate API project.

The project name comes from an earlier idea that included additional features. While those features were planned, they were not completed before the submission deadline, so the finished application focuses only on the core chat forum functionality.

---
## Assignment Details
- **Course:** Web Application Development
- **Instructor:** https://github.com/Gragru
- **Requirements:**
  - Create a forum application with categories, posts, and comments.
  - Allow administrators to manage forum categories and review reported content.
  - Allow users to register, create posts, comment on discussions, and send private messages.
  - Display post authors and creation dates.
  - Provide an API for retrieving forum discussions with relevant post information.

## Technologies & Frameworks

- **Frontend:** Blazor
- **Backend:** ASP.NET Core Web API
- **Authentication:** ASP.NET Core Identity
- **ORM:** Entity Framework Core
- **Database:** Microsoft SQL Server

---
## How to Run
*[Step-by-step instructions. Example:]*
1. [What software/tools are needed? e.g., Python 3, a web browser, etc.]
2. [How to download/clone the project? e.g., "Download the folder from GitHub" or "Clone with `git clone [URL]`"]
3. [How to run it? e.g., `python main.py` or "Open index.html in your browser"]


## Architecture

The application is structured with the goal of following the Onion Architecture pattern, separating the frontend and backend responsibilities into two projects:

- **Blazor Web Application** – User interface and authentication using ASP.NET Core Identity.
- **ASP.NET Core Web API** – Backend API responsible for handling the application's business logic and data access.

Some parts of the implementation do not fully follow the intended Onion Architecture structure due to the way user authentication was integrated (see Limitations).

---
## Features

- User registration and authentication using ASP.NET Core Identity.
- Create and view forum posts organized by categories.
- Comment on posts in forum discussions.
- Display post authors and creation dates.
- Send private messages between users.
- Administrators can create and manage forum topics
- Users can report posts, and administrators can review reported content through an admin page.
- Frontend and backend communication through a custom ASP.NET Core Web API.
- User-specific functionality based on authenticated accounts.


---
## Limitations

- Authentication is implemented in the Front End (Blazor) application rather than being fully separated, which does not fully align with the intended Onion Architecture.
- The project name reflects an earlier idea with additional planned features that didn't make it into the final submission, so the final application focuses on the core chat forum features
- The API was my first attempt at creating a backend service, and there are areas where the structure and design could be improved to better align with industry standards.
- Adding images to posts was one of the planned features, but it was not implemented before the final submission.
- The moderation system does not currently keep track of admin actions. Reported posts can either be deleted from the database or left unchanged, without a record of how the report was handled.
- The unread message indicator does not currently track conversations independently. An unread message in one chat can cause other chats to appear unread.


---
## License
This project is for educational purposes only.
