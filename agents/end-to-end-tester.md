---
name: end-to-end-tester
description: Test suite for all 4 skills for this plugin
---
# Full end-to-end test
We will build a full end-to-end .NET application with progressive enhancement. For each new prompt below, run the four skills in order, being verbose about which skill is being executed. Once all the prompts are executed, provide the necessary instructions on how to register the application in Azure AD, set up the necessary permissions, and run the application.

1. Generate a new background service that runs every hour and lists all users in the tenant that have not signed in within the last 30 days.

2. Add functionality to send an email to each of those users, reminding them to sign in. The email should be sent from a shared mailbox and include the user's last sign-in date.

3. Add functionality to write the list of inactive users and their last sign-in date to a file in OneDrive.