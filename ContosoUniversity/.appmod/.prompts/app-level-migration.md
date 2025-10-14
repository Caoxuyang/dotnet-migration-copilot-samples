This file defines the tasks to be executed and how to execute them. Please follow this file and finish the modernization tasks for this application, w/o any stop. You don't need my confirmation on any steps.

## Tasks

1. Migrate from MSMQ to Azure Service Bus
2. Upgrade this solution from .net v4.8 to .net 8
3. Migrate from Windows AD to Microsoft Entra ID
4. Migrate from Local Filo IO to Azure Blobl Storage

## How to do a single task

1. Format a prompt for a task level migration

The final task level migration prompt should be like this:

Part 1:
replace the placeholder_Technology_X & placeholder_Technology_Y based on your specific task input
```
Analyze the usage of {placeholder_Technology_X} in this project, and locate it being Technology X. Technology Y being {placeholder_Technology_Y}, generate a plan prompt:
- Make sure you analyze the codebase to adjust the template where appropriate.
- Create a `plan.md` and a `progress.md` in folder `.appmod/.migration/` accordingly. If there are existing .md files in folder, change them directly.
```
Part 2:
Append the entire context in [task level migration template](task-level-migration-template.md)

2. Use the Copilot cli command to do a single migration task:
```
copilot -p {prompt from step 1} --allow-all-tools --log-dir ./logs --add-dir ../. --add-dir .
```

## How to orchestrate multiple tasks? 

1. All the task must be executed in linear order. Don't do them in parallel. 
2. For each migration task, create a new branch based on the current one, after the task complete, create a pr to summarize all the commits for this migration task against the previous branch.