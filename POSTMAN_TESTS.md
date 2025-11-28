# Task Manager API - Postman Tests

This directory contains comprehensive Postman tests for the Task Manager API.

## Files

- **TaskManager.postman_collection.json** - Complete API collection with automated tests
- **TaskManager.postman_environment.json** - Environment variables configuration

## Features

### Automated Testing
Each request includes comprehensive tests that verify:
- ✅ Response status codes
- ✅ Response structure and data types
- ✅ Response time performance
- ✅ Business logic validation
- ✅ Data consistency

### Collection Coverage

1. **Authentication** (3 requests)
   - Register User
   - Login
   - Login with Invalid Credentials (negative test)

2. **Projects** (5 requests)
   - Create Project
   - Get All Projects
   - Get Project by ID
   - Add Project Member
   - Remove Project Member

3. **Issues** (6 requests)
   - Create Issue
   - Get All Issues for Project
   - Get Issue by ID
   - Update Issue
   - Change Issue Status
   - Delete Issue

4. **Comments** (3 requests)
   - Add Comment to Issue
   - Get All Comments for Issue
   - Delete Comment

5. **Attachments** (1 request)
   - Upload Attachment to Issue

6. **Activity** (2 requests)
   - Get Issue Activity
   - Get Project Activity

**Total: 20 API endpoints with automated tests**

## Setup Instructions

### 1. Import Collection and Environment

#### Option A: Using Postman Desktop
1. Open Postman
2. Click **Import** button (top left)
3. Select both files:
   - `TaskManager.postman_collection.json`
   - `TaskManager.postman_environment.json`
4. Click **Import**

#### Option B: Using Postman CLI
```bash
# Import collection
postman collection import TaskManager.postman_collection.json

# Import environment
postman environment import TaskManager.postman_environment.json
```

### 2. Configure Environment
1. Select **Task Manager - Local** environment from the dropdown (top right)
2. Update the `baseUrl` if your API runs on a different port:
   - Default: `http://localhost:5000`
   - Adjust as needed (e.g., `http://localhost:7000`)

### 3. Start Your API
Make sure your Task Manager API is running:
```bash
dotnet run
```

## Usage

### Running Tests Manually

1. **Sequential Testing** (Recommended for first run):
   - Start with **Authentication > Register User** to create an account
   - Then run **Authentication > Login** to get a JWT token
   - The token is automatically saved to the `authToken` variable
   - Continue with other endpoints in order

2. **Individual Testing**:
   - You can run any authenticated request after logging in
   - Variables like `projectId`, `issueId`, and `commentId` are automatically captured

### Running Tests Automatically

#### Run Entire Collection
Click the **Run** button on the collection to execute all tests in sequence.

#### Using Postman CLI (Newman)
```bash
# Install Newman if you haven't
npm install -g newman

# Run collection
newman run TaskManager.postman_collection.json \
  -e TaskManager.postman_environment.json \
  --reporters cli,json,htmlextra

# Run with specific iterations
newman run TaskManager.postman_collection.json \
  -e TaskManager.postman_environment.json \
  -n 3
```

### Using Collection Runner
1. Click **Collections** > **Task Manager API** > **Run**
2. Select **Task Manager - Local** environment
3. Choose tests to run (or select all)
4. Click **Run Task Manager API**
5. View detailed test results

## Test Automation Features

### Automatic Variable Management
The collection automatically manages variables across requests:
- `authToken` - JWT token from login/register
- `projectId` - Created project ID
- `issueId` - Created issue ID
- `commentId` - Created comment ID

### Test Assertions
Each request includes multiple test assertions:

```javascript
// Example from "Create Project" request
pm.test("Status code is 201", function () {
    pm.response.to.have.status(201);
});

pm.test("Response has project data", function () {
    var jsonData = pm.response.json();
    pm.expect(jsonData).to.have.property('id');
    pm.expect(jsonData).to.have.property('name');
});

pm.test("Response time is less than 1000ms", function () {
    pm.expect(pm.response.responseTime).to.be.below(1000);
});
```

## API Endpoints Reference

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login existing user

### Projects
- `POST /api/projects` - Create project
- `GET /api/projects` - Get all projects
- `GET /api/projects/{id}` - Get project by ID
- `POST /api/projects/{id}/members` - Add project member
- `DELETE /api/projects/{id}/members/{userId}` - Remove project member

### Issues
- `POST /api/projects/{projectId}/issues` - Create issue
- `GET /api/projects/{projectId}/issues` - Get all issues
- `GET /api/projects/{projectId}/issues/{issueId}` - Get issue by ID
- `PUT /api/projects/{projectId}/issues/{issueId}` - Update issue
- `PATCH /api/projects/{projectId}/issues/{issueId}/status` - Change status
- `DELETE /api/projects/{projectId}/issues/{issueId}` - Delete issue

### Comments
- `POST /api/issues/{issueId}/comments` - Add comment
- `GET /api/issues/{issueId}/comments` - Get all comments
- `DELETE /api/issues/{issueId}/comments/{commentId}` - Delete comment

### Attachments
- `POST /api/issues/{issueId}/attachments` - Upload file

### Activity
- `GET /api/projects/{projectId}/activity/issues/{issueId}` - Get issue activity
- `GET /api/projects/{projectId}/activity` - Get project activity

## Issue Types and Priorities

### Issue Types
- `0` - Bug
- `1` - Feature
- `2` - Task
- `3` - Story

### Issue Priorities
- `0` - Low
- `1` - Medium
- `2` - High
- `3` - Critical

### Issue Statuses
- `Open`
- `InProgress`
- `Resolved`
- `Closed`

## Continuous Integration

### GitHub Actions Example
```yaml
name: API Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v1
        with:
          dotnet-version: '8.0.x'
      
      - name: Start API
        run: |
          dotnet run &
          sleep 10
      
      - name: Install Newman
        run: npm install -g newman
      
      - name: Run Postman Tests
        run: |
          newman run TaskManager.postman_collection.json \
            -e TaskManager.postman_environment.json \
            --reporters cli,json
```

## Troubleshooting

### Common Issues

1. **401 Unauthorized Errors**
   - Make sure to run Login/Register first
   - Check that `authToken` variable is set
   - Token might have expired (re-login)

2. **404 Not Found**
   - Verify the API is running
   - Check the `baseUrl` in environment settings
   - Ensure previous requests succeeded and saved IDs

3. **Test Failures**
   - Check API logs for errors
   - Verify database is accessible
   - Review test assertions for expected values

4. **Variable Not Set**
   - Run requests in order (Auth → Projects → Issues → Comments)
   - Check Collection Variables tab
   - Manually set variables if needed

## Best Practices

1. **Always run authentication first** - Most endpoints require JWT token
2. **Use Collection Runner for full test suite** - Ensures proper order
3. **Review test results** - Check which assertions passed/failed
4. **Update environment for different deployments** - Create separate environments for staging, production
5. **Don't delete resources mid-test** - Some tests depend on previously created data

## Contributing

When adding new endpoints:
1. Add the request to the appropriate folder
2. Include comprehensive tests:
   - Status code validation
   - Response structure validation
   - Business logic validation
   - Performance checks (response time)
3. Capture relevant IDs in variables
4. Update this README with new endpoints

## Support

For issues or questions:
- Check API logs: Review console output from `dotnet run`
- Review Postman Console: View > Show Postman Console
- Check test results: Review failed assertions in Collection Runner

## License

This test collection is part of the Task Manager API project.

