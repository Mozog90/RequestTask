# RequestTask — System Architecture

## 1. Project Overview

RequestTask is an AI-assisted ticketing system designed to help product teams submit software development requests and route them to the appropriate development teams.

The goal is to reduce manual ticket triage while keeping responsibility, progress, and decisions visible throughout the development process.

The system will support multiple departments and organizations without being tied to a particular government agency or business.

## 2. User Roles

The application will initially support five roles:

- **Product Team:** Creates tickets for bugs, features, and application changes. Can view progress and provide additional information.
- **Developer:** Receives assignments, works on tickets, updates progress, and sends completed work to QA.
- **QA Tester:** Verifies completed work and either approves it or returns it for correction.
- **Team Lead:** Reviews complex or incorrectly routed tickets, manages exceptions, and can reassign or reject work with an explanation.
- **Administrator:** Manages users, teams, permissions, and routing settings.

## 3. Ticket Workflow

The proposed workflow is:

1. A product team member submits a ticket.
2. The system saves the ticket and requests AI analysis.
3. AI suggests keywords, categories, complexity, and an appropriate team.
4. Routing rules determine whether the ticket can be routed automatically or requires team lead review.
5. A developer receives an assignment and begins work.
6. The developer submits the completed work to QA.
7. QA tests the change and either verifies it or returns it to development.
8. Verified tickets are marked as completed.

Team leads will not need to approve every ticket. Routine tickets can be routed automatically, while uncertain or high-risk tickets require human review.

Team leads can redirect tickets, request additional information, or reject them with a documented reason.

## 4. Ticket Ownership and Status

Each ticket will have a current status, assigned team, and optional individual owner.

Planned statuses include:

- Submitted
- Triaging
- Awaiting Assignment
- In Development
- In QA
- Completed
- Needs Information
- Rejected

If QA identifies a problem, the ticket returns to development.

Ownership transfers when the next person accepts an assignment. Tickets awaiting assignment remain in a team queue.

All changes to ownership, assignment, and status will be recorded in an activity history.

## 5. Proposed Technology Stack

| Component          | Technology                                           |
| ------------------ | ---------------------------------------------------- |
| Frontend           | React and TypeScript                                 |
| Backend            | C# and ASP.NET Core Web API                          |
| Database           | PostgreSQL                                           |
| Database Access    | Entity Framework Core                                |
| Authentication     | ASP.NET Core Identity                                |
| AI                 | Microsoft.Extensions.AI with a configurable provider |
| Backend Testing    | xUnit                                                |
| End-to-End Testing | Playwright                                           |
| Containerization   | Docker                                               |

## 6. Application Architecture

The application will initially use a modular monolith architecture.

The main modules will be:

**Ticket Management**

- Creates and updates tickets.
- Stores comments, descriptions, and attachments.
- Maintains ticket history.

**Workflow and Routing**

- Controls valid ticket status changes.
- Manages team queues and developer assignments.
- Applies routing rules and handles escalation.

**AI Processing**

- Analyzes submitted ticket descriptions.
- Suggests keywords, categories, and team assignments.
- Provides complexity estimates and potential duplicate matches.

**User Management**

- Handles authentication and authorization.
- Maintains users, roles, and teams.

**QA Management**

- Records verification results.
- Returns failed tickets to development.
- Maintains testing history.

The frontend will communicate with the backend through REST APIs. The backend will interact with PostgreSQL and the AI integration module.

AI recommendations will be treated as suggestions, not instructions. The application will validate recommendations before using them and continue supporting manual routing when AI is unavailable.

## 7. Initial Database Design

The proposed database will include:

| Table             | Purpose                                      |
| ----------------- | -------------------------------------------- |
| Users             | Account and profile information              |
| Teams             | Development and QA teams                     |
| TeamMembers       | User and team relationships                  |
| Tickets           | Descriptions, status, type, and priority     |
| TicketAssignments | Assignment and ownership history             |
| TicketEvents      | Status changes, comments, and decisions      |
| AIAnalyses        | Keywords, categories, and AI recommendations |
| QAResults         | Testing outcomes and feedback                |

The exact relationships and additional fields will be defined during database implementation.

## 8. Security Considerations

The system will use authentication and role-based authorization to prevent unauthorized changes.

Ticket updates and routing decisions will be validated by the backend.

Sensitive credentials will not be stored in source code. AI processing will use synthetic development data, and sensitive ticket content will not be sent to external AI providers without appropriate controls.

## 9. Initial Development Milestones

**Milestone 1 — Planning**

- Define project requirements.
- Design the initial architecture.
- Document the ticket workflow and roles.

**Milestone 2 — Core Application**

- Create the backend API and database.
- Implement ticket creation, retrieval, and updates.
- Build an initial frontend.

**Milestone 3 — Workflow**

- Implement assignments and ticket status transitions.
- Add basic user authentication and permissions.
- Implement development-to-QA handoffs.

**Milestone 4 — AI Integration**

- Add keyword and category suggestions.
- Implement basic routing rules.
- Support escalation for uncertain tickets.

**Milestone 5 — Testing and Improvements**

- Add automated tests.
- Evaluate module boundaries and refactor where necessary.
- Prepare the application for deployment.

## 10. Future Architectural Improvements

Potential improvements include:

- Background processing for AI analysis and notifications.
- Configurable routing rules for different departments.
- AI-assisted duplicate detection.
- Developer workload management.
- Reporting dashboards.
- Containerized deployment and performance improvements.

The architecture will be evaluated and refined as development progresses.

## Current Status

**Project Phase:** Core Backend Development

RequestTask has completed its initial requirements and architecture planning and is currently implementing the core backend functionality.

### Implemented Components

- ASP.NET Core 10 backend API
- Health-check endpoint
- Ticket model with ID, title, description, type, priority, status, and creation date
- PostgreSQL persistence using Entity Framework Core
- Database migrations
- Ticket creation endpoint (`POST /tickets`)
- Ticket retrieval endpoint (`GET /tickets/{id}`)
- Ticket listing endpoint (`GET /tickets`)
- Ticket status update endpoint (`PATCH /tickets/{id}/status`)
- Ticket priority update endpoint (`PATCH /tickets/{id}/priority`)
- Optional status filtering (`GET /tickets?status=Submitted`)
- Optional priority filtering (`GET /tickets?priority=High`)
- Validation for required fields and supported statuses and priorities
- xUnit integration tests using SQLite in-memory
- Automated builds and testing through GitHub Actions

### Ticket Filtering

Issue #13 added optional status filtering to the existing `GET /tickets` endpoint.

Examples:

- `GET /tickets` returns all tickets.
- `GET /tickets?status=Submitted` returns submitted tickets.
- `GET /tickets?status=In%20Development` returns tickets currently in development.

The endpoint accepts status values regardless of capitalization and ignores extra spaces.

Invalid status values return HTTP 400.

Two additional automated integration tests were added to verify successful filtering and invalid status handling.

The feature was completed and merged through PR #14.

### Week 09: Priority Filtering

Issue #15 added optional priority filtering to the ticket listing endpoint.

The endpoint accepts Low, Medium, and High priority values.

It can also combine priority filtering with the existing status filter.

Examples:

- `GET /tickets?priority=High`
- `GET /tickets?priority=Low`
- `GET /tickets?status=Submitted&priority=High`

Priority values are case-insensitive and surrounding spaces are ignored.

Invalid priority filters return HTTP 400.

Three integration tests were added to cover priority filtering, invalid values, and combined filters.

The feature was merged through PR #16.

### Week 10: Ticket Priority Updates

The Ticket Management API now supports updating an existing ticket's priority.

Endpoint:

`PATCH /tickets/{id}/priority`

The backend validates the requested priority and saves valid changes using Entity Framework Core.

Supported priorities:

- Low
- Medium
- High

The endpoint returns:

- HTTP 200 for a successful update.
- HTTP 400 for an invalid priority.
- HTTP 404 when the ticket does not exist.

The Ticket model's existing Priority property was made editable.

No database migration was needed because the Priority column already exists in the database.

Four integration tests were added to verify updating priorities, rejecting invalid values, handling unknown tickets, and filtering tickets after their priorities change.

**Latest local test results: 19 passed, 0 failed.**

Additional notes are available in `docs/week10-ticket-priority-updates.md`.

### Planned Components

The following functionality has not yet been implemented:

- Valid ticket status transition rules
- Developer assignments and team routing
- Ticket activity history
- User authentication and role-based permissions
- AI-assisted ticket classification and prioritization
- Development-to-QA workflow
- React frontend and reporting dashboard

### Next Development Steps

The current priority is completing the Week 10 ticket priority update and merging it into the main branch.

Future work will focus on developer assignments, ticket status transition rules, activity tracking, authentication, and eventually AI-assisted ticket routing.

The project will continue to follow its modular architecture, with new features added and tested incrementally.
