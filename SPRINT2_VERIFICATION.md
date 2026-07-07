# Sprint 2 Verification

## Scope Completed

- Citizen flow works end-to-end: register/login, select issue category and area from API, click map to choose coordinates, upload a real image, submit a report.
- Client-side image compression is implemented before upload.
- Duplicate detection suggests nearby reports within 100 meters and supports upvote.
- Public map uses real API data and supports filters by status, category, area, and date range.
- Reports are automatically routed to a responsible department by category and area routing rules.
- Admin dashboard shows summary counts and supports manual assignment for reports that still need routing.
- Staff workspace lists assigned reports and supports progress/status updates with notes.
- JWT authentication and role-based backend authorization protect admin and staff APIs.

## Test Cases

| ID | Area | Scenario | Expected Result |
| --- | --- | --- | --- |
| TC-01 | Auth | Login with seeded admin account | Access token is returned and Admin dashboard is accessible |
| TC-02 | Auth | Register a new citizen account | Citizen is created, token is returned, and user can submit reports |
| TC-03 | Citizen report | Submit report with category, area, map point, and image | Image is uploaded, report is created, and department is assigned automatically |
| TC-04 | Duplicate detection | Pick a point near an existing report with same category | Nearby duplicate list is shown and upvote can be submitted |
| TC-05 | Public map | Filter reports by status/category/area/date | API receives query params and map updates displayed reports |
| TC-06 | Admin | Assign an unassigned report manually | Report changes to Assigned and assignment history is recorded |
| TC-07 | Staff | Update assigned report to InProgress/Resolved | Status update is saved with note and staff list refreshes |

## Verification Commands

```powershell
dotnet build backend\src\API\API.csproj
dotnet run --project backend\tests\ServiceUnitTests\ServiceUnitTests.csproj
cd frontend
npm run build
npm test -- --run
```

## Notes

- Backend service tests are implemented as a no-dependency console test harness so the project can run in restricted/offline environments.
- Full Sprint 3 items such as SLA background escalation, map clustering, deployment, and rate limiting are intentionally left for Sprint 3.
