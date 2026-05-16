# Qi-Salfa API Documentation

Backend for the Qi-Salfa digital rotating savings (Jam'iya) system.  
Base URL: `http://localhost:5082` (development)

---

## Contents

1. [Overview](#overview)
2. [Auth](#auth)
3. [App — User Endpoints](#app--user-endpoints)
4. [Admin Endpoints](#admin-endpoints)
5. [Public Endpoints](#public-endpoints)
6. [Enums Reference](#enums-reference)

---

## Overview

### Authentication

All protected endpoints require a JWT token in the `Authorization` header:

```
Authorization: Bearer <token>
```

Tokens are returned on login or registration. They expire after **1 day**.

There are two roles:
- `Admin` — dashboard/back-office access
- `User` — mini app access

### Conventions

- All dates are **ISO 8601 UTC** (`2026-06-01T00:00:00Z`)
- Month-only fields use `YYYY-MM-DD` with day always `01` (e.g. `"2026-06-01"`)
- Money amounts are in **Iraqi Dinar (IQD)**, returned as decimals (e.g. `50000.00`)
- All IDs are **UUIDs** unless stated otherwise
- Nullable fields are shown with `?` — they will be `null` in JSON when not set
- Error responses always follow: `{ "error": "..." }` or `{ "errors": ["..."] }`

### Status Codes

| Code | Meaning |
|------|---------|
| 200 | OK |
| 201 | Created |
| 204 | No Content (success, no body) |
| 400 | Bad Request — see `error` / `errors` field |
| 401 | Unauthorized — missing or invalid token |
| 403 | Forbidden — wrong role |
| 404 | Not Found |
| 500 | Server Error |

---

## Auth

### POST `/api/auth/admin/login`

Login as an admin.

**No auth required.**

**Request body:**
```json
{
  "username": "admin",
  "password": "Admin@12345"
}
```

**Response `200`:**
```json
{
  "token": "eyJ...",
  "username": "admin",
  "role": "Admin",
  "expiresAt": "2026-05-17T00:00:00Z"
}
```

**Errors:**
- `401` — wrong credentials or not an admin account

---

### POST `/api/auth/user/login`

Login as a regular user (mini app).

**No auth required.**

**Request body:**
```json
{
  "username": "user1",
  "password": "Pass@1234"
}
```

**Response `200`:** same shape as admin login, `role` will be `"User"`.

**Errors:**
- `401` — wrong credentials or not a user account

---

### POST `/api/auth/register`

Self-registration for new users from the mini app. Creates both login credentials and a Salfa profile in one step.

**No auth required.**

**Request body:**
```json
{
  "username": "user1",
  "password": "Pass@1234",
  "fullName": "Ahmed Ali",
  "phoneNumber": "07701234567",
  "salaryAmount": 500000
}
```

| Field | Type | Notes |
|-------|------|-------|
| `username` | string | Must be unique |
| `password` | string | Min 8 chars, must contain a digit |
| `fullName` | string | |
| `phoneNumber` | string | |
| `salaryAmount` | number | IQD, used for the 40% salary rule |

**Response `200`:** same shape as login — returns a JWT so the user is immediately logged in.

**Errors:**
- `400 { "errors": ["Username is already taken"] }` — duplicate username

---

## App — User Endpoints

All require `Authorization: Bearer <user-token>`.

---

### GET `/api/app/groups`

Browse all **Open** groups the user can apply to join.

**Response `200`:** array of group objects.

```json
[
  {
    "id": "722d49c3-...",
    "groupNumber": 1,
    "template": {
      "id": 1,
      "totalAmount": 500000.00,
      "durationMonths": 10,
      "monthlyInstallment": 50000.00,
      "memberCapacity": 10,
      "isActive": true,
      "createdAt": "2026-05-15T22:56:11Z"
    },
    "status": "Open",
    "currentMemberCount": 4,
    "memberCapacity": 10,
    "startMonth": null,
    "endMonth": null,
    "createdAt": "2026-05-15T23:33:24Z",
    "createdByAdmin": "admin"
  }
]
```

---

### GET `/api/app/groups/{id}`

Get details for a single group.

**Response `200`:** single group object (same shape as above).

**Errors:**
- `404` — group not found

---

### POST `/api/app/groups/{id}/join`

Apply to join a group. Enforces:
- Group must be `Open`
- User account must be active and not restricted
- User is not already in this group
- Group is not already full
- Joining won't push the user over the 40% salary limit

When the group reaches full capacity, the lottery runs **automatically**.

**No request body.**

**Response `200`:**
```json
{ "message": "Successfully joined the group" }
```

**Errors:**
- `400 { "error": "This group is not open for joining" }`
- `400 { "error": "Your account is restricted from joining groups" }`
- `400 { "error": "You are already a member of this group" }`
- `400 { "error": "This group is already full" }`
- `400 { "error": "Joining would exceed your 40% salary limit. Available: 150000 IQD/month, Required: 200000 IQD/month" }`

---

### POST `/api/app/groups/{id}/confirm-lottery`

Confirm your lottery position after a lottery has run. You have **48 hours** from when the lottery ran to confirm.

**No request body.**

**Response `200`:**
```json
{ "message": "Lottery position confirmed" }
```

When all members confirm, the group automatically becomes `Active` and payment schedules are generated.

**Errors:**
- `400 { "error": "This group is not in the lottery confirmation phase" }`
- `400 { "error": "The 48-hour confirmation window has expired" }`
- `400 { "error": "You have already confirmed your position" }`

---

### POST `/api/app/groups/{id}/exit-lottery`

Reject your lottery result and exit the group during the confirmation window. Your slot opens up for a new member.

**No request body.**

**Response `200`:**
```json
{ "message": "You have exited the lottery. Your slot is now open for another member." }
```

**Errors:**
- `400 { "error": "You have already confirmed and cannot exit" }`
- `400 { "error": "The 48-hour confirmation window has expired" }`

---

### GET `/api/app/groups/{id}/my-result`

Get your personal lottery result for a group.

**Response `200`:**
```json
{
  "position": 3,
  "totalMembers": 10,
  "estimatedPayoutMonth": "2026-08-01",
  "confirmationStatus": "Confirmed",
  "confirmationDeadline": "2026-05-17T23:35:04Z"
}
```

| Field | Notes |
|-------|-------|
| `position` | Your draw position (1 = first to receive payout) |
| `estimatedPayoutMonth` | The month you will receive the full group pot |
| `confirmationStatus` | `Pending`, `Confirmed`, or `Exited` |

**Errors:**
- `404` — no lottery result found (lottery hasn't run yet, or you're not in this group)

---

### GET `/api/app/groups/{id}/my-schedule`

Get your full payment schedule for a specific group you are a member of.

**Response `200`:** array of payment entries.

```json
[
  {
    "id": "70e4d8e3-...",
    "dueMonth": "2026-06-01",
    "dueDate": "2026-06-25T00:00:00Z",
    "baseInstallment": 50000.00,
    "platformFee": 500.00,
    "totalChargedToUser": 50750.00,
    "status": "Scheduled",
    "deductedAt": null,
    "transactionRef": null,
    "failureReason": null,
    "coveredByEmergencyFund": false,
    "retryCount": 0
  }
]
```

| Field | Notes |
|-------|-------|
| `dueDate` | Always the 25th of `dueMonth` |
| `baseInstallment` | Raw installment amount |
| `platformFee` | 1% platform fee |
| `totalChargedToUser` | `baseInstallment + platformFee + emergencyFundContribution` |
| `status` | See [Payment Status](#payment-status) |
| `transactionRef` | Set when payment is collected (`"SQ-XXXXXXXXXXXXXXXX"`) |
| `coveredByEmergencyFund` | `true` if the emergency fund covered a failed payment |

**Errors:**
- `404 { "error": "You are not a member of this group" }`

---

### GET `/api/app/loans`

Get all groups the current user has joined (their "loans").

**Response `200`:** array of membership objects.

```json
[
  {
    "id": "46499ed5-...",
    "group": { ... },
    "lotteryPosition": 3,
    "confirmationStatus": "Confirmed",
    "payoutScheduledMonth": "2026-08-01",
    "isDefaulted": false,
    "joinedAt": "2026-05-15T23:35:00Z"
  }
]
```

---

### GET `/api/app/loans/{membershipId}`

Get a single membership by its ID.

**Response `200`:** single membership object (same shape).

**Errors:**
- `404` — not found or doesn't belong to this user

---

### GET `/api/users/me`

Get the current user's own account profile (Identity level — username, roles).

**Response `200`:**
```json
{
  "id": "dccb8644-...",
  "username": "user1",
  "roles": ["User"]
}
```

---

### PATCH `/api/users/me`

Update the current user's own username or password.

**Request body** (all fields optional):
```json
{
  "username": "new_username",
  "currentPassword": "OldPass@1",
  "newPassword": "NewPass@1"
}
```

To change password, both `currentPassword` and `newPassword` must be provided.

**Response `204`** — no body.

**Errors:**
- `400 { "errors": ["..."] }` — validation failures

---

## Admin Endpoints

All require `Authorization: Bearer <admin-token>`.

---

### Group Templates

#### GET `/api/admin/group-templates`

List all group templates (the savings plan configurations).

**Response `200`:**
```json
[
  {
    "id": 1,
    "totalAmount": 500000.00,
    "durationMonths": 10,
    "monthlyInstallment": 50000.00,
    "memberCapacity": 10,
    "isActive": true,
    "createdAt": "2026-05-15T22:56:11Z"
  }
]
```

`monthlyInstallment = totalAmount / durationMonths`, computed server-side.  
`memberCapacity = durationMonths` (one member per month).

---

#### POST `/api/admin/group-templates`

Create a new group template.

**Request body:**
```json
{
  "totalAmount": 2000000,
  "durationMonths": 12
}
```

**Response `201`** — no body.

---

#### PATCH `/api/admin/group-templates/{id}/toggle`

Toggle a template's `isActive` flag. Inactive templates cannot be used to create new groups.

**No request body.**

**Response `204`** — no body.

---

### Groups

#### GET `/api/admin/groups`

List all groups. Optionally filter by status.

**Query params:**

| Param | Type | Example |
|-------|------|---------|
| `status` | string (optional) | `?status=Active` |

Status values: `Open`, `Full`, `LotteryPending`, `LotteryConfirming`, `Active`, `Frozen`, `Cancelled`

**Response `200`:** array of group objects (same shape as the app endpoint).

---

#### GET `/api/admin/groups/{id}`

Get a single group by ID.

**Response `200`:** single group object.

---

#### POST `/api/admin/groups`

Open a new group from a template.

**Request body:**
```json
{ "groupTemplateId": 1 }
```

**Response `201`** — no body.

---

#### PATCH `/api/admin/groups/{id}/freeze`

Freeze an active group (pauses payment collection).

**No request body.**

**Response `204`** — no body.

---

#### PATCH `/api/admin/groups/{id}/unfreeze`

Unfreeze a frozen group.

**No request body.**

**Response `204`** — no body.

---

#### PATCH `/api/admin/groups/{id}/cancel`

Cancel a group permanently.

**No request body.**

**Response `204`** — no body.

---

#### POST `/api/admin/groups/{id}/run-lottery`

Manually trigger the lottery for a full group (usually runs automatically).

**No request body.**

**Response `200`:**
```json
{ "message": "Lottery initiated" }
```

---

#### GET `/api/admin/groups/{id}/lottery-verification`

Get the lottery verification data for a group.

**Response `200`:**
```json
{
  "groupId": "722d49c3-...",
  "groupNumber": 1,
  "randomSeed": "ab431b49...",
  "lotteryHash": "d08a65aa...",
  "ranAt": "2026-05-15T23:35:04Z",
  "confirmationDeadline": "2026-05-17T23:35:04Z",
  "positions": [
    { "position": 1, "membershipId": "46499ed5-..." },
    { "position": 2, "membershipId": "6165044d-..." }
  ]
}
```

---

#### GET `/api/admin/groups/{id}/payments`

Get the full payment matrix for a group — all members and all their scheduled payments.

**Response `200`:**
```json
{
  "groupId": "722d49c3-...",
  "startMonth": "2026-06-01",
  "endMonth": "2027-03-01",
  "durationMonths": 10,
  "members": [
    {
      "membershipId": "46499ed5-...",
      "memberName": "Ahmed Ali",
      "lotteryPosition": 1,
      "payoutMonth": "2026-06-01",
      "payments": [
        {
          "id": "70e4d8e3-...",
          "dueMonth": "2026-06-01",
          "dueDate": "2026-06-25T00:00:00Z",
          "baseInstallment": 50000.00,
          "platformFee": 500.00,
          "totalChargedToUser": 50750.00,
          "status": "Scheduled",
          "deductedAt": null,
          "transactionRef": null,
          "failureReason": null,
          "coveredByEmergencyFund": false,
          "retryCount": 0
        }
      ]
    }
  ]
}
```

Members are ordered by lottery position. Each member has `durationMonths` payment entries.

---

### Users (Identity)

#### GET `/api/admin/users`

List all system users (admins and users).

**Response `200`:**
```json
[
  { "id": "dccb8644-...", "username": "admin", "roles": ["Admin"] }
]
```

---

#### GET `/api/admin/users/{id}`

Get a user by their identity ID (string, not UUID format — use the value from the users list).

---

#### POST `/api/admin/users`

Create a new Identity user (admin or user role).

**Request body:**
```json
{
  "username": "newadmin",
  "password": "Admin@12345",
  "role": "Admin"
}
```

`role` must be `"Admin"` or `"User"`.

**Response `201`** — no body.

---

#### PATCH `/api/admin/users/{id}`

Update a user's username or password.

**Request body:**
```json
{
  "username": "new_name",
  "currentPassword": "OldPass@1",
  "newPassword": "NewPass@1"
}
```

All fields optional. To change password, both `currentPassword` and `newPassword` are required.

**Response `204`** — no body.

---

#### DELETE `/api/admin/users/{id}`

Delete a user account.

**Response `204`** — no body.

---

### Salfa Users (Business Profiles)

These are the business-layer profiles separate from login accounts.

#### GET `/api/admin/salfa-users`

List all Salfa user profiles.

**Response `200`:**
```json
[
  {
    "id": "a1b2c3d4-...",
    "username": "user1",
    "fullName": "Ahmed Ali",
    "phoneNumber": "07701234567",
    "salaryAmount": 500000.00,
    "maxCapacity": 200000.00,
    "usedCapacity": 50000.00,
    "remainingCapacity": 150000.00,
    "accountStatus": "Active",
    "isRestricted": false,
    "restrictionReason": null
  }
]
```

| Field | Notes |
|-------|-------|
| `maxCapacity` | `salary × 40%` — maximum monthly installment commitment allowed |
| `usedCapacity` | Sum of monthly installments across all active group memberships |
| `remainingCapacity` | `maxCapacity - usedCapacity` |
| `accountStatus` | `Active`, `Suspended`, `Inactive` |

---

#### GET `/api/admin/salfa-users/{id}`

Get a single Salfa user profile.

---

#### POST `/api/admin/salfa-users`

Manually create a Salfa user (admin creates on behalf of user). Also creates login credentials.

**Request body:**
```json
{
  "username": "user1",
  "password": "Pass@1234",
  "fullName": "Ahmed Ali",
  "phoneNumber": "07701234567",
  "salaryAmount": 500000
}
```

**Response `201`** — no body.

---

### Default Cases

#### GET `/api/admin/defaults`

List all default cases. Optionally filter by status.

**Query params:**

| Param | Type | Example |
|-------|------|---------|
| `status` | string (optional) | `?status=Open` |

Status values: `Open`, `InProgress`, `Resolved`, `Escalated`

**Response `200`:**
```json
[
  {
    "id": "f1a2b3c4-...",
    "salfaUserId": "a1b2c3d4-...",
    "memberName": "Ahmed Ali",
    "groupMembershipId": "46499ed5-...",
    "paymentScheduleId": "70e4d8e3-...",
    "failedMonth": "2026-06-01",
    "amount": 50750.00,
    "status": "Open",
    "resolution": null,
    "adminNotes": null,
    "detectedAt": "2026-06-26T01:00:00Z",
    "resolvedAt": null,
    "actionLog": [
      {
        "timestamp": "2026-06-26T01:00:00Z",
        "adminId": "system",
        "action": "DefaultDetected",
        "notes": "Auto-detected after 3 failed deduction attempts"
      }
    ]
  }
]
```

---

#### GET `/api/admin/defaults/{id}`

Get a single default case.

---

#### PATCH `/api/admin/defaults/{id}/resolve`

Mark a default case as resolved.

**Request body:**
```json
{
  "resolution": "ManualCollection",
  "adminNotes": "Member paid cash on 2026-06-28"
}
```

`resolution` values: `EmergencyFund`, `ManualCollection`, `WrittenOff`

**Response `200`:** updated default case object.

**Errors:**
- `400 { "error": "This case is already resolved" }`

---

#### PATCH `/api/admin/defaults/{id}/escalate`

Escalate an open or in-progress default case.

**No request body.**

**Response `200`:** updated default case object.

**Errors:**
- `400 { "error": "Cannot escalate a case with status Resolved" }`

---

#### POST `/api/admin/defaults/{id}/actions`

Add a note or action log entry to a default case. Automatically moves status from `Open` → `InProgress` on first action.

**Request body:**
```json
{
  "action": "ContactAttempted",
  "notes": "Called member, no answer"
}
```

**Response `200`:** updated default case object.

**Errors:**
- `400 { "error": "Cannot add actions to a resolved case" }`

---

### Emergency Fund

#### GET `/api/admin/emergency-fund/balance`

Get the current emergency fund balance.

**Response `200`:**
```json
{
  "totalContributions": 25000.00,
  "totalDisbursements": 5000.00,
  "currentBalance": 20000.00
}
```

The balance is computed from all transactions (contributions − disbursements). There is no stored balance column.

---

#### GET `/api/admin/emergency-fund/transactions`

List all emergency fund transactions. Optionally filter by type.

**Query params:**

| Param | Type | Example |
|-------|------|---------|
| `type` | string (optional) | `?type=Contribution` |

Type values: `Contribution`, `Disbursement`

**Response `200`:**
```json
[
  {
    "id": "e1f2a3b4-...",
    "type": "Contribution",
    "amount": 250.00,
    "relatedPaymentScheduleId": "70e4d8e3-...",
    "defaultCaseId": null,
    "occurredAt": "2026-06-25T12:00:00Z",
    "notes": "Auto-contribution from payment ...",
    "recordedByAdminId": null
  }
]
```

`relatedPaymentScheduleId` is set for auto-contributions from successful payments.  
`recordedByAdminId` is set for manual admin transactions.

---

#### POST `/api/admin/emergency-fund/transactions`

Manually add or withdraw from the emergency fund.

**Request body:**
```json
{
  "type": "Disbursement",
  "amount": 10000,
  "notes": "Manual payout approved by manager"
}
```

For `Disbursement`, the system validates there is enough balance.

**Response `201`:** the created transaction object.

**Errors:**
- `400 { "error": "Amount must be greater than zero" }`
- `400 { "error": "Insufficient emergency fund balance. Available: 5000.00 IQD" }`

---

### Finance & Revenue

#### GET `/api/admin/finance/revenue`

List all platform fee revenue records. Optionally filter by month.

**Query params:**

| Param | Type | Example |
|-------|------|---------|
| `month` | date string (optional) | `?month=2026-06-01` |

**Response `200`:**
```json
[
  {
    "id": "r1a2b3c4-...",
    "paymentScheduleId": "70e4d8e3-...",
    "amount": 500.00,
    "periodMonth": "2026-06-01",
    "recordedAt": "2026-06-25T12:00:00Z"
  }
]
```

---

#### GET `/api/admin/finance/summary`

Get an aggregate financial dashboard summary.

**Response `200`:**
```json
{
  "totalRevenueAllTime": 15000.00,
  "revenueThisMonth": 5000.00,
  "emergencyFundBalance": 20000.00,
  "activeGroupsCount": 3,
  "openDefaultCasesCount": 1,
  "totalMembersActive": 28
}
```

---

## Public Endpoints

No authentication required.

### GET `/api/public/groups/{id}/lottery-verification`

Publicly accessible lottery verification. Anyone (including third parties) can use this to independently verify that a lottery result was not manipulated.

**How to verify manually:**
1. Take `randomSeed` (hex string)
2. Run Fisher-Yates shuffle on the membership IDs ordered by join time, using `SHA256(seed + index)` for randomness at each step
3. Compute `SHA256(seed + "|" + JSON(shuffledMembershipIds))`
4. Compare with `lotteryHash`

**Response `200`:** same shape as the admin lottery-verification endpoint.

---

## Enums Reference

### Group Status

| Value | Meaning |
|-------|---------|
| `Open` | Accepting new members |
| `Full` | All slots filled, lottery about to start |
| `LotteryPending` | Lottery is being prepared |
| `LotteryConfirming` | Members have 48h to confirm or exit |
| `Active` | Running — payments are being collected |
| `Frozen` | Temporarily paused by admin |
| `Cancelled` | Permanently closed |

### Payment Status

| Value | Meaning |
|-------|---------|
| `Scheduled` | Upcoming, not yet due |
| `Processing` | Deduction attempt in progress |
| `Completed` | Successfully collected |
| `Failed` | Deduction failed (may retry) |
| `CoveredByFund` | Failed payment was covered by the emergency fund |
| `Waived` | Written off by admin |

### Confirmation Status (Lottery)

| Value | Meaning |
|-------|---------|
| `Pending` | Member has not responded yet |
| `Confirmed` | Member accepted their lottery position |
| `Exited` | Member rejected and left the group |

### Default Case Status

| Value | Meaning |
|-------|---------|
| `Open` | Newly detected, no action taken |
| `InProgress` | Admin is following up |
| `Escalated` | Elevated priority |
| `Resolved` | Case closed |

### Resolution Method

| Value | Meaning |
|-------|---------|
| `EmergencyFund` | Covered from the emergency fund |
| `ManualCollection` | Admin collected the amount outside the system |
| `WrittenOff` | Debt forgiven |

### Emergency Fund Transaction Type

| Value | Meaning |
|-------|---------|
| `Contribution` | Money added to the fund (auto from each payment) |
| `Disbursement` | Money taken from the fund |
