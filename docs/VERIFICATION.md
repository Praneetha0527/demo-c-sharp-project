# Verification

The end-to-end checks ran on Linux with .NET SDK 10.0.100, PostgreSQL 18.7, Node.js 24 and headless Chromium. The test database was rebuilt from the numbered scripts. The client used the Vite proxy and the real ASP.NET API for the browser checks.

| Check | Result |
| --- | --- |
| Original schema, views, seeds and verification SQL | All 24 SQL files ran in filename order against a new PostgreSQL database. |
| .NET solution | Restore and build passed. Build reported zero warnings and errors. Swagger loaded and exposed the registered API routes. |
| React client | `npm ci`, `npm run lint` and `npm run build` passed. |
| HTTP integration | 132 status assertions passed alongside response-data and audit assertions. The runnable suite is in `tests/smoke.mjs`. |
| Authentication and authorization | Invalid JWTs, mandatory first-login changes, resets, old-token rejection, multiple roles, live permission changes, missing parents, inactive users and roles, menu activation, authorization lockout protection and denial of unauthorized writes passed. |
| Administration and master data | Created and edited records across all four master modules, created and updated users and roles, changed assignments, reset a password, created and edited menus, rejected cycles and renaming permanent menu codes, and created and modified permission grants. |
| Circulation | Two concurrent requests for one copy produced one successful checkout and one rejection. The tests also verified invalid due dates, loan editing, stock floors, check-in and rejection of a second return. |
| Audit security and atomicity | Verified snapshots, actor-linked entries, paging cursor, scope by module, and exclusion of password hashes and temporary passwords. A temporary test trigger forced an audit insert to fail and the corresponding category write was rolled back. |
| Desktop Chromium | Verified sign-in and required password change, dashboard, module tables, category creation and editing, audit details, checkout, return and permission matrix updates. |
| Mobile Chromium | At a 390-pixel viewport, verified first-login password change, direct-route denial, sidebar interaction, permission-based audit and New action visibility, and absence of page-wide horizontal overflow. |

## Remaining platform checks

- The step-by-step Windows setup was prepared for PowerShell. The installer, service and User Secrets commands were not executed on Windows here.
- Browser testing covered Chromium with desktop and mobile viewports. Firefox, Safari, physical mobile devices and assistive technologies were not tested.
- The smoke suite and browser navigation cover representative operations. The browser run did not submit every master-data or administrator form, and production deployment, load testing and a formal accessibility or security audit were outside this verification.

Use a fresh demo database for each run of `tests/smoke.mjs`. Give the API a different running database if you need to keep your current data. The run changes the seeded passwords of Admin, Librarian, Assistant and Viewer sample accounts.
