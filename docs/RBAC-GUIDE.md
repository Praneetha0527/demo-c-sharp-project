# Learn RBAC with LibraryHub

Work through this guide with the API debugger and a local demo database. By the end you should be able to explain an access decision from the database rows to the HTTP response, then reproduce that flow for a module in your mentor’s project.

## 1. The model

| Concept | Where it lives | Example |
| --- | --- | --- |
| Identity | `users` and JWT `sub` | A staff account has a numeric `user_id` |
| Role | `roles` | Librarian |
| Role membership | `user_roles` | One user can hold Librarian and Viewer together |
| Module and navigation | `menus` | `BOOK_MASTER` identifies the book screen and its policy |
| Role grant | `role_permissions` | Librarian can View, New and Modify Book Master |
| Audit event | `audit_logs` | A librarian changed a book’s quantity |

The database enforces unique user-to-role and role-to-menu pairs. A role grant carries four booleans. The menu code is a permanent key linking the database grant to the API policy and React screen. Menu names, routes, icons and ordering can be changed independently.

| Action | Column | Example |
| --- | --- | --- |
| View | `can_view` | Read catalog records |
| New | `can_new` | Add a book or record a return |
| Modify | `can_modify` | Edit a book or update an existing permission assignment |
| View Audit | `can_view_audit` | Inspect book changes and who made them |

Each write or audit grant requires View on the same permission row. The database constraints enforce this rule even if rows are entered through SQL. A false flag provides no grant. Permissions are additive across active roles, so one role with Modify and another with View still allow Modify. To revoke an action, remove every effective grant or deactivate the applicable role, user or menu.

Parent navigation also affects reachability. A child needs View and an active, visible chain up to a root. A role can grant a child and a second role can grant its parent. With View missing on any ancestor, `PermissionRepository` excludes the child from both the menu response and policy decisions. The seed grants include the corresponding parent rows.

## 2. Trace sign-in and the first-login restriction

1. `AuthController.Login` receives the username and password. `AuthService.LoginAsync` looks up the active user, verifies the bcrypt hash, loads active roles and issues a signed JWT. Review `AuthRepository.GetUserByUsernameAsync` and `JwtTokenService.GenerateToken`.
2. A request sends `Authorization: Bearer <token>`. The handler configured in `Program.cs` validates the signature, issuer, audience, lifetime and signing algorithm.
3. `Security/JwtAuthenticationEvents.cs` loads the current user from PostgreSQL. It compares the credential stamp and refreshes the role and `must_change_password` claims from database state. Inactive accounts, accounts with zero active roles and tokens stamped for a previous password fail authentication.
4. During first sign-in, the user may call `GET /api/auth/me` or `POST /api/auth/change-password` with the special `AuthenticatedUser` policy. The default business policy and named permission policies require `must_change_password=false`. React opens the forced password screen before workspace navigation.
5. `AuthService.ChangePasswordAsync` validates the current password and the new password confirmation. The repository updates the hash, clears the flag and writes the password change audit event in one transaction. The new hash changes the credential stamp, and the user signs in again to get a current token.

To observe this flow, log in to a fresh seeded account in Swagger, call `/api/auth/me`, then call `/api/permissions/me` using the same JWT. Expect 200 for the first call and 403 for the second. Change the password and test the old token again. Expect 401. With a fresh token, the effective permissions endpoint returns 200.

## 3. Trace a protected business request

Follow `PUT /api/books/{id}`.

```mermaid
sequenceDiagram
    participant Client as React or Swagger
    participant API as ASP.NET Core
    participant Access as Permission service
    participant DB as PostgreSQL
    Client->>API: PUT /api/books/{id} with JWT
    API->>DB: Validate current account and credential stamp
    API->>Access: Check BOOK_MASTER Modify
    Access->>DB: Load effective grants
    alt Denied
        API-->>Client: 403
    else Allowed
        API->>DB: Update book and insert audit event
        DB-->>API: Commit
        API-->>Client: 204
    end
```

- `HasPermissionAttribute` encodes `BOOK_MASTER` and `Modify` in the policy name. `PermissionPolicyProvider` parses it and builds a policy with `PermissionRequirement`.
- `PermissionAuthorizationHandler` reads the authenticated subject ID and calls `PermissionService.HasPermissionAsync`. This service checks the account state and maps the requested action to the effective flags.
- `PermissionRepository.GetUserMenuPermissionsAsync` joins the active user, memberships, roles, grants and active menus. PostgreSQL `BOOL_OR` combines each action across roles. A recursive CTE walks from accessible roots to accessible children.
- The action executes only after the policy succeeds. `BookController.Update` accepts an annotated DTO and passes the authenticated actor ID to the repository. The request body never supplies the actor.
- `LibraryRepository` takes SQL identifiers from its module definitions and sends values as Dapper parameters. PostgreSQL checks constraints and references. The record lock keeps the stock check and update consistent with checkout.

Interpret status codes during debugging.

| Result | Meaning in this project | First place to inspect |
| --- | --- | --- |
| 401 | Token missing, invalid, expired or rejected using current account data | JWT middleware and `JwtAuthenticationEvents` |
| 403 | Authenticated account lacks the required grant or needs to change its password | The endpoint policy and `PermissionService` |
| 400 | DTO or operation validation failed, such as attempted second return | Response message and repository validation |
| 409 | A unique value already exists | PostgreSQL constraint and input values |
| 2xx | The request succeeded | For a mutation, verify the matching audit event |

## 4. Follow the React menu and route

`GET /api/permissions/me` returns active roles, a flat effective permission list and a nested menu tree. `App.jsx` holds the token in per-tab session storage, loads the tree after authentication and builds the sidebar from it. It resolves the current browser URL from accessible `routePath` values, then selects a component by `menuCode`. Opening a prohibited route directly produces **Page unavailable**. Screens use `canNew`, `canModify` and `canViewAudit` for button visibility. Press **Refresh permissions** to reload the menu after someone else changes your role. The next protected request evaluates the database grants even if an open page still shows older buttons.

To add a route to an existing module, change its path in Menu Management. The module’s API endpoint continues to use its own controller route. A menu row for a new code can serve as a group or navigation entry. A functional new screen also needs a React component and corresponding API endpoints. This separation lets database administrators organize navigation while module code defines the operations it supports.

## 5. Follow the audit transaction

Repositories start a database transaction, read the previous record when applicable, apply the write, read the resulting safe snapshot, and call `AuditWriter.WriteAsync` with that same transaction. If any step fails, disposing the uncommitted transaction rolls back the write and audit event. The actor, module, action, entity, record identifier, timestamp and JSONB snapshots are recorded. Password hashes and plaintext credentials are excluded. Successful sign-in updates `last_login_at` as account metadata. Activity Logs shows committed business and administration changes, including password changes and resets.

A module’s audit route requires its View Audit grant. The aggregate **Activity Logs** screen requires View on `ACTIVITY_LOGS` and only returns events belonging to modules where the caller has View Audit. Read permission for one module does not reveal another module’s history. Book Issue and Book Return share `book_issues` but record events against their respective menu codes.

In PostgreSQL, a checkout holds a lock on the book row, then counts available copies. Two concurrent checkouts for the last copy cannot both succeed. Return updates only rows still marked `ISSUED`. This is a circulation rule checked independently of the caller’s permission.

## 6. Inspect a user’s grants in PostgreSQL

Run this query in the demo database. Change the username and module to compare two roles.

```sql
SELECT u.username, r.role_name, r.is_active AS role_active,
       m.menu_code, m.is_active AS menu_active,
       rp.can_view, rp.can_new, rp.can_modify, rp.can_view_audit
FROM users u
JOIN user_roles ur ON ur.user_id = u.user_id
JOIN roles r ON r.role_id = ur.role_id
JOIN role_permissions rp ON rp.role_id = r.role_id
JOIN menus m ON m.menu_id = rp.menu_id
WHERE u.username = 'librarian01'
  AND m.menu_code IN ('MASTER', 'BOOK_MASTER')
ORDER BY r.role_name, m.menu_code;
```

These are the raw grants for each role. Compare them with `/api/permissions/me` after applying activation, union and ancestor rules. Set a breakpoint in `PermissionAuthorizationHandler` and inspect the requirement, user ID and decision.

## 7. Transfer the pattern to a new project

Suppose your mentor assigns a purchase request module. Implement one complete operation, such as creating a purchase request, before adding the other actions.

1. **Write the access rules first.** Ask who can create, view, edit and see audit history. Identify any organization, department or ownership boundaries. A module grant can allow a person to enter the module while a separate ownership check limits the particular rows they may use.
2. **Model identities, roles and grants.** Use a join table for user-role assignments and a unique role-module pair for grants. Choose a stable module code such as `PURCHASE_REQUESTS`. Decide whether grants combine by union and document how revoked grants, disabled roles and menu parents affect access.
3. **Seed only the starting roles and grants.** Write migrations that set up a recovery administrator and narrowly scoped demonstration roles. Use a unique initial password per real account and define how password resets invalidate sessions.
4. **Implement one effective grant query.** Build an Application interface and an Infrastructure implementation that reads current assignments. Start with a user with one role, then test union, inactive role filtering and ancestor requirements. Reuse the same result for the menu and authorization checks.
5. **Enforce the named policy at the API.** Put `HasPermission("PURCHASE_REQUESTS", PermissionAction.New)` on the create endpoint. Get the actor ID from the principal. Validate ownership or department boundaries separately when the business rule requires them. Implement reads, updates and audit reads with their corresponding policies.
6. **Make writes and audit events atomic.** Use one connection and transaction for the mutation and its audit insert. Redact credentials and other sensitive fields from snapshots. Add a targeted check that forces an audit failure and confirms the business write did not commit.
7. **Connect the client.** Render menus and actions from effective access. Register the module component by stable code, guard direct navigation and handle 401 and 403 responses. Then send the same test calls directly to the API without the client.
8. **Protect administration.** In LibraryHub, staff allowed to assign roles, modify permissions, reset passwords or change authorization menus are trusted administrators. For delegated administration, define which roles and actions each administrator can grant and enforce that ceiling in the API. LibraryHub serializes changes to authorization configuration and preserves at least one active account that can modify all four administration modules.
9. **Verify changes with a live session.** Revoke an action and repeat a request with the same JWT, then disable the account and repeat again. Test simultaneous writes to sensitive records and make sure a failed transaction leaves no partial state.

### Exercise

In the local demo, use User Management, Role Management and Permission Management for the following tests.

| Setup | Request | Expected |
| --- | --- | --- |
| Viewer only | GET books, then PUT one book | 200 then 403 |
| Viewer and a role with Category Modify | PUT a category | 204 |
| Remove Category Modify from every active role while keeping View | Repeat the PUT with the same JWT | 403 |
| Grant a custom child View but omit its parent View | Read effective menus | Child is absent |
| Give the parent View through a second role | Read effective menus again | Child becomes reachable |
| Grant Category View Audit only where Category View is enabled | Read Category audit and Book audit | 200 then 403 |
| Reset the user’s password | Call a protected route with their old token | 401 |
| Sign in with the temporary password | Call permissions, then change the password | 403 then 200 |

For each case, explain which table changed, whether the JWT remained usable, which policy ran, and why the HTTP result followed. In your mentor’s project, rebuild one complete row of this exercise for the new module without referring to LibraryHub’s UI.

Further reading is available in the [ASP.NET Core policy provider documentation](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/iauthorizationpolicyprovider?view=aspnetcore-10.0).
